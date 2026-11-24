# AirPiano

Unity **2022.3.39f1**。在 Unity Hub 打开本文件夹，不要打开工作区根目录或 Archive 中的工程。

## 从这里开始

- 花朵场景：`Assets/Scenes/DesertFlower.unity`
- 小恐龙场景：`Assets/Scenes/DinoOrchard.unity`
- Arduino 连接代码：`Assets/Scripts/Arduino/ArduinoInput.cs`
- Arduino 固件：`Arduino/AirPiano7Notes/AirPiano7Notes.ino`
- [目录与场景结构](Docs/ProjectStructure.md)
- [Hierarchy 对象层级](Docs/SceneHierarchy.md)
- [Game Mode评分规则](Docs/ScoringRules.md)
- [Arduino 连接步骤](Arduino/READY-TO-CONNECT.md)
- [测试记录](Docs/Validation.md)

双击任一场景后 Play 即可。背景按钮切换到另一个实际 Unity 场景；音乐、录音、计分和 Arduino 会话共用并保留。编辑器菜单 **AirPiano → Open Desert Flower / Open Dino Orchard** 可直接打开场景。

Windows 程序为 `Build/Windows/AirPiano.exe`，运行或分发时保留整个 Windows 文件夹。使用 **AirPiano → Build Windows** 重建。旧的产品设置与成绩存储键保持不变，避免更名导致历史成绩丢失。

## 开发内容

| 目录 | 内容 |
| --- | --- |
| `Assets/Scenes` | 两个游戏场景 |
| `Assets/Scripts` | 全部代码；Editor 和 Tests 也在此目录中 |
| `Assets/Audio` | 钢琴、吉他、Kantele 采样与调音配置 |
| `Assets/Music` | 五首曲目的 MIDI、曲谱与曲库配置 |
| `Assets/Art` | 图片和美术资源 |
| `Assets/Plugins` | TextMesh Pro 字体与插件资源 |
| `Arduino` | Mega 2560 固件和编译/上传脚本 |
| `Docs` | 当前说明；旧说明在 History 中 |
| `Tools` | Audio、Music、Tests 三类开发脚本 |
| `Reference` | 原始录音、曲谱、许可与退役资产，不参与 Unity 导入 |
| `Reports` | 当前日志、截图；过去的输出集中在 History 中 |
| `Build` | Windows 可运行版本 |

`Library`、`Temp`、`UserSettings` 是 Unity 自动生成的目录，不放业务文件。各类资源内部的 Resources 文件夹供 Unity 运行时加载，资源键保持不变。

## 验证

构建后在工程目录运行：

```powershell
.\Tools\Tests\run_full_preflight.ps1 -LogPrefix Organization
python .\Tools\Tests\check_visual_logic.py --current
```

完整回归包含两个场景切换、歌曲与计分、音色、七键、恐龙体验、UI、Arduino 模拟与系统键盘输入。实体 Arduino 检查与模拟测试分别记录，不混为一谈。
