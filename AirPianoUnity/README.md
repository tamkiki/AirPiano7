# AirPiano

Open this folder in **Unity 2022.3.39f1**, not the repository root.

## Run and play

Open `Assets/Scenes/DesertFlower.unity` or `Assets/Scenes/DinoOrchard.unity` and press Play. Both scenes share the same music, recording, scoring, and Arduino session when switching backgrounds.

- Click a piano key, or press **1-7** or **A S D F G H J**.
- **Sound** selects Piano, Guitar, or Kantele, with solo and mixed playback.
- **Guide** controls visual guidance. **Reset / R** resets playback; **Demo / P** starts or stops the selected song demonstration.
- **Free Mode** records live playing. **Replay my playing / Space** replays that take; **New take** clears it.
- In **Game Mode**, browse the five songs, choose a speed, and start a level. Follow the highlighted key. Late notes remain available until played; their missed timing earns no credit. The run completes after the final note is played.
- Switching between **Desert flower** and **Dino orchard** changes presentation while preserving the shared session.

The five levels are Happy Birthday, Ukko Nooa, Ode to Joy, Canon in D, and Fur Elise. Harmony is permanently off; tuning is A4=440 Hz.

## Build Windows

Choose **AirPiano > Build Windows**. Output: `Build/Windows/AirPiano.exe`. Keep the entire Windows output folder together when running or distributing it, including license and instrument-source files copied by the builder.

The project uses the .NET Framework API compatibility level for `System.IO.Ports`. The bundled TextMesh Pro package is referenced locally in `Packages/manifest.json`.

## Arduino

Open [AirPiano7Notes.ino](Arduino/AirPiano7Notes/AirPiano7Notes.ino) in Arduino IDE. Select Mega 2560 / ATmega2560 and the actual serial port (COM3 on this workstation). See [wiring and upload instructions](Arduino/README-Mega2560.md) and [connection checklist](Arduino/READY-TO-CONNECT.md).

## Editing

- [Project structure](Docs/ProjectStructure.md)
- [Hierarchy and visual editing](Docs/SceneHierarchy.md)
- [Scoring rules](Docs/ScoringRules.md)

Music and instrument attributions remain with their assets. `Reference/Instruments/Kantele` and the associated licenses/reconstruction tools are retained for the included sample library; other development reference material is not required for the game and is excluded from Git.
