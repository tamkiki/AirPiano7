# Desert Bloom · 五级空气钢琴

Unity 2022.3.39f1；打开 Assets/Scenes/DesertBloom.unity 后 Play。Windows 成品为 Build/Windows/DesertBloom.exe，运行和分发时需保留整个 Windows 文件夹。Unity 菜单 Desert Bloom → Build Windows 可重建。

## 三种真实音色

只提供 Piano、Guitar、Kantele。Sound 中可单独选择原音，或混合三种音色并调整、静音各层。Original / solo 关闭和声与混响。三层混音合计增益归一，录制回放保留每个音的音色、混音比例及效果。真实钢琴、古典尼龙弦吉他、芬兰音乐会 Kantele 的出处与许可见随包 Piano-Licenses.txt 和 Instrument-Licenses.txt；Kantele 原音与重建脚本见 Instrument-Sources。

小提琴录音和已退出曲库的旧谱已移到 Reference/RetiredAssets，运行时 Resources 不再包含它们。Reference 中的资料仅供开发回溯。

## 仅五首等级歌曲

| Level | 歌曲 | 音符 | 音区 | 演奏时间 | 平均输入速度 |
|---|---|---:|---:|---:|---:|
| 1 | Happy Birthday / 生日快乐 | 13 | 3 | 24.7 秒 | 31.6 音/分钟 |
| 2 | Ukko Nooa / 诺亚爷爷 | 25 | 4 | 37.5 秒 | 40 音/分钟 |
| 3 | Ode to Joy / 欢乐颂 | 30 | 5 | 42 秒 | 42.9 音/分钟 |
| 4 | Canon in D / 卡农 | 33 | 6 | 42.9 秒 | 46.2 音/分钟 |
| 5 | Fur Elise / 致爱丽丝 | 35 | 7 | 43.75 秒 | 48 音/分钟 |

以上为默认 Arduino 设计预算，不含三秒倒计时。速度按音符数/总时长计算，界面标为 notes/min，不等同于原曲 BPM。最高级仍需释放并重新进入以弹重复音，所以速度兼顾手部移动。正确判定容差依次 ±0.65/0.55/0.45/0.38/0.32 秒。

五首都只播放一遍完整代表乐句，不通过多轮重复延长难度。保留实际旋律音高，适当压缩极短与极长的时值，优化实体音区布局。每个音符间隔不短于稳定识别、移动及释放预算；难度还包括音区范围、交替/跳音、重复触发和判定容差。自定义硬件预算可能改变上表速度与时长，尚未进行真实 Arduino 与玩家难度实测。

五首均内置并可离线演奏，没有额外导入入口，也不会加载旧 ImportedSongs。移除的Viva、铃儿响叮当、查尔达什及其他旧谱保存在Reference供回溯，用户原有本机导入文件不删除。卡农取已有Mutopia MIDI的较活跃变奏（旋律轨1，跳过25音后33音）；致爱丽丝取右手开头35音并在A音收束；欢乐颂为完整30音熟悉主题。卡农数据保留CC BY 3.0出处与署名，致爱丽丝来源元数据标注Public Domain；详见Score-Licenses.txt及Reference/Scores原始资料。

谱面版本 core-themes-v5 单独保存成绩，避免与此前不同曲目、音区布局和时长的成绩混用。默认从干净钢琴原音开始，不再提供Harmony，Reverb仍可选；选择其他原音会关闭混响。

## Game Mode 计分（100分制）

每首满分100，单音等权。Perfect获得单音满分，其他有效正确输入统一记Good并获得单音满分的60%；不存在Early判定或统计。Miss不得分。每次Wrong扣单音满分的20%，不消耗目标，可重试。正确输入累计连击，Wrong/Miss中断，连击没有分数倍率。倒计时及Travel过渡不计分；最晚截止时间和Arduino延迟补偿保持原样。

总分=round((100×Perfect+60×Good−20×Wrong)/总音符数)，限制0–100。所有Perfect为100，所有Good为60；例如5音曲的2Perfect+2Good+1Miss并出现2次Wrong为56分。Wrong不是每次固定扣20个总分点。结果以整数显示。

准确率=命中/(命中+漏音+错音次数)。节奏表现=(Perfect+0.6×Good)/命中×100%，无命中为0。Good也计命中和连击。S/5星需至少95分且准确率98%；A/4星需至少85分且准确率90%；B/3星至少70分；C/2星至少50分；D/1星大于0；0分为0星。提前结束无星级、不更新最高分。

最高分与星级使用DesertBloom.Score100.v1命名空间，不读取或覆盖旧万分制纪录；谱面版本仍为core-themes-v5。结果统计仅Perfect/Good/Miss/Wrong。

## 操作

- 鼠标点击、数字1–7、字母 A S D F G H J：七个音区。
- Browse songs 选等级；Demo / P 听示范；Start Level / Enter 开始挑战。
- Demo点击一次自动播放当前歌曲，再次点击停止并将引导回到歌曲开头。播放期间保留已有录音、不计分、不录制示范；手动弹奏会立即停止示范，按当前引导位置接管并开始记录实际输入。自然结束显示Demo finished，按钮恢复Demo / P。恐龙场景会显示DEMO，区分自动示范和正式挑战。专项回归：-bloomVerify -bloomDemoOnly -bloomBackgroundPointer。
- Guide 开启时，黄色提示目标、绿色为正确、红色为错音，错误可重试。自由弹奏关闭 Guide。
- Space / Replay my playing 回听实际输入，包括错音；New take 清空记录，R 停止并复位。
- 七个琴键均能发声，按下触发一次，长按与松开不重复。固定命中区域，内部外观下压回弹。弹窗隔离键盘输入，Esc 关闭弹窗。
- Background仅保留两项：1 / Desert flower、2 / Dino orchard。
- 顶部面板仅有Sound、Guide、Reset、Demo四个控件。标题、音阶文字、Harmony和Reverb入口不再显示；Harmony固定OFF。只保留Instant与A4=440Hz。

## Arduino

已有固件 Arduino/AirPiano7Notes/AirPiano7Notes.ino 使用 Trig=4、Echo=3、9600 baud。协议 NOTE,0,25.0 至 NOTE,6,160.0，NOTE,-1,-1 表示释放；每条换行。同区持续只触发一次，释放或换区后可再次触发。关闭串口监视器后在游戏选择 COM 并连接。

默认音区宽21cm、稳定预算0.30秒、释放重入0.65秒；Level1–5移动速度预算40/55/70/85/100cm/s。串口节奏补偿可选0–450ms，仅影响串口判定。实际传感器、接线、电平、距离及延迟需要按硬件校准；目前仅模拟协议测试，没有向硬件上传。

## 验证

当前验证入口 BloomFiveLevelVerify（五曲/三音色/递进/预算/评分/原生鼠标/实际音频）与 BloomClickVerify（七键边缘连击/保持/松开/五曲全部音区/挑战）。带 -bloomVerify 启动不会改写最佳分数。历史23曲/四音色验证不再适用于当前产品配置。详细结果见 VALIDATION.md 与 Logs。


COM输入框完成输入时的回车只用于提交文本，不会同时触发Game Mode开始。结束文本编辑的当前帧和下一帧屏蔽游戏快捷键，避免焦点释放与游戏按键轮询在同一帧交叉。

完整控件回归：-bloomVerify -bloomControlsOnly，精简顶部面板后覆盖40个按钮和3个混音滑块；系统实际键盘回归由Tools/verify_keyboard.ps1运行，覆盖14个演奏键、长按、P/Space/R/Enter/Escape及选曲/音色弹窗和COM文本输入隔离。测试清单Logs/all-controls-coverage.txt。


## 第三背景：Dino orchard / 恐龙果园

右上BACKGROUND第二项切换至Dino orchard，第一项为Desert flower。Dream procession已从选择菜单移除。原有五首歌、三种音色、混音、键盘、回放、100分评分和Arduino输入不变。切换背景不停止音乐、不重置挑战，不更改曲谱进度或录音。

新增原生2D矢量场景：渐变天空、云朵、草地砖块、七条对齐琴键的轨道、可爱小恐龙和带实际音名及键位数字的小苹果。挑战读取已有Chart.Onsets/Engine.Origin，示范和回放读取已有排程的只读副本；没有独立游戏计时器或新碰撞判定。

苹果按音乐乐句分组显示，提前下落，到拍点后等待现有有效判定窗口结束。正确音（Perfect或Good）触发恐龙换道、轻跳、苹果末段吸附和吃到后的星屑；错误音只扑空、不会吃掉目标；Miss苹果淡出，保留原有扣分与连击规则。恐龙动画不延迟发声，快速连续输入可平滑改向。自由引导等待当前目标，不增加计时；自由弹奏关闭Guide时，每次有效输入生成并吃到相应苹果。回放用原录制音高及结果呈现。

图形、文字均不参与raycast，不遮挡琴键及控件。角色移动约0.10–0.22秒，连续反向换道从当前插值位置开始，动画结束不触发声音、录制或得分。密集同键回放预告合并显示以避免标签重叠，每个实际音符仍独立产生吃苹果动画。图形和文字池有数量上限，重复选择当前背景不会重置角色或正在进行的动画。

BloomDinoScene订阅NoteSounded与既有Miss事件，StopPlayback通知其清理视觉；BloomVisualSchedule只复制待播放音符。初版背景的六个核心文件和十二个音乐/输入方法快照保存在Logs/dino-logic-before.json。历史背景快照保留；当前Harmony改动用Tools/check_visual_logic.py --current检查三个歌曲/评分/编曲文件及三个其余录制方法保持原样；串口输入已整理为ArduinoInput。专用验证参数-bloomVerify -bloomDinoOnly。

## Game Mode 速度与同步

Game Mode左侧新增Speed按钮，开始前点击轮换0.75×、1×、1.25×、1.5×、2×。速度统一缩放谱面拍点、苹果下落、按键指引和Demo示范；五首歌的时长与每分钟音符数随之更新，音高不变。挑战（含倒计时）、成绩页、示范和录音回放期间锁定速度，关闭成绩或停止后可调整。

苹果和琴键共用同一帧的DSP时刻与当前目标。只显示当前目标苹果，移除重复音的半透明后续预告；正误反馈期间，两处同时隐藏下一目标标记。默认苹果提前量从3.2秒缩短至1.6秒，并除以所选倍率，减少缓慢漂浮感。开始新挑战会清除上一段动画。

100分计分规则和判定窗口不变；不同速度分别保存最佳成绩，1×沿用已有成绩。关闭Guide的自由演奏音长不随速度改变，Replay my playing保留真实录制时序。Arduino仍使用原有协议与补偿，高倍率的实际可达速度需结合硬件操作距离确认。验证入口：-bloomVerify -bloomTempoOnly -bloomBackgroundPointer。

恐龙模式衔接：倒计时提示准备，GO时苹果到达发光落点线；错音角色短暂变色摇头，Miss变色并掉落苹果。停止、重录或换曲会取消旧动画并平滑回到中央，背景切换保留角色位置和进行中的收集动作。自由引导等待吃苹果动作结束后，同时恢复苹果、琴键和文字提示。正常完成最后一个音符后，先呈现约半秒收尾动作再显示成绩，期间评分已确定且输入仍被原有结果状态锁住；其他背景和提前结束的成绩显示时机不变。专项验证：-bloomVerify -bloomDinoUXOnly -bloomBackgroundPointer。

准备阶段按键响应：恐龙背景的倒计时和未扣分的途经音区也会即时发声并移动角色，作为Warmup呈现；不会吃掉目标、记为错误、计分、推进曲谱或写入正式录音。GO后正常演奏保持原有判分。其他背景沿用原有输入行为。准备反馈分支保留；当前Harmony版本的未改逻辑校验入口为Tools/check_visual_logic.py --current。

## Mega 2560 / COM3 配置

固件、接线、编译上传脚本与距离区间见 Arduino/README-Mega2560.md。本机已用 Arduino AVR Boards 1.8.8 编译 Mega 2560 固件；Unity 串口默认 COM3 / 9600，连接仍由 Connect Arduino 按钮触发，便于先上传。当前用户尚未连接硬件，接板后进行上传和真实传感器联调。

## 固定Harmony OFF

Harmony选项已删除，用户不能启用和声。实时弹奏、Demo、旧录音回放均只播放原有旋律声部；即使旧记录标为Harmony ON，进入播放队列时也会去掉该标志，不生成伴奏。Piano/Guitar/Kantele三种原音、混音和Reverb功能保留。

验证入口：-bloomVerify -bloomHarmonyOnly -bloomBackgroundPointer，现在验证永久OFF、原音与混音、旧ON录音回放、五首Demo及评分，不再执行历史ON效果测试。旧ON/OFF试听文件仅为历史开发记录，当前产品不再提供该效果。

音阶选择已取消，键盘基础设置仍为C Major，顶部不再显示音阶文字。歌曲仍使用各自原有音高，Guide及弹奏评分行为不变。


## 连接Arduino前的完整测试

当前串口入口为 Assets/Scripts/ArduinoInput.cs，默认Mega2560 / COM3 / 9600 / 8N1 / DTR，AutoConnect=false，由Connect Arduino触发。BloomSerial只保留兼容外壳。驱动区分Running请求、IsConnected串口已打开、InputReady有效数据；只有InputReady才启用Arduino判定补偿及开局驻留手势。

输入包含分包解析、同区去重、NOTE释放、STATE/INFO诊断、4秒心跳失联释放、0.5秒过期事件过滤、128事件上限和每帧限流。拔插重连先清除旧输入，断开不阻塞UI，新读取线程等旧线程结束后才占用端口。弹窗和端口编辑会屏蔽传感器弹奏。

接板步骤见 Arduino/READY-TO-CONNECT.md。完整软件回归结果见 Logs/PreflightReport.json、Logs/PreflightResults.json 和 VALIDATION.md；Tools/run_full_preflight.ps1可复跑软件及模拟输入测试，固件用Arduino/Mega2560.ps1 -Action Compile编译。实体测试和上传必须在连接USB后另行完成。
