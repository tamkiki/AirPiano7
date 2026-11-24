# Hierarchy 场景层级

两个场景都保存了实际对象，编辑模式即可展开查看。花朵场景和恐龙场景使用相同组织方式，各自保存对应的视觉根对象。

```text
AirPiano
├─ Managers
│  ├─ GameModeManager       关卡与计分
│  ├─ AudioManager          音频与 AudioListener
│  ├─ ArduinoManager        串口配置和传感器输入
│  ├─ SceneManager          两种背景的场景切换
│  └─ GameManager           弹奏、录音、Demo、回放
├─ Cameras
│  ├─ BackgroundCamera      留黑边区域背景
│  └─ MainCamera            游戏摄像机和视口适配
├─ Canvas                   实际 Canvas / Scaler / Raycaster
│  └─ Viewport              1280×720设计区域
│     ├─ Scene Objects
│     │  └─ Desert Flowers 或 Dino Orchard
│     └─ UI
│        ├─ Panels
│        │  ├─ Performance controls
│        │  ├─ Arduino connection
│        │  ├─ Your performance
│        │  ├─ Song library
│        │  ├─ Background selection
│        │  └─ 提示、进度和音符读数
│        ├─ Piano Keyboard
│        │  ├─ Seven piano keys
│        │  │  ├─ Key 1
│        │  │  ├─ …
│        │  │  └─ Key 7
│        │  └─ Keyboard help
│        └─ Overlays
│           ├─ COM port list
│           ├─ Browse song library
│           ├─ Sound settings overlay
│           └─ Challenge result overlay
└─ EventSystem              UI点击和键盘事件
```

## 编辑方法

- 串口参数：选择 `Managers/ArduinoManager`，在 Inspector 中配置 ArduinoInput。
- 摄像机：选择 `Cameras/MainCamera`。
- 界面位置：修改 Canvas 下对应面板或琴键的 RectTransform。运行时复用已保存的布局，不另建一份覆盖这些对象。
- 背景绘制：选择 Scene Objects 中的视觉对象，代码分别为 DesertFlowerView、DinoOrchardView。

面板与七键保存的是布局骨架；动态文字、点击回调、曲库项、苹果和音频声部仍由代码在运行时初始化。动态曲库控件不会复用已经准备销毁的旧实例。

视觉通过 Canvas 的原生UI网格绘制，因此 Scene Objects 在 Canvas 内，而不是3D世界的根节点。播放期间整个 AirPiano 根对象进入 DontDestroyOnLoad，背景切换保留同一套管理器、Canvas、录音和串口。

旧版 Legacy Dream 背景及资源已删除。切换场景加载出的重复 AirPiano 根对象会先停用再销毁，不在 Hierarchy 留下无用副本。花朵和恐龙两个视觉对象仍由同一会话使用；Overlays 下暂时关闭的曲库、音色和成绩弹窗也仍在使用，不能当作废弃对象删除。

普通 Build 不重建布局。菜单 `AirPiano/Tools/Recreate Scenes` 会重新生成默认场景，覆盖手工布局；修改前的启动器版本已保存在 `Reference/RetiredScenes/BeforeAuthoredHierarchy`。
