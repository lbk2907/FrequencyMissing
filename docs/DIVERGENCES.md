# Where the port differs from Frequency Missing v0.40

The C# in `Assets\Scripts\Assembly-CSharp` was rewritten from the game's machine code. Scenes, sounds and pictures were
recovered from its data files with AssetRipper 2.0.0. `build.cmd` builds it with Unity 6000.0.59f2, the original's own
version, with no errors. It was played on Windows with the keyboard, all four chapters to the end, without an error in
Unity's log (2026-12-23).

How it was checked, with the port's own tools. The tools (`tools`) and the original's files (`game`) left the folder when
the port was finished; they are in the repository's history, up to commit c1add90:

- `tools\compare.py` compiles the C# and compares it with the original. All 1834 classes, fields and methods are the same,
  and so are the texts and decimal numbers in each method. Where the calls differ, the original's compiler had put a small
  method inside another one, or a "not equal" is written here as "equal" with the two branches swapped.
- `tools\recovered.py` counts the objects: every scene and every shared file has as many as the original.
- `tools\values.py` reads all 4803 of the game's own script objects from the original's raw bytes. All 21145 values are the
  same in the recovered project, and so is what each reference points to.
- All 1384 sounds have the original's channels, sample rate and length.
- All 436 sprites in the scenes have the original's drawing layer, order, colour and on/off, read from its raw bytes.
- Every scene was drawn in the Unity editor (2026-12-22), each location and each close-up character on its own, the way
  `LocationManager` and `CharacterManager` show them. Everything draws, and nothing is missing or out of place. The
  Intros of chapters 2 and 3 have no pictures, so they are black; the Credits and the splash screen's Intro have a black
  background, as in the original. Text on the screen (subtitles, buttons) was not part of the drawing.
- `tools\assemble.py` puts the project together from the recovered files and the C#.

Unity's other objects (animations, cameras, positions) were counted, but their values were not compared one by one.

The marks: INVENTED (made for the port, because the original's could not be recovered), MISSING (in the original, not
in the port yet), N-A (no meaning on Windows), PORT-SIDE (belongs to the port itself, such as its keys), FAITHFUL BUT
ODD (looks like a mistake, and is the original's own behaviour) and REQUESTED (different because it was asked for).

## Code

- PORT-SIDE: mouse and keyboard, in `Assets\Scripts\Port\PortInput.cs`. The original reads only touches. PortInput adds
  two fingers of its own, the left mouse button and Shift (moved with the arrow keys and Space), which `InputManager` reads
  together with the real touches, so everything else works as on the phone. `README.txt` has the keys. The changes in
  the original's code are marked `PORT:`:
  - `InputManager` reads `PortInput.touches` instead of `Input.touches`, in `SuspensionInitiate` and `CalculateInput`.
  - `InputManager.GetSkipInput` also skips on Enter. Enter does only the skip: a real three-finger tap also puts three
    fingers on the screen, with their sounds.
  - `WorldTutorialBossPuzzle` and `LockerBossPuzzle` read `PortInput.GetMouseButton(0)` and `GetMouseButtonDown(0)`
    instead of Unity's, so that Shift counts as the finger there too: on a phone, Unity reports a finger on the
    screen as mouse button 0.
  - `tools\compare.py` compiles the code with stand-ins for PortInput and PortSaves, and leaves both out of the
    comparison.
- PORT-SIDE: tones for the keyboard, in `Assets\Scripts\Port\PortTones.cs`, for the switches C (auto-center) and H (keep
  holding), and for the finger while keep holding is on. The game's own sounds cannot tell that: a finger put down and a
  finger lifted play the same recording (`InterfacePressRelease_SFX`). The tones are made by the code. Switching keep
  holding off lifts a finger that was kept down, with both tones, one after the other. The two switches
  are kept in `keyboard.txt`, next to Unity's log, because `SaveManager.ClearSaves` wipes everything in the saves.
- REQUESTED: the saves are in a file, `saves.txt`, next to Unity's log, in `Assets\Scripts\Port\PortSaves.cs`. The
  original saves with Unity's PlayerPrefs, which are a file on a phone and the registry on Windows. PortSaves has the
  same calls, and `SaveManager`, `AudioActLine` and `Localization` call it instead; each is marked `PORT:`. What is
  saved, and when, is the original's. A changed value is written after the frame it changed in, by a thread of its
  own. Checked outside the game on Unity's own Mono (2026-12-22): values kept over a restart, every kind of
  character, a file held by another program, and closing while a write is under way.
- N-A: Esc does nothing. The game has no menu to go back to, and the original reads no Back button.
- INVENTED: a few empty analytics calls. The original's analytics do nothing, and its compiler left no trace of which
  empty method was called. `_ = AnalyticsManager.Instance;` stands in those places. The `timed` value given to `LogEvent`
  in the puzzles is also not known. None of it has any effect.
- INVENTED: names of local variables, where the machine code has none. They have no effect either.
- Subtitles that speak of fingers and touching are left as they are: they are what the recordings say.
- The build's 13 warnings come from the original's own code: it calls `Application.LoadLevel` and `FindObjectOfType`,
  which Unity 6 marks as old, and has a field it never uses.

## Scenes, sounds and pictures

- INVENTED: 16 shaders in `Resources\shaders` are placeholders. Nothing in the game uses them: the materials use Unity's
  built-in shaders.
- PORT-SIDE: sounds are stored uncompressed (PCM). The original's are compressed, and compressing them again would change
  them. AssetRipper had also written the lowest quality for each of them.
- PORT-SIDE: pictures are stored uncompressed. Most of the original's are too; a few use a format made for phones.
- N-A: parts of Unity that the original game does not contain are left out of `Packages\manifest.json`.

## Settings

- PORT-SIDE: Windows uses the phone's quality level, Medium, instead of Ultra, Unity's default for a PC. Medium no longer
  waits for the screen (vSync), so the game runs at the 60 frames a second that `InputManager` asks for, as on the phone.
  A phone keeps to that number; a PC that waits for the screen would follow its refresh rate instead. `tools\assemble.py`
  makes both changes.
- REQUESTED: Unity's hardware statistics are switched off (`submitAnalytics: 0` in `ProjectSettings.asset`). The
  original has them on, so Unity's engine would tell Unity which graphics card and system the game runs on; the game
  does not need them. The game's own code sends nothing: it makes no network calls, and `AnalyticsManager` only counts
  touches. Checked in the built game (2026-12-22): a build with the setting on and one with it off differ in one byte,
  that flag, so a free Unity licence keeps it off.
- PORT-SIDE: the .exe has the game's own icon, its Android launcher icon (`game\res\mipmap-xxxhdpi-v4\app_icon.png`,
  192 by 192), copied unchanged to `Assets\Port`. `PortBuild.BuildWindows` gives it for every size Windows asks for,
  and Unity scales it. Without it, the .exe would have Unity's own icon. Checked in the built game (2026-12-22): the
  icon Windows shows for the .exe is the game's picture.

## Faithful but odd

- `AudioDialogButton.GetLength` looks for the recording without the language in front, unlike the code that plays it.
- `AudioRandomMulti` asks for a sound source on its own object instead of one from its list, in two places.
- `InputManager.CalculateInput` compares a distance with the number of suspensions.
- `LetterboxController`: once started, the routine runs until the next change of state stops it.
- 11 sprites have no picture, in the original too, and no animation gives them one: the receptionist's eyes, lids and an
  arm in chapters 1 and 3, the sidekick's arm in his office in the same chapters, and three bar smoke sprites in chapter 2.
- Many sprites name one of two drawing layers that the game's settings do not have; the original's settings have only
  the default layer too. In the editor's drawing, the splash screen's Intro shows its black background over the logo:
  both have the same layer and order.
- `SafeBossPuzzle`: the number of failed attempts is never counted up.
- `Localization.Get` asks for the text ending in " Mobile" first. That is the Android build's behaviour, and it is kept.
