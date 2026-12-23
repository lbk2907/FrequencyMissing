Frequency Missing for Windows

The original game, Frequency Missing for Android (se.his.frequency.missing), is by the University of Skövde,
and all rights to it belong to its makers. This Windows version was made for personal use and preservation only.


What this is

A Windows version of the Android release (se.his.frequency.missing 0.40, Unity 6000.0.59f2, IL2CPP). The game's code
was rewritten in C# from the phone version's machine code, one method at a time, and its scenes, sounds and pictures
were recovered from its data files unchanged. It is built with Unity 6000.0.59f2, the version the original was made
with.

The game itself is a faithful port: its story, voices, sounds, pictures, puzzles and rules are the phone version's,
its oddities included. The controls are not: the phone version is played by touch only, so everything about the
keyboard and the mouse was made for Windows. The next three sections say what was removed, added and changed.
docs\DIVERGENCES.md lists every difference in full, and how it was checked.


Removed

This told Unity, the engine's maker, which graphics card and system the game runs on, and the game does not need it:

- Unity's hardware statistics (switched off)

The game's own code sends nothing over the network.


Added for Windows

"Controls" explains each key.

- The keyboard as the finger on the screen: Shift puts it down and lifts it, and the arrow keys move it.
- The mouse as the finger on the screen, with the left button.
- Space, which puts the keyboard's finger in the middle of the screen.
- Auto-center (C), off at first: the keyboard's finger goes back to the middle each time it is lifted.
- Keep holding (H), off at first: Shift is pressed once to put the finger down and again to lift it, instead of held.
- Short tones for the two switches, and for the finger while keep holding is on: the game's own sounds for a finger
  put down and a finger lifted are the same recording.
- Enter, which skips a spoken line, in place of a tap with three fingers. A touch screen still has the tap.


Changed

- The saves are in a file, as on the phone. Unity would keep them in the registry on Windows. "Playing" says where the
  file is.


Playing

Start Frequency Missing.exe in build\Frequency Missing. That whole folder is the game: it can be copied anywhere, and
it needs nothing installed. It opens full screen; Alt+F4 closes it.
The game speaks with its own recordings, in English. Its files also hold Swedish texts, but nothing in the game
switches to them, on the phone either.
Progress is saved as you go. Everything the game keeps is in this folder:
    %USERPROFILE%\AppData\LocalLow\University of Skövde\Frequency Missing
- saves.txt: your progress. After the last chapter the game clears it, as the original does.
- keyboard.txt: the two switches of the keyboard (see "Controls"). A new game does not change them.
- Player.log: Unity's log of the last run.
To keep a copy of your progress, or to take it to another computer, close the game and copy that folder. Unity itself
still keeps a few values of its own in the registry, such as the window's size, but none of your progress.


Controls

On the phone, one finger explores the screen: what is under it is heard, and lifting it on something uses it. A tap
with three fingers skips a spoken line. The Windows version gives you that finger twice over.

The keyboard:
- Shift (left or right), held down: the finger is on the screen. Let go of Shift to lift it, which uses what is under
  it. The next time, it goes down where you lifted it; when the game starts, in the middle of the screen.
- Arrow keys: move the finger, half the screen's height a second, whether it is on the screen or lifted. A lifted
  finger is not heard. It stops at the edges of the screen. For small steps, such as in the turning puzzles, tap an
  arrow key quickly.
- Space: put the finger in the middle of the screen. While the finger is on the screen, it moves there without using
  anything. In a turning puzzle this counts as turning.
- C: switch auto-center on or off. When it is on, the finger goes back to the middle each time you lift it, and the
  arrow keys move it only while it is on the screen. Switching it on moves a lifted finger to the middle at once. A
  finger that is on the screen carries on as normal, and goes to the middle when you lift it.
- H: switch keep holding on or off. When it is on, you need not hold Shift: press it to put the finger down, and
  press it again to lift it. Switching it off while the finger is on the screen lifts the finger, which uses what is
  under it, as letting go of Shift does. If you are holding Shift just then, it is lifted when you let go.
- Enter: skip a spoken line, as the three-finger tap does.
- Esc does nothing: the game has no menu to go back to, and the original reads no Back button.

The keyboard's tones, which are not in the original game:
- Two rising notes: a switch is on. Two falling notes: it is off. The notes for keep holding are higher than the ones
  for auto-center.
- With keep holding on, one high note: the finger is on the screen. One low note: it is lifted.
- Two falling notes and then the low one: keep holding is off, and the finger is lifted.
Both switches are off at first, and the game remembers them in
%USERPROFILE%\AppData\LocalLow\University of Skövde\Frequency Missing\keyboard.txt.

The mouse:
- Hold the left button: the finger is on the screen where the pointer is. Move the mouse to drag it, and let go to
  lift it.

While a scene plays by itself, the keys and their tones still work, but the game does not follow the finger, as on the
phone: nothing under it is heard, and lifting it uses nothing. A finger that is on the screen when the scene ends is
followed from there. Enter skips a line only where the original lets you skip it.

The keyboard and the mouse can be used together, as two fingers. As on the phone, a second finger put down while one
is already on the screen is not followed.
A touch screen works as it does on the phone; the mouse is then left alone while the screen is touched.
What the game's voices and subtitles say about fingers and touching is left as recorded.


What is in this folder

build.cmd
    Builds the game into build\Frequency Missing (see "How to build").
unity
    The Unity project: the rewritten C# in Assets\Scripts\Assembly-CSharp, the port's own code in Assets\Scripts\Port
    (the controls and the saves) and Assets\Editor\Port (the build), the game's own icon in Assets\Port, which the
    build gives the .exe, and the recovered scenes, sounds and pictures.
game
    The original's own files, unchanged, as tools\unpack.py takes them out of the .apks: its code
    (lib\arm64-v8a\libil2cpp.so, with the names in assets\bin\Data\Managed\Metadata\global-metadata.dat), its
    scenes, sounds and pictures (data.unity3d and the .resource files in assets\bin\Data) and its largest icon
    (res\mipmap-xxxhdpi-v4\app_icon.png). The tools read the original from here, so a copy of this folder can check
    the port without the .apks. The game cannot be played from here.
    Only what the port and its tools need is kept. The rest stays in the .apks: Unity's own engine files (libunity.so,
    libmain.so, its default resources), Unity's start-up settings, the smaller and round icons, Android's own files
    (the manifests, the signatures, resources.arsc and res\xml), and classes.dex, which holds only Unity's Android
    starter, its Android sound driver and Google Play's download helpers. The game's code never calls it.
docs
    DIVERGENCES.md: every difference from the original, and how the port was checked.
analysis
    The original's code, listed class by class with its own names, as the rewrite was made from.
    tools\decompile.py makes it again from game.
tools
    The Python tools the port was made and checked with (see "How the project was made").

Not in the repository:
original
    The Android game it was made from, as an .apks file (a zip of APKs). It is over GitHub's limit of 100 MB for a
    file; what the port needs from it is in game. Bring your own copy and put it in a folder named original here to
    unpack it again. Building the game does not need it.
tools\AssetRipper 2.0.0
    AssetRipper, the program that recovered the scenes, sounds and pictures. It is not part of this project, and it is
    over GitHub's limit too. It is only needed to make the unity folder again from the original, never to build the
    game. To get it, unpack AssetRipper_win_x64.zip into this folder:
        https://github.com/AssetRipper/AssetRipper/releases/tag/2.0.0
build-settings.txt
    Made by build.cmd: the path to Unity.exe that it used last. It belongs to this PC only.
Made while building or by the tools (delete them to clean the folder; the whole build folder can go):
    build\Frequency Missing
                      the game
    build\unity.log   Unity's report of the last build
    build\data        the game's data.unity3d unpacked into its data files (tools\unbundle.cs)
    build\ripped      the scenes, sounds and pictures as AssetRipper recovered them; tools\assemble.py makes the
                      unity folder from them. AssetRipper makes them again when they are needed
    build\compare     the results of tools\compare.py
    unity\Library     Unity's own working files, made again on the next build (it takes about 4 minutes then)


How to build

Building needs Windows (64-bit), a free Unity account, and about 14 GB of free space: Unity 6000.0.59f2 is a 4.1 GB
download and takes about 7.3 GB once installed, and a build adds about 2.7 GB (Unity's working files and the game).
That is the Unity version the original game was made with, and the project is built with it.

1. Download Unity Hub
   Unity Hub is Unity's own free launcher, from unity.com/download. It holds the licence that Unity needs to build,
   even from the command line.

2. Install Unity Hub
   Run the installer you downloaded.

3. Sign in to Unity Hub
   Open Unity Hub and sign in with your Unity account. If you have none, make one at id.unity.com; it is free.

4. Add a licence
   In Unity Hub, add a free Personal licence under Settings, Licenses.

5. Download Unity 6000.0.59f2
   Download its installer from Unity (4.1 GB):
       https://download.unity3d.com/download_unity/ef281c76c3c1/Windows64EditorInstaller/UnitySetup64-6000.0.59f2.exe
   Or find 6000.0.59f2 in Unity's download archive, unity.com/releases/editor/archive, which lists every version.

6. Install Unity 6000.0.59f2
   Run the installer. It already has everything needed to build for Windows, so no extra parts (modules) have to be
   chosen. It may be installed in any folder; build.cmd asks where it is.

7. Run build.cmd
   Run it from PowerShell in this folder:
       & '.\build.cmd'

8. Tell build.cmd where Unity is
   build.cmd asks where Unity 6000.0.59f2's Unity.exe is, and shows a path.
   - Press Enter to use that path.
   - Or type or paste another one, for example D:\Tools\Unity 6000.0.59f2\Editor\Unity.exe. Unity's own folder, or
     its Editor folder, works too.
   The path shown is the one used last time, which build.cmd keeps in build-settings.txt; delete that file to start
   again. The first time, it is Unity Hub's own folder for editors. After three paths with no Unity.exe, build.cmd
   stops.

9. Wait for the build
   Unity builds without opening its window. The first build takes about 4 minutes, because Unity imports every file
   of the project first; later ones take under a minute. At the end, build.cmd says whether it worked. The game is
   then in build\Frequency Missing, and Unity's report in build\unity.log. Unity's 13 warnings come from the
   original's own code, which uses commands that Unity 6 calls old.

Building without build.cmd
build.cmd runs the editor method PortBuild.BuildWindows. It can also be run by hand from this folder, as one line.
Make the build folder first if it is not there, for Unity's report:
    Unity.exe -batchmode -quit -projectPath unity -buildTarget Win64 -executeMethod PortBuild.BuildWindows
        -logFile build\unity.log


How the project was made

Each step can be run again; the folders they make are listed above. The tools need Python 3. tools\decompile.py,
tools\raw.py and tools\compare.py also need the Python module capstone (py -3 -m pip install capstone), and
tools\compare.py the .NET SDK.
1. tools\unpack.py unpacks your copy of the .apks, in original\, into game. A copy of this folder already has it.
2. tools\decompile.py lists the original's code into analysis; tools\raw.py shows a method's machine code.
3. The C# was written from those listings, and tools\compare.py compiles it without Unity and compares it with the
   original: classes, fields, methods, the methods they call, texts and numbers.
4. AssetRipper 2.0.0 recovered the scenes, sounds and pictures from game into build\ripped. To do it again, start
   tools\AssetRipper 2.0.0\AssetRipper.GUI.Free.exe, which opens its page in your browser. Open the game folder there,
   and export it as a Unity project into build\ripped.
5. tools\unbundle.cs unpacks the game's data.unity3d into build\data (it needs the .NET SDK):
       dotnet run tools\unbundle.cs -- game\assets\bin\Data\data.unity3d build\data
   tools\recovered.py and tools\values.py then compare what AssetRipper recovered with those files:
       py -3 -X utf8 tools\recovered.py build\data build\ripped\ExportedProject
       py -3 -X utf8 tools\values.py build\data build\ripped\ExportedProject
6. tools\assemble.py puts the unity folder together from build\ripped and the C#:
       py -3 -X utf8 tools\assemble.py build\ripped\ExportedProject "<the Unity 6000.0.59f2 folder>"
   It sets the sounds and pictures to be stored uncompressed, connects the scenes to the C# and to Unity's own
   interface package, and gives Windows the phone's quality settings. It changes nothing in the C#.
