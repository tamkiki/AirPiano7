# AirPiano 工作区

**当前唯一开发工程：[AirPianoUnity](AirPianoUnity/README.md)。用 Unity Hub 打开这个文件夹。**

也可以双击工作区根目录的 **Open-AirPiano.cmd**。已有编辑器时会切回窗口，否则按新路径启动 Unity。

| 文件夹 | 用途 |
| --- | --- |
| `AirPianoUnity` | 当前 Unity 工程、Arduino 固件、开发工具和说明 |
| `WebPreview` | 原网页版本，供对照 |
| `Archive` | 本地归档的旧工程和旧素材，不提交到 Git，不用于当前构建 |

主工程原名 `DesertBloomUnity`，已统一为 `AirPianoUnity`。本机旧工程保存在 `Archive/LegacyUnityWorkspace`，移动清单为 `Archive/OrganizationManifest.json`；这些本地归档不随 Git 仓库上传。

两个场景：[花朵](AirPianoUnity/Assets/Scenes/DesertFlower.unity)、[小恐龙](AirPianoUnity/Assets/Scenes/DinoOrchard.unity)。目录说明见[项目结构](AirPianoUnity/Docs/ProjectStructure.md)。

## Arduino IDE 代码

- [打开 AirPiano7Notes.ino 固件](AirPianoUnity/Arduino/AirPiano7Notes/AirPiano7Notes.ino)
- [接线、距离分区与上传说明](AirPianoUnity/Arduino/README-Mega2560.md)

下载仓库后，用 Arduino IDE 打开 `AirPianoUnity/Arduino/AirPiano7Notes/AirPiano7Notes.ino`。选择 **Arduino Mega or Mega 2560 / ATmega2560**，本机端口为 **COM3**，再点击验证和上传。上传前在 Unity 断开 Arduino，并关闭串口监视器；上传后关闭监视器，再回 Unity 连接，波特率为 **9600**。

## 原型截图

<img width="1354" height="1144" alt="image" src="https://github.com/user-attachments/assets/bd1b13e0-0e88-4378-b471-685cbf269e1c" />
