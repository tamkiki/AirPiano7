# AirPiano 接板准备

当前 Unity 项目：`AirPianoUnity`。实际输入组件是 `Assets/Scripts/Arduino/ArduinoInput.cs`，挂在场景 `Managers/ArduinoManager` 上，由 `BloomApp` 绑定输入回调。两个入口是 `Assets/Scenes/DesertFlower.unity` 和 `Assets/Scenes/DinoOrchard.unity`；切换场景保留同一个串口会话。`BloomSerial` 只保留旧场景兼容，不要另挂归档工程的 `AirPiano7.ArduinoSerialInput`，也不要同时运行两份游戏占用同一串口。

## 固定配置

| 项目 | 设置 |
| --- | --- |
| 主控 / CLI板卡 | Mega 2560 / `arduino:avr:mega:cpu=atmega2560` |
| USB串口 | COM3，可在左侧端口框按实际枚举修改 |
| 运行通信 | 9600 baud、8N1、无流控、DTR开启 |
| 自动连接 | 关闭，上传后再点 Connect Arduino |
| 接线 | HC-SR04 Trig→D4、Echo→D3、VCC→5V、GND→GND |
| Arduino计分补偿 | 初值250ms，接板后实测校准 |

## 接板顺序

1. Mega通过USB数据线接电脑，确认设备管理器显示COM3。
2. 先在Unity点Disconnect（如正在连接），关闭其他串口监视器。
3. 在项目Arduino文件夹运行 `./Mega2560.ps1 -Action Upload`；上传脚本会先重新编译。
4. 可用 `./Mega2560.ps1 -Action Monitor` 查看启动INFO、每秒STATE和手势变化NOTE。完成后Ctrl+C关闭监视器。
5. 回Unity确认COM3，点Connect Arduino。DTR会使Mega重启，约2秒后应收到数据。
6. 先Free Mode关闭Guide，逐区试七键；再开启Guide和Level1。检查移出后重入能重弹、同区保持不连发，然后校准距离和offset。

区间为0–10(A)、10–20(S)、20–30(D)、30–40(F)、40–50(G)、50–60(H)、60–70(J)cm，左闭右开；A实际约2cm起测，边界有0.7cm防抖。70cm及以上或无回波释放。尚需实体传感器校准。高倍率速度是否可达，必须接板后验证。

## 连接状态

- `Connecting`：请求连接；不是已收到传感器数据。
- `Connected ... / Waiting for sensor`：串口已打开，等待固件启动。
- `Key N / xx cm`：有效区域及距离；STATE不会重复触发音符。
- `No sensor data`：带心跳固件超过4秒没有有效数据，已释放旧区域，避免开局误触发。
- `Arduino ... (retrying)`：串口不存在、忙或拔出；每1.5秒重试。Disconnect会取消重试。

默认只接受最近0.5秒内的NOTE。数据拥塞会丢弃积压并释放旧状态，避免恢复画面时一口气弹出许多过期音符。重新进入区域后恢复正常。读取、重试和关闭均在后台完成，重连会等待旧读取线程释放串口。

选曲、Sound弹窗、端口列表和COM文本编辑期间，传感器不会触发音符；关闭配置界面后，移出再进入区域即可恢复弹奏。

## 测试与边界

`Tools/Tests/run_full_preflight.ps1` 复跑游戏/串口模拟回归；`-bloomVerify -bloomArduinoOnly` 单独运行输入测试。串口模拟使用真正的工作线程、解析和主线程回调，覆盖七键、分包、重复、释放、断线、重连、过期数据、洪泛、计分补偿及关闭资源。

模拟通过不代表实体测距和真实延迟均已校准。真实 COM3 修复前后记录见 `Reports/History/Logs/ArduinoPhysicalBefore.log` 和 `ArduinoPhysicalAfter.log`；修复后已收到18次实际按键事件，覆盖0–5六区，尚未在该次测试覆盖第七区。整理后的结果见 `Reports/Logs` 和 `Docs/Validation.md`。普通启动不自动连接；显式硬件探针或连接预览入口会打开COM3。

