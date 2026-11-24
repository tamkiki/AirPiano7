# Desert Bloom · 五级空气钢琴

Unity 2022.3.39f1；打开 Assets/Scenes/DesertBloom.unity 后 Play。Windows 成品为 Build/Windows/DesertBloom.exe，运行和分发时需保留整个 Windows 文件夹。Unity 菜单 Desert Bloom → Build Windows 可重建。

## 三种真实音色

只提供 Piano、Guitar、Kantele。Sound 中可单独选择原音，或混合三种音色并调整、静音各层。Original / solo 关闭和声与混响。三层混音合计增益归一，录制回放保留每个音的音色、混音比例及效果。真实钢琴、古典尼龙弦吉他、芬兰音乐会 Kantele 的出处与许可见随包 Piano-Licenses.txt 和 Instrument-Licenses.txt；Kantele 原音与重建脚本见 Instrument-Sources。

小提琴录音和已退出曲库的旧谱已移到 Reference/RetiredAssets，运行时 Resources 不再包含它们。Reference 中的资料仅供开发回溯。

## 仅五首等级歌曲

| Level | 歌曲 | 音符 | 音区 | 演奏时间 | 平均输入速度 |
|---|---|---:|---:|---:|---:|
| 1 | Happy Birthday / 生日快乐 | 13 | 3 | 24.7 秒 | 31.6 音/分钟 |
| 2 | Jingle Bells / 铃儿响叮当 | 26 | 4 | 44.2 秒 | 35.3 音/分钟 |
| 3 | Viva la Vida | 29 | 5 | 46.4 秒 | 37.5 音/分钟 |
| 4 | Ukko Nooa / 诺亚爷爷 | 50 | 5 | 70 秒 | 42.9 音/分钟 |
| 5 | Csardas / 查尔达什舞曲 | 72 | 6 | 90 秒 | 48 音/分钟 |

以上为默认 Arduino 设计预算，不含三秒倒计时。速度按音符数/总时长计算，界面标为 notes/min，不等同于原曲 BPM。最高级仍需释放并重新进入以弹重复音，所以速度兼顾手部移动。正确判定容差依次 ±0.65/0.55/0.45/0.38/0.32 秒。

保留高潮或标志性主题，主题练习轮数依次1/2/1/2/4。延长高等级练习的持续性，没有改回整首原曲。保留实际音高，简化极短时值，优化实体音区布局。每个音的间隔不短于稳定识别、移动及释放预算。自定义硬件参数可能改变上表速度与时长；尚未进行真实 Arduino 及玩家难度实测。

曲库只有五个等级入口，移除分类标签与添加其他曲目的入口。Viva 读取本机原有 ImportedSongs 的已导入文件，不将第三方原始 MIDI 嵌入成品。Editor 可读取 Reference/Scores/viva-la-vida-demo.mid；缺少本机文件时保留 Level 3 位置并显示 Load Viva MIDI，加载后替换此位置，不增加第六首。导入的其他歌曲不再进入运行曲库。

新版谱面版本 five-level-v4 单独保存成绩，避免与此前不同布局、时长的成绩混用。

## 操作

- 鼠标点击、数字1–7、字母 A S D F G H J：七个音区。
- Browse songs 选等级；Demo / P 听示范；Start Level / Enter 开始挑战。
- Guide 开启时，黄色提示目标、绿色为正确、红色为错音，错误可重试。自由弹奏关闭 Guide。
- Space / Replay my playing 回听实际输入，包括错音；New take 清空记录，R 停止并复位。
- 七个琴键均能发声，按下触发一次，长按与松开不重复。固定命中区域，内部外观下压回弹。弹窗隔离键盘输入，Esc 关闭弹窗。
- 两种背景为 Desert flowers 和 Dream procession。
- Harmony 是可选稀疏轻钢琴和声；Reverb 控制空间混响。只保留 Instant 与 A4=440Hz。

## Arduino

已有固件 Arduino/AirPiano7Notes/AirPiano7Notes.ino 使用 Trig=4、Echo=3、9600 baud。协议 NOTE,0,25.0 至 NOTE,6,160.0，NOTE,-1,-1 表示释放；每条换行。同区持续只触发一次，释放或换区后可再次触发。关闭串口监视器后在游戏选择 COM 并连接。

默认音区宽21cm、稳定预算0.30秒、释放重入0.65秒；Level1–5移动速度预算40/55/70/85/100cm/s。串口节奏补偿可选0–450ms，仅影响串口判定。实际传感器、接线、电平、距离及延迟需要按硬件校准；目前仅模拟协议测试，没有向硬件上传。

## 验证

当前验证入口 BloomFiveLevelVerify（五曲/三音色/递进/预算/评分/原生鼠标/实际音频）与 BloomClickVerify（七键边缘连击/保持/松开/五曲全部音区/挑战）。带 -bloomVerify 启动不会改写最佳分数。历史23曲/四音色验证不再适用于当前产品配置。详细结果见 VALIDATION.md 与 Logs。
