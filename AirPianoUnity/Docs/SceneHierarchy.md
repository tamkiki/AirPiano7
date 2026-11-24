# Scene hierarchy

Both scenes save actual layout objects visible in Edit mode.

```text
AirPiano
|-- Managers
|   |-- GameModeManager      Levels, timing, scoring
|   |-- AudioManager         Playback and AudioListener
|   |-- ArduinoManager       Serial configuration and sensor input
|   |-- SceneManager         Background scene navigation
|   `-- GameManager          Playing, takes, Demo, replay
|-- Cameras
|   |-- BackgroundCamera     Letterbox background
|   `-- MainCamera           Game view and aspect adaptation
|-- Canvas                   Canvas, CanvasScaler, GraphicRaycaster
|   `-- Viewport             1280 x 720 design area
|       |-- Scene Objects
|       |   `-- Desert Flowers or Dino Orchard
|       `-- UI
|           |-- Panels       Controls, connection, songs, progress
|           |-- Piano Keyboard
|           |   |-- Seven piano keys / Key 1 ... Key 7
|           |   `-- Keyboard help
|           `-- Overlays
|               |-- COM port list
|               |-- Browse song library
|               |-- Sound settings overlay
|               `-- Challenge result overlay
`-- EventSystem              UI interaction dispatch
```

## Editing

- Serial settings: select `Managers/ArduinoManager` and edit ArduinoInput.
- Camera: select `Cameras/MainCamera`.
- Layout: edit the relevant panel/key RectTransform under Canvas. Runtime initialization reuses the authored layout.
- Visuals: select the object under Scene Objects; its component is `DesertFlowerView` or `DinoOrchardView`.

Panels and keys save layout scaffolding. Text, callbacks, song rows, apples, and audio voices are initialized in code. Dynamic song rows do not reuse objects pending destruction.

The visual scenes use Canvas UI meshes rather than 3D models. The persistent AirPiano root appears under DontDestroyOnLoad during Play mode. Duplicate roots loaded during navigation are disabled and destroyed. The retired Dream background has been removed. Temporarily hidden overlays and the alternate active presentation are still required.

A normal build does not regenerate the layout. **AirPiano > Tools > Recreate Scenes** recreates default scenes and overwrites hand-edited layouts. Exit Play mode before editing and saving changes that should persist.

## Using your own artwork

Replace the procedural view with UI Images or Sprite-based prefabs and Animator clips, connected to the existing note/judgment events. Keep animations as presentation; game timing and scoring remain in the managers. Animation completion must not trigger extra notes, recording entries, or scores.
