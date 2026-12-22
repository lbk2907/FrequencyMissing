using UnityEngine;

// PORT: not part of the original game, which reads only touches. InputManager follows one finger over the screen
// (what is under it is heard, lifting it on something uses it), and a tap with three fingers skips a spoken line.
// Two puzzles read the first finger as mouse button 0, as Unity does on a phone.
//
// This class adds two fingers of its own, which InputManager reads together with the real touches:
//   Mouse: the left button is a finger on the screen where the pointer is; moving the mouse with it held drags the
//   finger. It is left out while the screen itself is touched, because Unity then moves the mouse with the finger.
//   Keyboard: Space held is a finger on the screen. The arrow keys move it, held down or not, half the screen's
//   height a second (with Shift, 0.15 of it); it stops at the edges. Home puts it back in the middle of the screen.
//   Enter skips a spoken line, as a three-finger tap does (InputManager.GetSkipInput).
//
// Everything is worked out once a frame, by whatever asks first, so the order in which Unity runs scripts does not
// matter.
public static class PortInput
{
	// InputManager keeps the place where each finger failed in an array of 12 (failLastPos): the port's fingers
	// use the last two numbers.
	private const int MouseFinger = 10;

	private const int KeyboardFinger = 11;

	private const float Speed = 0.5f;

	private const float SlowSpeed = 0.15f;

	private static int s_Frame = -1;

	private static Touch[] s_Touches = new Touch[0];

	private static bool s_MouseDown;

	private static Vector2 s_MouseLast;

	private static bool s_KeyDown;

	private static Vector2 s_KeyLast;

	// the keyboard finger, in parts of the screen's width and height (0 to 1), so a new window size keeps its place
	private static Vector2 s_KeyPlace = new Vector2(0.5f, 0.5f);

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

	// mouse button 0, as on a phone, where any finger on the screen is mouse button 0: Space counts too
	public static bool GetMouseButton(int button)
	{
		return Input.GetMouseButton(button) || (button == 0 && Input.GetKey(KeyCode.Space));
	}

	public static bool GetMouseButtonDown(int button)
	{
		return Input.GetMouseButtonDown(button) || (button == 0 && Input.GetKeyDown(KeyCode.Space));
	}

	private static void Refresh()
	{
		if (s_Frame == Time.frameCount)
		{
			return;
		}
		s_Frame = Time.frameCount;
		Touch[] real = Input.touches;
		int count = real.Length;
		Touch mouse = default(Touch);
		Touch key = default(Touch);
		bool hasMouse = Finger(MouseFinger, ref s_MouseDown, ref s_MouseLast, Input.GetMouseButton(0) && (s_MouseDown || real.Length == 0), Input.mousePosition, ref mouse);
		Move();
		bool hasKey = Finger(KeyboardFinger, ref s_KeyDown, ref s_KeyLast, Input.GetKey(KeyCode.Space), new Vector2(s_KeyPlace.x * Screen.width, s_KeyPlace.y * Screen.height), ref key);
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

	// the arrow keys move the keyboard finger; Home puts it in the middle
	private static void Move()
	{
		if (Input.GetKeyDown(KeyCode.Home))
		{
			s_KeyPlace = new Vector2(0.5f, 0.5f);
		}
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
		float heights = ((Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) ? SlowSpeed : Speed) * Time.deltaTime;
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
}
