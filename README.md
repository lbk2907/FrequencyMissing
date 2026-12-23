# Frequency Missing for Windows (unofficial preservation port)

An unofficial Windows port of **Frequency Missing**, the point-and-click adventure game by the [University of Skövde](https://www.his.se/en/) that can be played by using sound only, made so that the game can also be played and kept on a PC.

## Ownership and purpose

**Frequency Missing, its name, story, design, audio, voice recordings, artwork, music and all other game content belong to the University of Skövde (Sweden) and the game's makers.** This repository is not affiliated with, endorsed by or supported by the University of Skövde. No rights to the game are claimed here.

You play Patricia, a young radio reporter in her first job, whose friend and colleague Richard has been missing for three days. The game came out of a project on [inclusive game design](https://www.his.se/en/about-us/staff/henrik.engstrom/game-development) at the university: blind and sighted players play the same game.

The university offers the original free of charge for phones and tablets, on [Google Play](https://play.google.com/store/apps/details?id=se.his.frequency.missing) and in the [App Store](https://apps.apple.com/us/app/frequency-missing/id1398341698). If you have a phone, please play it there.

This project exists to **preserve the game** and keep it playable on a PC. It was made for personal use. Please support the original creators.

## What this is

The project was rebuilt from the Android release (`se.his.frequency.missing` 0.40, Unity 6000.0.59f2, IL2CPP) into a Unity project that builds for Windows:

- The scenes, sounds and pictures were recovered with AssetRipper.
- The game code was rewritten in C# from the phone version's machine code, one method at a time.
- Every change made for the port is marked with a `PORT:` comment in the code.
- Port-only code lives in `Assets/Scripts/Port` and `Assets/Editor/Port`.

The game itself is a faithful port: its story, voices, sounds, pictures, puzzles and rules are the phone version's, its oddities included. The controls are not: the phone version is played by touch only, so everything about the keyboard and the mouse was made for Windows.

### Removed

This told Unity, the engine's maker, which graphics card and system the game runs on, and the game does not need it:

- Unity's hardware statistics (switched off)

The game's own code sends nothing over the network.

### Added for Windows

[Controls](#controls) explains each key.

- **The keyboard as the finger on the screen:** Shift puts it down and lifts it, and the arrow keys move it.
- **The mouse as the finger on the screen**, with the left button.
- **Space** puts the keyboard's finger in the middle of the screen.
- **Auto-center (C)**, off at first: the keyboard's finger goes back to the middle each time it is lifted.
- **Keep holding (H)**, off at first: Shift is pressed once to put the finger down and again to lift it, instead of held.
- **Short tones** for the two switches, and for the finger while keep holding is on. The game's own sounds for a finger put down and a finger lifted are the same recording, so they cannot tell the two apart.
- **Enter** skips a spoken line, in place of a tap with three fingers. A touch screen still has the tap.

### Changed

- **Saves are in a file**, as on the phone. Unity would keep them in the registry on Windows. What is saved, and when, is the original's.
- **Sounds and pictures are stored uncompressed**, because compressing them again would change them. That makes the game larger than on the phone, about 900 MB; it sounds and looks the same.
- **The phone's picture quality and its 60 frames a second** are kept. Unity would use its highest quality on a PC, and follow the screen's refresh rate.
- **The .exe has the game's own icon**, the one the Android version has.
- **16 shaders are placeholders**, because they could not be recovered. Nothing in the game uses them.
- **Parts of Unity that the original does not contain** are left out.
- **A few calls to the game's empty analytics** are stand-ins, in seven places. The original's analytics do nothing, and its machine code does not show which of the empty methods was called, nor one value (`timed`) that the puzzles give them. This has no effect.
- **Some names inside the code**, of local variables, were made up, because the machine code does not hold them. This has no effect either.

### Oddities of the original, kept as they are

These look like mistakes, but the phone version does the same:

- Subtitles and voices speak of fingers and touching. They are left as recorded.
- 11 sprites have no picture: the receptionist's eyes, lids and an arm in chapters 1 and 3, the sidekick's arm in his office in the same chapters, and three smoke sprites in the bar in chapter 2.
- Many sprites name one of two drawing layers that the game's settings do not have.
- The game looks for texts ending in " Mobile" first (`Localization.Get`). That is how the Android version behaves.
- `AudioDialogButton.GetLength` looks for a recording without the language in front of its name, unlike the code that plays it.
- `AudioRandomMulti` asks for a sound source on its own object instead of one from its list, in two places.
- `InputManager.CalculateInput` compares a distance with the number of suspensions.
- `LetterboxController`: once started, its routine runs until the next change of state stops it.
- `SafeBossPuzzle` never counts up the number of failed attempts.

## Playing

Start `Frequency Missing.exe` in `build\Frequency Missing`. That whole folder is the game: it can be copied anywhere, and it needs nothing installed. It plays best with headphones. It opens full screen; Alt+F4 closes it.

The game speaks with its own recordings, in English. Its files also hold Swedish texts, but nothing in the game switches to them, on the phone either.

## Controls

On the phone, one finger explores the screen: what is under it is heard, and lifting it on something uses it. A tap with three fingers skips a spoken line. The Windows version gives you that finger twice over, on the keyboard and on the mouse.

### Keyboard

- **Shift** (left or right), held down: the finger is on the screen. Let go of Shift to lift it, which uses what is under it. The next time, it goes down where you lifted it; when the game starts, in the middle of the screen.
- **Arrow keys:** move the finger, half the screen's height a second, whether it is on the screen or lifted. A lifted finger is not heard. It stops at the edges of the screen. For small steps, such as in the turning puzzles, tap an arrow key quickly.
- **Space:** put the finger in the middle of the screen. While the finger is on the screen, it moves there without using anything. In a turning puzzle this counts as turning.
- **C:** switch auto-center on or off. When it is on, the finger goes back to the middle each time you lift it, and the arrow keys move it only while it is on the screen. Switching it on moves a lifted finger to the middle at once. A finger that is on the screen carries on as normal, and goes to the middle when you lift it.
- **H:** switch keep holding on or off. When it is on, you need not hold Shift: press it to put the finger down, and press it again to lift it. Switching it off while the finger is on the screen lifts the finger, which uses what is under it, as letting go of Shift does. If you are holding Shift just then, it is lifted when you let go.
- **Enter:** skip a spoken line, as the three-finger tap does.
- **Esc** does nothing: the game has no menu to go back to, and the original reads no Back button.

### The keyboard's tones

These are not in the original game:

- Two rising notes: a switch is on.
- Two falling notes: a switch is off. The notes for keep holding are higher than the ones for auto-center.
- One high note, with keep holding on: the finger is on the screen.
- One low note, with keep holding on: the finger is lifted.
- Two falling notes and then the low one: keep holding is off, and the finger is lifted.

Both switches are off at first, and the game remembers them.

### Mouse

- Hold the left button: the finger is on the screen where the pointer is. Move the mouse to drag it, and let go to lift it.

### Good to know

- While a scene plays by itself, the keys and their tones still work, but the game does not follow the finger, as on the phone: nothing under it is heard, and lifting it uses nothing. A finger that is on the screen when the scene ends is followed from there.
- Enter skips a line only where the original lets you skip it.
- The keyboard and the mouse can be used together, as two fingers. As on the phone, a second finger put down while one is already on the screen is not followed.
- A touch screen works as it does on the phone; the mouse is then left alone while the screen is touched.

## Building

Building needs Windows (64-bit), a free Unity account, and about 14 GB of free space: Unity 6000.0.59f2 is a 4.1 GB download and takes about 7.3 GB once installed, and a build adds about 2.7 GB. That is the Unity version the original game was made with, and the project is built with it.

### 1. Download Unity Hub

Unity Hub is Unity's own free launcher, from [unity.com/download](https://unity.com/download). It holds the licence that Unity needs to build, even from the command line.

### 2. Install Unity Hub

Run the installer you downloaded.

### 3. Sign in to Unity Hub

Open Unity Hub and sign in with your Unity account. If you have none, make one at [id.unity.com](https://id.unity.com); it is free.

### 4. Add a licence

In Unity Hub, add a free Personal licence under Settings, Licenses.

### 5. Download Unity 6000.0.59f2

Download its installer from Unity:

- [UnitySetup64-6000.0.59f2.exe](https://download.unity3d.com/download_unity/ef281c76c3c1/Windows64EditorInstaller/UnitySetup64-6000.0.59f2.exe) (4.1 GB), or
- the 6000.0.59f2 entry in [Unity's download archive](https://unity.com/releases/editor/archive), which lists every version.

### 6. Install Unity 6000.0.59f2

Run the installer. It already has everything needed to build for Windows, so no extra parts (modules) have to be chosen. It may be installed in any folder; `build.cmd` asks where it is.

### 7. Run build.cmd

Open `build.cmd` in this folder, or run it from PowerShell in this folder:

```
& '.\build.cmd'
```

### 8. Tell build.cmd where Unity is

`build.cmd` asks where Unity 6000.0.59f2's `Unity.exe` is, and shows a path:

- Press Enter to use that path.
- Or type or paste another one, for example `D:\Tools\Unity 6000.0.59f2\Editor\Unity.exe`. Unity's own folder, or its `Editor` folder, works too.

The path shown is the one used last time, which `build.cmd` keeps in `build-settings.txt`. That file belongs to this PC only, so `.gitignore` leaves it out of the repository; delete it to start again. The first time, the path shown is Unity Hub's own folder for editors. After three paths with no `Unity.exe`, `build.cmd` stops.

### 9. Wait for the build

Unity builds without opening its window. The first build takes about 4 minutes, because Unity imports every file of the project first; it keeps that work in the `Library` folder, so later builds take under a minute. At the end, `build.cmd` says whether it worked. Unity's 13 warnings come from the original's own code, which uses commands that Unity 6 calls old and has a field it never uses.

### Where things end up

- **The game:** `Frequency Missing.exe` in `build\Frequency Missing`. That whole folder is the game: it can be copied anywhere.
- **Unity's report:** `build\unity.log`. When the build fails, the reason is in it.
- **Unity's working files:** the `Library`, `Logs` and `UserSettings` folders. They are made again when they are missing.

The `build` folder can be deleted at any time: the next build makes it again.

### Building without build.cmd

`build.cmd` runs the editor method `PortBuild.BuildWindows`. It can also be run by hand, or from Unity's own window, with this folder opened as a project. Make the `build` folder first if it is not there, for Unity's report:

```
Unity.exe -batchmode -quit -projectPath <this folder> -buildTarget Win64 -executeMethod PortBuild.BuildWindows -logFile build\unity.log
```

## What is in this folder

- `Assets`: the game.
  - `Scripts/Assembly-CSharp`: the rewritten C#.
  - `Scripts/Port`: the port's own code, which is the controls, their tones and the saves.
  - `Editor/Port`: the script that builds the game.
  - `Port`: the game's own icon, which the build gives the .exe.
  - Everything else: the recovered scenes, sounds and pictures.
- `Packages`: the list of Unity's parts that the game uses.
- `ProjectSettings`: the game's settings in Unity.
- `build.cmd`: builds the game.
- `README.md`: this file.
- `.gitignore` and `.gitattributes`: what Git leaves out, and which line endings it uses.

## Saves

Progress is saved as you go. Everything the game keeps is in `%USERPROFILE%\AppData\LocalLow\University of Skövde\Frequency Missing`:

- `saves.txt`: your progress. After the last chapter the game clears it, as the original does.
- `keyboard.txt`: the keyboard's two switches, C and H. A new game does not change them.
- `Player.log`: Unity's log of the last run.

To keep a copy of your progress, or to take it to another computer, close the game and copy that folder. Unity itself still keeps a few values of its own in the registry, such as the window's size, but none of your progress.

## How it was made and checked

The port is finished, so what it was made with is no longer in this folder: the original's own files, the listings of its code, the tools, and the longer notes on every difference (`docs/DIVERGENCES.md`). They are in the repository's history, up to commit `c1add90`, whose `README.txt` says how to use them.

1. The original's machine code was listed class by class, with the names the game itself holds, and the C# was written from those listings.
2. A tool compiled the C# and compared it with the original.
3. [AssetRipper 2.0.0](https://github.com/AssetRipper/AssetRipper/releases/tag/2.0.0) recovered the scenes, sounds and pictures, and other tools compared them with the original's data files.

The results:

- **Code:** all 1834 classes, fields and methods are the same, and so are the texts and decimal numbers in each method. Where the calls differ, the original's compiler had put a small method inside another one, or a "not equal" is written here as "equal" with the two branches swapped.
- **Objects:** every scene and every shared file has as many as the original.
- **Values:** all 21145 values of the game's 4803 script objects are the same, and so is what each reference points to.
- **Sounds:** all 1384 have the original's channels, sample rate and length.
- **Pictures:** all 436 sprites in the scenes have the original's drawing layer, order, colour and on/off.
- **Scenes:** each location and each close-up character was drawn on its own in Unity's editor. Nothing is missing or out of place. Text on the screen, such as subtitles and buttons, was not part of that.
- **Playing:** the game was played on Windows with the keyboard, all four chapters to the end, without an error in Unity's log.

Unity's other objects (animations, cameras, positions) were counted, but their values were not compared one by one.

## Credits

- **Frequency Missing:** University of Skövde. All rights to the original game belong to the university and the game's makers. The game's own credits name them:
  - **Created by:** Per Anders Östblad, Linus Nordgren, Arslan Tursic, Henrik Engström, Marcus Landén, Jenny Brusk, Karl Foogel, Joel Sandberg, Emil Bergqvist, Timmy Midhamn, Ulf Wilhelmsson, Michael Schwalbe, Adriane Kuzminzki and others.
  - **Voices:** Chelsea Spirito, Joe Thomas, Jay Preston, Ahmad Abu-Duff, Aaron Trimble, Michael Schwalbe, Ellen Dubin, Lissa Holloway-Attaway, Andy Barnett, Todd Haberkorn, Joe Zieja, Jared Martzell, Tammy Ryan, Laila Berzins, Andrea Gibson and Jean-Francois Donaldson.
- **Windows port:** made for personal use and preservation.
- **AssetRipper:** recovered the scenes, sounds and pictures.
