# AirPiano

## November 27, 2026 update

The current game is updated in the existing AirPianoUnity folder. Previous commits and existing files are preserved. See [11.27 version notes](AirPianoUnity/README-11.27.md). Version tag: v2026.11.27.

A Unity air-piano game with **Desert flower** and **Dino orchard** scenes, five difficulty levels, and Piano, Guitar, and Kantele sounds.

## Open the game

Use **Unity 2022.3.39f1**. In Unity Hub, add the **AirPianoUnity** folder, open either scene, and press Play:

- [DesertFlower.unity](AirPianoUnity/Assets/Scenes/DesertFlower.unity)
- [DinoOrchard.unity](AirPianoUnity/Assets/Scenes/DinoOrchard.unity)

On this Windows workstation, `Open-AirPiano.cmd` opens the project. On another computer, use Unity Hub if the launcher cannot locate Unity.

### Download and add to Unity Hub

1. On GitHub, choose **Code > Download ZIP**.
2. Extract the entire archive before opening the project.
3. In Unity Hub, choose **Add > Add project from disk** and select `AirPiano7-main/AirPianoUnity` inside the extracted directory. Do not select `AirPiano7-main` itself.
4. Confirm that the selected folder contains `Assets`, `Packages`, and `ProjectSettings/ProjectVersion.txt`, then open it with Unity **2022.3.39f1**.

If Hub reports **This project is not valid**, remove the stale entry from the Hub list and add the correct folder again. On the original workstation, the valid project path is `D:/projects/AirPiano_7Note_Work/AirPianoUnity`; the old `DesertBloomUnity` and outer workspace entries are not the active project.

## Arduino IDE firmware

- [AirPiano7Notes.ino](AirPianoUnity/Arduino/AirPiano7Notes/AirPiano7Notes.ino)
- [Wiring and upload instructions](AirPianoUnity/Arduino/README-Mega2560.md)

Board: **Arduino Mega or Mega 2560 / ATmega2560**. Port on this workstation: **COM3**. Communication: **9600 baud**. Disconnect Arduino in Unity and close serial monitors before uploading.

## Project guide

- [Run, play, and build](AirPianoUnity/README.md)
- [Project structure](AirPianoUnity/Docs/ProjectStructure.md)
- [Hierarchy and visual editing](AirPianoUnity/Docs/SceneHierarchy.md)
- [Game Mode scoring](AirPianoUnity/Docs/ScoringRules.md)

The repository contains game source, scenes, required assets and packages, firmware, build tools, and required third-party licenses/source material. Local archives, development history, test reports, recordings, screenshots, and Unity caches are excluded.

