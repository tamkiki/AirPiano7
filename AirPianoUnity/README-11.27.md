# AirPianoUnity

AirPiano is a seven-zone rhythm and air-piano game for Unity **2022.3.39f1**. This snapshot includes Desert flower and Dino orchard, five song levels, Piano/Guitar/Kantele sounds, and Arduino Mega 2560 firmware.

## Download and open

1. Choose **Code > Download ZIP** and extract the entire archive, or clone this repository.
2. In Unity Hub, choose **Add > Add project from disk** and select the extracted **AirPiano7-main/AirPianoUnity** folder (or AirPianoUnity inside the clone folder).
3. Select the folder containing **Assets**, **Packages**, and **ProjectSettings**. The Unity project is the AirPianoUnity subfolder; do not select the outer repository folder.
4. Open with **Unity 2022.3.39f1**, wait for package and asset import, open `Assets/Scenes/DesertFlower.unity` or `Assets/Scenes/DinoOrchard.unity`, then press Play.

Use the same editor version on Windows and macOS. TextMesh Pro is bundled locally in `Packages`; no separate TMP import is needed. Windows can also use the launcher in the repository root; if Unity cannot be located, use Unity Hub. macOS users should open through Unity Hub.

## Play

- Press **1-7**, **A S D F G H J**, or click the seven keys.
- **Free Mode** records your playing. **Choose song** selects the song shared by **Practice** and **Guidance**. Practice follows your input; Guidance plays a single-instrument reference without scoring. **Replay my playing** preserves the recorded timing and instrument. **New take** starts fresh.
- **Game Mode > Choose level > Start Level** begins a scored challenge. Pale blue previews the key; gold marks its beat. A missed note stays available until played. The run ends after the final note.
- The five excerpts are **Happy Birthday**, **Ukko Nooa**, **Ode to Joy**, **Canon in D**, and **Fur Elise**. Default durations are approximately 14, 22, 23, 23, and 24 seconds, with five speed settings.
- **Settings** contains Sound, background and Arduino controls. Piano, Guitar and Kantele support solo or an explicit instrument mix. No automatic accompaniment, harmony, drone or reverb is added; tuning is A4=440 Hz.
- **My progress** stores attempts locally, comparing the same song, chart version and speed. Focus loss pauses scored challenges; return resumes after a two-second countdown.

Score is `round((100 * Perfect + 60 * Good - 20 * Wrong) / note count)`, clamped to 0-100. Miss earns zero. See [scoring rules](Docs/ScoringRules.md) for timing and penalties.

## Arduino Mega 2560

Open [AirPiano7Notes.ino](Arduino/AirPiano7Notes/AirPiano7Notes.ino) in Arduino IDE. Select **Mega 2560 / ATmega2560** and the actual serial port. The default Windows setup uses **COM3**, **9600 baud**. HC-SR04 wiring: **Trig D4**, **Echo D3**, **VCC 5V**, **GND GND**. Seven 10 cm zones map to A S D F G H J. Lift out of the zones and return to repeat a note.

Disconnect Unity and close serial monitors before uploading. See [wiring and upload](Arduino/README-Mega2560.md) and [connection checklist](Arduino/READY-TO-CONNECT.md). No Arduino is required for keyboard or mouse play.

## Display and builds

The shared layout uses native framebuffer rendering, bundled SDF fonts, uniform 16:9 letterboxing, full texture quality and GPU-supported MSAA up to 4x. Mac Retina support is enabled. Use at least a 1280x720 window for comfortable reading. **AirPiano > Display > Restore Sharp Game View** resets low-resolution Editor preview and zoom.

Choose **AirPiano > Build Windows** for `Build/Windows/AirPiano.exe`; keep that output folder and its accompanying license/source files together. macOS export uses **File > Build Settings > macOS** and requires the matching Unity build-support module. Native macOS/Metal, real Retina display behavior and physical sensor latency still require target-device testing; Windows resize and software input paths have been tested.

## Editing and included material

- [Project structure](Docs/ProjectStructure.md)
- [Hierarchy and visual editing](Docs/SceneHierarchy.md)
- [Scoring rules](Docs/ScoringRules.md)

The repository contains only the game project, firmware, required source material/licenses, reconstruction tools and setup guides. Unity caches, binaries, screenshots, recordings, test reports, local development logs, archives and retired web previews are excluded.

Third-party music and instrument attributions remain with their assets. Kantele source recordings, licenses and reconstruction tools are included under `Reference/Instruments` and `Tools/Audio`. See the corresponding notices for each asset's license.



