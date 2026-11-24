# 项目目录

按 Unity 项目中的文件类型划分，全部代码统一放在 Scripts，音频文件放在 Audio。

```text
Assets/
  Scripts/                  全部 C# 代码
    Core/                   主程序、场景入口和切换
    Arduino/                Arduino连接、串口协议及重复输入过滤
    Input/                  琴键点击与按压反馈
    Audio/                  播放、音色与调音代码
    Music/                  曲库、编曲与MIDI代码
    Gameplay/               计分、关卡和判定
    UI/                     界面代码
    Presentation/           花朵与恐龙绘制代码
      DesertFlower/
      DinoOrchard/
    Editor/                 构建、预览和硬件测试工具
    Tests/                  自动测试代码
    Legacy/                 旧背景兼容代码
  Audio/                    声音文件及采样配置
    Resources/
      Piano/
      Instruments/          Guitar、Kantele与音色/调音清单
  Music/                    歌曲资源
    Resources/Scores/       MIDI、曲谱和曲库清单
  Art/                      图片等美术资源
    Resources/Dream/        保留的旧背景素材
  Scenes/                   两个游戏场景
    DesertFlower.unity
    DinoOrchard.unity
  Plugins/                  第三方插件资源
    TextMesh Pro/
```

Scripts/Audio 放音频处理代码；顶层 Audio 放声音文件。Scripts/Music 放歌曲处理代码；顶层 Music 放乐谱数据。没有添加空的 Prefabs、Materials 等文件夹；后续实际用到时再创建。

各资源类别内部的 Resources 是 Unity 动态加载要求。资源键（如 Piano/C4、Scores/catalog）保持不变，移动文件时保留 .meta 标识，避免引用丢失。

## 场景与会话

两个场景各有 AirPianoScene 入口和保存好的 Managers、Cameras、Canvas、EventSystem，都可独立 Play。AirPianoSceneNavigation 切换实际场景；AirPiano 根对象共用并保留音乐、录音、计分、界面和 Arduino 串口，不复制业务逻辑。完整对象树及编辑位置见 SceneHierarchy.md。花朵和恐龙仍是程序化绘制，分别修改 Scripts/Presentation 下的 DesertFlowerView.cs、DinoOrchardView.cs。

当前 Arduino 连接脚本是 Assets/Scripts/Arduino/ArduinoInput.cs。固件在工程根目录 Arduino/AirPiano7Notes/AirPiano7Notes.ino，COM3、9600，Trig D4、Echo D3，每10cm对应A/S/D/F/G/H/J。

工程外的目录保持原用途：Docs 为说明，Tools 为开发脚本，Reports 为测试输出，Reference 为原始资料，Build 为运行版，工作区 Archive 为历史工程。旧文件未删除。
