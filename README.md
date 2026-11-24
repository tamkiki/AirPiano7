# AirPiano

A Unity air-piano game with **Desert flower** and **Dino orchard** scenes, five difficulty levels, and Piano, Guitar, and Kantele sounds.

## Open the game

Use **Unity 2022.3.39f1**. In Unity Hub, add the **AirPianoUnity** folder, open either scene, and press Play:

- [DesertFlower.unity](AirPianoUnity/Assets/Scenes/DesertFlower.unity)
- [DinoOrchard.unity](AirPianoUnity/Assets/Scenes/DinoOrchard.unity)

On this Windows workstation, `Open-AirPiano.cmd` opens the project. On another computer, use Unity Hub if the launcher cannot locate Unity.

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
