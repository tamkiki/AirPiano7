# AirPiano — Mega 2560 / COM3

已配置主控为 Arduino Mega 2560 / ATmega2560，默认串口 COM3，运行波特率 9600（8N1）。单个 HC-SR04 接线已由用户确认：

| HC-SR04 | Mega 2560 |
| --- | --- |
| VCC | 5V |
| GND | GND |
| TRIG | D4 |
| ECHO | D3 |

固件：[AirPiano7Notes.ino](AirPiano7Notes/AirPiano7Notes.ino)。CLI 板卡标识为 `arduino:avr:mega:cpu=atmega2560`，sketch.yaml 保存默认板卡，Mega2560.ps1 默认上传/监视端口为 COM3。为允许未连接硬件时编译，sketch.yaml 不绑定端口。Arduino IDE 中打开此 INO 时，板卡选择 Arduino Mega or Mega 2560、处理器 ATmega2560、端口 COM3。

在此 Arduino 文件夹打开 PowerShell：

```powershell
.\Mega2560.ps1 -Action Compile
.\Mega2560.ps1 -Action Status
.\Mega2560.ps1 -Action Upload
.\Mega2560.ps1 -Action Monitor
```

Compile 不需要连接硬件。Upload 和 Monitor 会先检查 COM3 是否存在。脚本自动查找已安装 Arduino IDE 的 CLI，也可用 `-ArduinoCli '完整路径'` 指定。构建和 HEX 在 Arduino/Build/Mega2560、Arduino/Output/Mega2560。首次使用需已安装 Arduino AVR Boards；本机版本为 1.8.8。

上传和串口监视时先在 Unity 点击 Disconnect，并关闭其他串口监视器。监视器按 Ctrl+C 退出并关闭后，再回 Unity 点击 Connect Arduino；Unity 端口已默认 COM3。打开串口会通过 DTR 重启板卡，等待约 2 秒启动。Unity 不自动占用端口，便于先上传。

| 距离（传感器正面起算） | Unity 按键 / NOTE 编号 |
| --- | --- |
| 0–10 cm | A / 0 |
| 10–20 cm | S / 1 |
| 20–30 cm | D / 2 |
| 30–40 cm | F / 3 |
| 40–50 cm | G / 4 |
| 50–60 cm | H / 5 |
| 60–70 cm | J / 6 |

每10cm一个按键，区间左闭右开；A区受HC-SR04限制，实际从约2cm开始。70cm及以上或无回波释放按键。边界保留0.7cm滞回，减少手部抖动误切换，实际效果仍需实体校准。固件发送的是按键区域，实际音高由 Unity 当前歌曲/音阶决定。保持同一区域不连发，移出后再进入可重弹。维持中值滤波、2 次稳定确认、0.7cm 滞回及 60ms 采样间隔；Unity Arduino offset 初值 250ms，联调时再根据实际稳定性和时间调整。

串口应看到：

```text
INFO,AIRPIANO_MEGA2560,1
NOTE,-1,-1.0
STATE,-1,-1.0
NOTE,0,25.0
STATE,0,25.0
```

INFO 是启动标识，STATE 每秒报告当前区间和过滤后的距离；只有 NOTE 变化事件触发 Unity，诊断行不会产生音符。持续 STATE 距离 -1 表示无有效回波，应检查接线、供电及手的位置。接上板子后还需实际验证上传、七区识别、移出重入和 Unity 发声。

