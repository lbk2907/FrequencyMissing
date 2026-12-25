using System;
using System.IO;
using UnityEngine;

// PORT: not part of the original game, which reads only touches. InputManager follows one finger over the screen
// (what is under it is heard, lifting it on something uses it), and a tap with three fingers skips a spoken line.
// Two puzzles read the first finger as mouse button 0, as Unity does on a phone.
//
// This class adds two fingers of its own, which InputManager reads together with the real touches:
//   Mouse: the left button is a finger on the screen where the pointer is; moving the mouse with it held drags the
//   finger. It is left out while the screen itself is touched, because Unity then moves the mouse with the finger.
//   Keyboard: Shift held, left or right, is a finger on the screen. The arrow keys move it, down or lifted, half the
//   screen's height a second; it stops at the edges. Letting go of Shift lifts it, and the next one goes down where it
//   is then. Space puts the finger in the middle of the screen, down or not.
//   C switches auto-center: a lifted finger goes back to the middle and stays there until it is put down. Switching it
//   on moves a lifted finger there at once; one that is down goes there when it is lifted.
//   F switches keep holding: Shift pressed puts the finger down, and it stays until Shift is pressed again. Switching
//   it off lifts a finger that was kept down.
//   Enter skips a spoken line, as a three-finger tap does (InputManager.GetSkipInput).
// PortTones plays a tone for each switch and, with keep holding, for the finger: the game's own sounds for a finger
// put down and lifted are the same recording.
//
// Everything is worked out once a frame, by whatever asks first, so the order in which Unity runs scripts does not
// matter. PortTones asks every frame, so no key is missed.
public static class PortInput
{
	// InputManager keeps the place where each finger failed in an array of 12 (failLastPos): the port's fingers
	// use the last two numbers.
	private const int MouseFinger = 10;

	private const int KeyboardFinger = 11;

	private const float Speed = 0.5f;

	private static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);

	private static int s_Frame = -1;

	private static Touch[] s_Touches = new Touch[0];

	private static bool s_MouseDown;

	private static Vector2 s_MouseLast;

	private static bool s_KeyDown;

	private static Vector2 s_KeyLast;

	// the keyboard finger went down this frame
	private static bool s_KeyBegan;

	// the keyboard finger, in parts of the screen's width and height (0 to 1), so a new window size keeps its place
	private static Vector2 s_KeyPlace = Middle;

	private static bool s_Loaded;

	private static bool s_AutoCenter;

	private static bool s_KeepHolding;

	// the finger stays down until Shift is pressed again
	private static bool s_Kept;

	// the Shift now held lifted the finger, so it does not put it down again
	private static bool s_ShiftSpent;

	// the real touches, then the mouse finger, then the keyboard finger
	public static Touch[] touches
	{
		get
		{
			Refresh();
			return s_Touches;
		}
	}

	// Enter stands for the three-finger tap
	public static bool SkipPressed
	{
		get { return Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter); }
	}

	// mouse button 0, as on a phone, where any finger on the screen is mouse button 0: the keyboard finger counts too
	public static bool GetMouseButton(int button)
	{
		if (button != 0)
		{
			return Input.GetMouseButton(button);
		}
		Refresh();
		return Input.GetMouseButton(0) || s_KeyDown;
	}

	public static bool GetMouseButtonDown(int button)
	{
		if (button != 0)
		{
			return Input.GetMouseButtonDown(button);
		}
		Refresh();
		return Input.GetMouseButtonDown(0) || s_KeyBegan;
	}

	public static void Refresh()
	{
		if (s_Frame == Time.frameCount)
		{
			return;
		}
		s_Frame = Time.frameCount;
		Switches();
		Touch[] real = Input.touches;
		int count = real.Length;
		Touch mouse = default(Touch);
		Touch key = default(Touch);
		bool hasMouse = Finger(MouseFinger, ref s_MouseDown, ref s_MouseLast, Input.GetMouseButton(0) && (s_MouseDown || real.Length == 0), Input.mousePosition, ref mouse);
		if (Input.GetKeyDown(KeyCode.Space))
		{
			s_KeyPlace = Middle;
		}
		bool held = KeyboardHeld();
		// with auto-center on, a lifted finger stays in the middle, and moves from the frame after it is put down
		if (!s_AutoCenter || (held && s_KeyDown))
		{
			Move();
		}
		s_KeyBegan = held && !s_KeyDown;
		bool hasKey = Finger(KeyboardFinger, ref s_KeyDown, ref s_KeyLast, held, new Vector2(s_KeyPlace.x * Screen.width, s_KeyPlace.y * Screen.height), ref key);
		// lifted where it was (Finger ends it at its last place); only then does it go back to the middle
		if (!held && s_AutoCenter)
		{
			s_KeyPlace = Middle;
		}
		if (hasMouse)
		{
			count++;
		}
		if (hasKey)
		{
			count++;
		}
		if (s_Touches.Length != count)
		{
			s_Touches = new Touch[count];
		}
		real.CopyTo(s_Touches, 0);
		int next = real.Length;
		if (hasMouse)
		{
			s_Touches[next++] = mouse;
		}
		if (hasKey)
		{
			s_Touches[next] = key;
		}
	}

	// C and F
	private static void Switches()
	{
		if (!s_Loaded)
		{
			s_Loaded = true;
			Load();
		}
		if (Input.GetKeyDown(KeyCode.C))
		{
			s_AutoCenter = !s_AutoCenter;
			PortTones.Play(s_AutoCenter ? PortTone.AutoCenterOn : PortTone.AutoCenterOff);
			Save();
		}
		if (Input.GetKeyDown(KeyCode.F))
		{
			s_KeepHolding = !s_KeepHolding;
			if (s_KeepHolding)
			{
				// a finger that is down stays down, until Shift is pressed again
				s_Kept = s_KeyDown;
				PortTones.Play(PortTone.KeepHoldingOn);
			}
			else
			{
				// a finger that was kept down is lifted, unless Shift is held: then it is lifted when Shift is let go
				bool shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
				bool lifted = s_Kept && (!shift || s_ShiftSpent);
				s_Kept = false;
				PortTones.Play(lifted ? PortTone.KeepHoldingOffReleased : PortTone.KeepHoldingOff);
			}
			Save();
		}
	}

	// whether the keyboard finger is on the screen now
	private static bool KeyboardHeld()
	{
		bool pressed = Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift);
		bool shift = pressed || Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
		if (!shift)
		{
			s_ShiftSpent = false;
		}
		if (pressed && s_Kept)
		{
			s_Kept = false;
			s_ShiftSpent = true;
			PortTones.Play(PortTone.Released);
		}
		else if (pressed && s_KeepHolding)
		{
			s_Kept = true;
			PortTones.Play(PortTone.Holding);
		}
		return s_Kept || (shift && !s_KeepHolding && !s_ShiftSpent);
	}

	// the arrow keys move the keyboard finger
	private static void Move()
	{
		Vector2 direction = Vector2.zero;
		if (Input.GetKey(KeyCode.LeftArrow))
		{
			direction.x -= 1f;
		}
		if (Input.GetKey(KeyCode.RightArrow))
		{
			direction.x += 1f;
		}
		if (Input.GetKey(KeyCode.DownArrow))
		{
			direction.y -= 1f;
		}
		if (Input.GetKey(KeyCode.UpArrow))
		{
			direction.y += 1f;
		}
		if (direction == Vector2.zero || Screen.width <= 0 || Screen.height <= 0)
		{
			return;
		}
		float heights = Speed * Time.deltaTime;
		// a distance in screen heights is a smaller part of the width on a wide screen
		s_KeyPlace.x = Mathf.Clamp01(s_KeyPlace.x + direction.x * heights * Screen.height / Screen.width);
		s_KeyPlace.y = Mathf.Clamp01(s_KeyPlace.y + direction.y * heights);
	}

	// one finger of the port's own: it begins when its button goes down, moves while held and ends the frame after
	private static bool Finger(int id, ref bool down, ref Vector2 last, bool held, Vector2 position, ref Touch touch)
	{
		TouchPhase phase;
		if (held)
		{
			phase = !down ? TouchPhase.Began : (position != last ? TouchPhase.Moved : TouchPhase.Stationary);
		}
		else if (down)
		{
			phase = TouchPhase.Ended;
			position = last;
		}
		else
		{
			return false;
		}
		touch.fingerId = id;
		touch.position = position;
		touch.rawPosition = position;
		touch.deltaPosition = phase == TouchPhase.Began ? Vector2.zero : position - last;
		touch.deltaTime = Time.deltaTime;
		touch.tapCount = 1;
		touch.phase = phase;
		touch.type = TouchType.Direct;
		touch.pressure = 1f;
		touch.maximumPossiblePressure = 1f;
		down = held;
		last = position;
		return true;
	}

	// The two switches are kept in a small text file of their own next to Unity's log, not with the game's progress in
	// PortSaves: SaveManager.ClearSaves wipes all of that.
	private static string SettingsFile
	{
		get { return Path.Combine(Application.persistentDataPath, "keyboard.txt"); }
	}

	private static void Load()
	{
		try
		{
			if (File.Exists(SettingsFile))
			{
				string[] lines = File.ReadAllLines(SettingsFile);
				s_AutoCenter = Array.IndexOf(lines, "autocenter=1") >= 0;
				s_KeepHolding = Array.IndexOf(lines, "keepholding=1") >= 0;
			}
		}
		catch (Exception e)
		{
			Debug.LogWarning("PortInput: the keyboard settings were not read: " + e.Message);
		}
	}

	private static void Save()
	{
		try
		{
			File.WriteAllText(SettingsFile, "autocenter=" + (s_AutoCenter ? 1 : 0) + "\nkeepholding=" + (s_KeepHolding ? 1 : 0) + "\n");
		}
		catch (Exception e)
		{
			Debug.LogWarning("PortInput: the keyboard settings were not saved: " + e.Message);
		}
	}
}
