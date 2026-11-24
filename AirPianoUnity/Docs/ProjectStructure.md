# Project structure

```text
Assets/
  Scripts/
    Core/                   App, scene entry, shared session, navigation
    Arduino/                Serial connection, protocol, input filtering
    Input/                  Piano-key interaction
    Audio/                  Playback, instruments, tuning
    Music/                  Song catalog, arrangement, MIDI parsing
    Gameplay/               Timing, scoring, feedback, levels
    UI/                     Controls, keyboard, dialogs
    Presentation/
      DesertFlower/         Procedural flower rendering
      DinoOrchard/          Procedural dinosaur and apple rendering
    Editor/
      Build/                Scene creation and Windows builds
  Audio/Resources/           Piano, Guitar, Kantele, tuning and sample banks
  Music/Resources/Scores/    Five playable scores, catalog, attributions
  Art/                      Art resource grouping
  Scenes/                   DesertFlower.unity, DinoOrchard.unity
  Plugins/                  TextMesh Pro fonts and plugin assets
Packages/                   Unity package manifest and bundled TMP package
ProjectSettings/            Unity project configuration
Arduino/                    Mega firmware and upload tools
Docs/                       Game setup and editing guides
Tools/Audio/                Included sample reconstruction/calibration tools
Tools/Editor/               Windows project launcher
Reference/Instruments/      Required licenses and Kantele source recordings
```

Keep asset `.meta` files when moving resources so scene references remain valid. Resources keys such as `Piano/C4` and `Scores/catalog` are used for runtime loading.

Each scene has an `AirPianoScene` entry and authored Managers, Cameras, Canvas, and EventSystem objects. `AirPianoSceneNavigation` loads the chosen scene while the persistent AirPiano root retains music, takes, scoring, UI, and the Arduino connection. The two presentations use the same game logic.

Local development tests, reports, history, retired assets, original web previews, caches, and builds are excluded from the repository. Optional verification code can be present locally, but is not needed to open, play, or build the published project.
