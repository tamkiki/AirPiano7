# 验证记录 · 2026-11-20

环境：Windows，Unity 2022.3.39f1，Windows x64 Development Build，1280×720，D3D11。

## 和声与反馈统一修订

最新构建：`Logs/UnifiedFinalBuild.log`，`BLOOM_BUILD_PASS 100819800`。
编辑器专项：`Logs/UnifiedEditor.log`，`BLOOM_UNIFIED_PASS`、`BLOOM_EDITOR_PLAYMODE_PASS`。
Windows 完整回归：`Logs/UnifiedRuntime.log`，包含清晰度、录制回听、和声与反馈、五级挑战检查。

- 加载 9 个真实钢琴采样；每首歌使用自己的乐句和弦，低音伴奏声部音量为 0.085/0.055，主旋律为 0.88。和声不驱动其他花朵或琴键。
- 通过 AudioListener 实际混音录制六段开头片段，并测量 24 个主旋律音高；五首开头不同，Level 1 开关和声后主旋律保持一致。文件位于 `Preview/Audio/`，属于片段演示。
- 循环播放的 Level 1 和 Level 5 均按各自曲谱发声；替换旧固定循环。
- 检查灰色琴键、黄色目标、绿色勾、红色叉、Miss、约 1 秒独立反馈和重复音先绿后黄。错音不会奖励花朵；自由引导只判断音高，不显示虚假的节奏评价。
- 五首曲谱未改动：时长分别为 28.8、41.6、72、64、70.4 秒。`BloomSongs.cs` SHA-256：`EAA3EB1EB50B28DDF5FF3F12FD97B16AB036A800EF63E499F7051DFDC1ACE12F`。
- 实际运行截图：`Preview/Unified-Gray.png`、`Unified-Wrong.png`、`Unified-Correct.png`、`Unified-Miss.png`。

以下保留前期五级挑战验证记录；最新修改以 Unified 日志为准。

五级挑战最终构建 `Logs/GameFinalBuild.log`：退出码 0，`BLOOM_BUILD_PASS 94068867`。
完整回归 `Logs/GameRuntime.log` / `Logs/GameEditor.log`：独立程序与编辑器均通过清晰度、音频、重复音、完整曲目示范、录制回听和实际挑战场景检查。
最终星级界面专项检查 `Logs/GameEditorFinal.log`：退出码 0，`BLOOM_GAME_SCENE_PASS` 和 `BLOOM_EDITOR_PLAYMODE_PASS`，已查看高分辨率结果截图确认五颗星正常显示。
最终 Windows 场景与界面专项检查 `Logs/GameFinalRuntime.log`：退出码 0，`BLOOM_GAME_SCENE_PASS` 和 `BLOOM_RUNTIME_PASS`；实际运行截图中四颗金星、一颗灰星与 A 级、9882 分评价相符。
早期构建和运行日志包含已修复问题，以上述最终日志为准。

通过的检查：

- 五个等级全部可选，共 193 个曲谱音符。每首曲目的每次换音都检查了对应的传感器移动/释放时间预算。
- 使用与实际输入相同的 `BloomProtocol` / `BloomNoteGate` 对五首完整曲目进行虚拟时间模拟：分段消息、释放重入与重复消息去重均通过；完美输入获得 10000 分、S 级、5 星及全连击。
- 覆盖倒计时不计分、错音不消耗目标、正确重试、漏音只处理一次、连击中断、提前结束不奖励星级、过渡音区不惩罚、识别延迟补偿及抢拍无法获得满节奏评价。
- 规则验证确认曲目使用自然 F，避免此前 Lydian 音阶中的 F# 改变熟悉旋律。
- 实际 Unity 场景从 Level 1 选曲开始，使用模拟串口按实际曲速完成 17 个音符，故意加入一个错音；验证红色琴键和期望琴键提示，录制包含 17 个正确音和 1 个错音，并显示 A 级、4 星、94% 准确率、17 连击。
- 结果界面支持重试、演奏回听、下一等级及自由弹奏；自动回听不继续计分，提前结束显示未完成评价。
- 验证模式不改写用户的五级最佳成绩；正常运行的完整挑战使用 PlayerPrefs 保存本机纪录。
- Arduino 校准组件已保存到 `Assets/Scenes/DesertBloom.unity`，参数可在退出 Play 后编辑并保存。
- 已查看 `Preview/Game-Library.png`、`Preview/Game-Wrong.png`、`Preview/Game-Result.png` 以及高分辨率编辑器截图，确认五级选择、红色错音提示、分数统计、星级和结果操作按钮显示完整。图中成绩来自模拟串口演奏，不是用户的真实演奏成绩。

- 同一键以约 0.12 秒间隔连续触发三次，三次独立的发声事件及音频声部均保留。
- 一帧输入 20 个音符时，画面只保留 14 片装饰花瓣，但 20 个待发声音均保留；中途切换花瓣模式后仍全部到达发声时刻。
- 通过界面示范按钮完整演奏 30 个《欢乐颂》音符，逐音检查编号与相邻发声间隔。开启和声时生成 30 个主音及 18 个乐句和声音部。
- 使用三音演奏记录验证：重复音、不同时间间隔、音阶/调律/和声/花瓣模式中途切换均按按键时设置保存；回听主音顺序、音高设置及和声音部数量与原弹奏一致，比较实际调度的发声间隔，容差 40 毫秒。
- 示范和回听不写入手动记录；空记录不会转为播放示范；回听后继续弹奏开始新的一段。
- 停止播放会清除待触发音符并停止已调度声部，等待后没有新的示范发声事件。

- TextMeshPro SDF 字体加载正确，实际材质使用 Distance Field 字体着色器；运行时不再使用 OnGUI 绘制文字。
- 相机画布启用 8x MSAA，花瓣 48 段与叶片 32 段曲线经过截图视觉检查。
- 独立程序在 1280×720、1920×1080、900×900 下相机均为 16:9，画布始终约 1280×720 逻辑单位。
- 900×900 窗口实际内容视口为 900×506.25，上下留边，完整界面与花朵保持比例。
- 七个原生琴键的屏幕位置分别通过 EventSystem 射线检测，再派发 UI 点击事件；触发计数准确增加七次。
- 编辑器低分辨率预览关闭，缩放重置为 1；布局文件记录 `m_LowResolutionForAspectRatios` 全零及 `m_Scale: {x: 1, y: 1}`。实际编辑器渲染尺寸 3072×1560，内容区约 2773.33×1560。
- 固定相机投影比例和 1280×720 舞台。视口与舞台投影尺寸在实际渲染回调中采集，避免编辑器临时 640×480 预览目标干扰验证；比较舞台投影四边与相机视口，误差小于 2 像素。

- 串口分段文本、CRLF、超长行恢复、非法音符和非有限距离拒绝。
- 连续相同音符去重、离开后重复触发、七个有效音符、原版调律数值。
- 七键花瓣到达后生成声音；编辑器和独立程序均通过 AudioListener 非零输出检查。
- 用串口解析器与去重器驱动实际 `TriggerNote`，验证保持与释放。
- 30 步旋律引导走完整段后循环，四种音阶及两套调律生成音频。
- 所选歌曲循环播放，旋律回放与循环播放互斥，重置清除花瓣并停止演奏。
- 持续音启停。
- 查看 `Preview/Clarity-1080p.png`、`Preview/Clarity-Square.png`、`Preview/Clarity-Editor.png`：文字和曲线轮廓清晰，布局未拉伸；没有绘制圆形果实。旧版截图保留为 `Preview/BeforeClarity.png`。
- `Reference/` HTML 与输入版本 SHA-256 一致。

以上是自动运行检查与截图视觉检查。音频输出采样非零不等于主观听音验收；程序注入音符不等于人工物理键盘或鼠标操作验证。
完整实际场景演奏使用软件模拟串口，没有连接真实 Arduino；五首完整判定还经过虚拟时间规则检查。物理音区难度基于现有草图与配置的移动预算，尚未经过真实传感器或玩家手部测试，需要连接后校准。
未连接 Arduino、未上传固件、未测试真实串口设备或传感器标定。枚举串口时未发现 COM 端口。
未验证其他平台及七路独立传感器方案。

复跑：用 Unity 菜单 `Desert Bloom → Build Windows` 构建，启动成品时传入：

```text
-bloomVerify -screen-width 1280 -screen-height 720 -screen-fullscreen 0 -logFile <日志绝对路径>
```

程序会演奏测试音符、记录断言、保存截图，结束后自动退出。
为复跑五级挑战和结果界面专项检查，可在上述参数中再加 `-bloomGameOnly`；仍需保留 `-bloomVerify`，以便禁用用户纪录写入。
音频输出采样接口首次调用可能返回尚未填充的缓冲区，验证会等待多个音频周期再判断。

直接验证编辑器 Play 模式：启动 Unity，指定本目录为 `-projectPath`，传入 `-executeMethod DesertBloom.Editor.BloomEditorVerify.Run -bloomVerify -logFile <日志绝对路径>`。测试会进入 Play 模式，经过域重载保留验证状态，完成后退出编辑器并返回结果码。
要打开项目并留在可交互状态，使用 `-executeMethod DesertBloom.Editor.BloomEditorVerify.OpenForReview`，不传 `-bloomVerify`。


## 双背景与长腿动物 · 本次验证

最终构建 `Logs/DreamFinalBuild.log`：退出码 0，`BLOOM_BUILD_PASS 109353492`。
Windows 成品专项 `Logs/DreamFinalRuntime.log`：退出码 0，`BLOOM_DREAM_PASS` 与 `BLOOM_RUNTIME_PASS`。
实际 1600×900 截图已检查：四个角色完整、透明边缘正常、脚落在琴键上缘、原场景可恢复。
验证覆盖原花卉默认背景、第二背景切换、七键驱动角色到目标、等待后角色抵达、原背景不驱动隐藏角色、录音继续记录、示范驱动角色、挑战绿色正确提示。
角色使用最近目标规则以避免反复弹同一键时所有动物堆叠；R 重置初始站位。动画为连续 2D 网格变形，未创建 3D 模型。
素材使用内置 image_gen 根据附件提取并补绘，路径和提示词见 `Assets/Resources/Dream/ASSET-NOTES.txt`。
曲谱 SHA-256 与本次修改前一致。此专项没有重新执行完整五级挑战，也没有连接实体 Arduino。

## 编辑器第二背景不可见修复

复现：Unity Game 视图能显示第二背景的天空沙地，但四个角色没有绘出；此前 Windows 成品专项没有覆盖编辑器直接进入第二背景。
修订：角色对象显式创建 CanvasRenderer，组件声明必需渲染器；切换背景时清除旧裁剪状态并刷新网格和材质。
编辑器直接启动第二背景专项：`Logs/DreamVisibilityEditorFinal.log`，退出码 0，`BLOOM_EDITOR_PLAYMODE_PASS`。实际网格 1924 顶点、cull=False、alpha=1；两次显示/隐藏角色对照均检测到 55417 个抽样像素明显不同（画面 4792320 像素）。
验证同时调用两个原生背景按钮，确认切换后角色仍真实绘出；七键走动、录音、示范、挑战反馈通过。实际编辑器截图：`Preview/Dream-Visibility-Editor.png`。
Windows 修复构建：`Logs/DreamVisibilityBuild.log`，退出码 0，`BLOOM_BUILD_PASS 109357484`。
Windows 默认启动再切换第二背景：`Logs/DreamVisibilityRuntime.log`，退出码 0，`BLOOM_DREAM_PASS`、`BLOOM_RUNTIME_PASS`。两次角色可见性对照均有 18410 个抽样像素显著变化（1600×900）。
普通 Unity 试玩（不传 -bloomVerify）：`Logs/DreamVisibilityReview.log`，实际窗口已查看，确认白马、三象和琴键同时可见，仍留在第二背景供用户试玩。

## 琴键反馈分时显示

取消键盘上方大号正误横幅，以及挑战区重复的 Perfect/Wrong/Miss 文字。保留倒计时、进度和分数；取消多音预告，目标文字与琴键高亮同步暂停。
只显示最近一次判定约 0.35 秒，结束后才恢复单个黄色目标；快速重试立即替换旧判定，不改变输入接受、声音调度、曲速与判分。
构建 `Logs/FeedbackBuild.log`：退出码 0，`BLOOM_BUILD_PASS 109356707`。
Windows `Logs/FeedbackRuntime.log`、编辑器 `Logs/FeedbackEditor.log`：退出码 0，`BLOOM_FEEDBACK_PASS`，编辑器 `BLOOM_EDITOR_PLAYMODE_PASS`。
完整实际挑战回归 `Logs/FeedbackGameRuntime.log`：退出码 0，`BLOOM_GAME_SCENE_PASS`、`BLOOM_RUNTIME_PASS`。
已查看 `Preview/Feedback-Correct.png` 与 `Preview/Feedback-Next.png`，确认当前反馈与下一目标没有同时显示。

## Harmony 开关差异修复

原因：旧版低音声部音量仅 0.085/0.055、时长 0.85/0.75 秒且衰减较快；乐句触发限制也用于自由弹奏；示范整首队列保存了旧开关，中途切换不改变未来伴奏。
调整：低音增至 0.22/0.15（主音 0.88），时长 1.2–3.8 秒并减缓衰减；自由弹奏按每个音配置和弦，引导与曲目维持乐句和弦；中途开关更新未来示范/循环音符，关闭停止已有伴奏，开启在后续音符进入。录制中的开关入口随音符保存；回听保留录制设置，按钮显示 Harmony / recorded。
最终构建 `Logs/HarmonyFinalBuild.log`：退出码 0，`BLOOM_BUILD_PASS 109363668`。
Windows `Logs/HarmonyFinalRuntime.log`：`BLOOM_HARMONY_PASS`，验证开关自由弹奏声部数、实际低音差异、示范中途开关、立即停止和录制回放。实际同一组音的输出片段位于 `Preview/Audio/Harmony-Off.wav` 和 `Harmony-On.wav`。
主旋律回归 `Logs/HarmonyMelodyRuntime.log`：退出码 0，`BLOOM_UNIFIED_PASS`；六组开头片段（五首开和声、Level 1 关和声）共 24 个实际输出音高匹配，五首开头序列不同。曲谱哈希未变。
Unity 编辑器最终专项 `Logs/HarmonyFinalEditor.log`：退出码 0，`BLOOM_HARMONY_PASS`、`BLOOM_EDITOR_PLAYMODE_PASS`。

## 统一标准钢琴音高

移除 432/528 两个按钮，仅保留 A4=440 Hz 的十二平均律（C4 约 261.63 Hz）。旋律、和声、持续低音和录制回听共用唯一频率函数；旧布尔调律参数仅为内部调用兼容而保留，不能改变音高，音频缓存也不再按它生成重复音色。
构建 `Logs/StandardPianoBuild.log`：退出码 0，`BLOOM_BUILD_PASS 109363820`。
编辑器 `Logs/StandardPianoEditor.log`：退出码 0，`BLOOM_HARMONY_PASS`、`BLOOM_EDITOR_PLAYMODE_PASS`；和声输出、中途开关、录制回放通过。
已查看 `Preview/Standard-Piano.png`，确认两处音高选择移除，音阶按钮扩展填补原位置。曲谱内容与时长未变。
Windows `Logs/StandardPianoRuntime.log`：退出码 0，`BLOOM_UNIFIED_PASS`、`BLOOM_RUNTIME_PASS`；唯一音高基准断言、旧选择器移除、五首歌 24 个实际输出音高、和声主旋律一致及曲谱时长检查通过。

## 只保留 Instant 模式

移除模式按钮、Shed 配置及录制中的花瓣模式，统一演奏、示范、循环和回听为即时调度；不再生成等待落地后发声的花瓣。花朵仍绽放，角色仍随主音走动。
手动输入在调用帧直接安排音频；固定调度余量由 60 毫秒改为 15 毫秒，不再叠加 850 毫秒花瓣等待。首次采样生成及实际设备仍会带来额外时间。
构建 `Logs/InstantBuild.log`：退出码 0，`BLOOM_BUILD_PASS 109365616`。
编辑器 `Logs/InstantEditor.log`：退出码 0，`BLOOM_INSTANT_PASS`、`BLOOM_DREAM_PASS`、`BLOOM_EDITOR_PLAYMODE_PASS`。本次实际软件调度差约 26.3 毫秒；这不是声卡输出或 Arduino 传感器端到端延迟测量。
已查看 `Preview/Instant-Editor.png`，确认模式切换移除，花朵/动物背景和琴键均正常。曲谱内容及各首时长未改动。
Windows 完整回归 `Logs/InstantRuntime.log`：退出码 0，`BLOOM_INSTANT_PASS`、`BLOOM_REPLAY_PASS`、`BLOOM_UNIFIED_PASS`、`BLOOM_GAME_SCENE_PASS`、`BLOOM_RUNTIME_PASS`。覆盖重复音、20 音连续输入、30 音完整示范、录制回听、五首音高检查及实际挑战。

## 删除 Loop 与 Drone

删除两个控制按钮并重排 Guide、混响、Reset、Demo。删除循环播放状态、自动重排队逻辑及入口，删除 Drone 声部、合成持续音及录制中的 Drone 设置。保留 Instant、Harmony、单次示范、手动录制回听与五级挑战。
构建 `Logs/CleanControlsBuild.log`：退出码 0，`BLOOM_BUILD_PASS 109362144`。
Windows `Logs/CleanControlsRuntime.log`：退出码 0，`BLOOM_INSTANT_PASS`、`BLOOM_GAME_SCENE_PASS`、`BLOOM_RUNTIME_PASS`。检查已移除的按钮不存在、所有 AudioSource 均非循环、即时输入和完整模拟串口挑战通过。
编辑器 `Logs/CleanControlsEditor.log`：退出码 0，`BLOOM_HARMONY_PASS`、`BLOOM_EDITOR_PLAYMODE_PASS`。单次示范中途和声开关和录制回听正常。
实际截图已查看并保存为 `Preview/Clean-Controls.png`。曲谱文件哈希未变。

## Level 1 换曲：Mary Had a Little Lamb

按用户确认，将 Level 1 从 Hot Cross Buns 替换为《玛丽有只小羊羔》三音区简化编配；只使用 C、D、E，26 音、30 拍，每拍 1.8 秒，总时长 54 秒。保留 Level 1 原判定容差和 3 音区/42 cm 范围；最大换区距离为 21 cm，释放与移动预算检查通过。
Level 1 乐句和弦随新曲更新；Level 2–5 曲谱、速度和时长未变。新曲使用独立的本机成绩键，避免旧曲最佳成绩混入；旧成绩不删除。
构建 `Logs/MaryBuild.log`：退出码 0，`BLOOM_BUILD_PASS 109362656`，五级完整模拟串口规则和运动预算通过。
已查看 `Preview/Mary-Level1.png`，曲名完整显示，目标 E 和 1/26 进度正确，Instant、双背景、精简控制栏保持正常。
编辑器 `Logs/MaryEditor.log`：退出码 0，`BLOOM_UNIFIED_PASS`、`BLOOM_EDITOR_PLAYMODE_PASS`；新曲开关和声前后的 E-D-C-D 开头及其他四首合计 24 个实际输出音高均匹配，五首开头序列不同。
Windows 首次并行实时测试 `Logs/MaryRuntime.log` 在第 22 音进度断言失败；未修改曲谱或判定逻辑，关闭编辑器后独立重跑 `Logs/MarySoloRuntime.log`，退出码 0，`BLOOM_GAME_SCENE_PASS`、`BLOOM_RUNTIME_PASS`。新曲 26 个音全部逐一通过，故意加入 1 个错音，正确显示 A 级、4 星，记录包含 27 次有效输入。首次失败原因未仅凭重跑通过而确定。
新曲前四音的真实混音片段保存在 `Preview/Audio/Mary-Level1-Intro.wav`；完整示范使用界面 Demo / P。

## 竖琴、吉他、音乐盒音色

加入 BloomInstrument 选择和按音符保存的 Instrument 设置；钢琴为原录音采样，其余为各自衰减泛音/簧片模式的合成建模，缓存按乐器、音高、主音/和声角色及长度区分。
界面顶部四项乐器菜单，默认 Piano；可在示范期间改音色，未来未调度的音符随选择更新。录制回听还原每个音的乐器，挑战和回听期间锁定菜单。
最终构建 `Logs/InstrumentsFinalBuild.log`：退出码 0，`BLOOM_BUILD_PASS 109377668`。
Windows `Logs/InstrumentsFinalRuntime.log`：退出码 0，`BLOOM_INSTRUMENT_PASS`、`BLOOM_RUNTIME_PASS`。
验证四选项、首次按键低于 80ms 的调度、真实输出 C4 音高与非零且未削波输出、主音与两路和声采用所选乐器、示范中途切换、混合音色录制/回听逐音恢复，以及竖琴挑战正确计分。
四个音色的实际输出泛音特征两两不同，差异指标 0.472–2.111（测试阈值 0.035）。这验证信号不同，不代替主观听音评价。
实际 C-E-G-C 对比音频位于 `Preview/Audio/Instruments/`。已查看 `Preview/Instruments-Menu.png`：菜单遮挡正常，四项清晰；`Instruments-Harp.png` 为竖琴挑战截图。曲谱本次未改动。
早期 `Logs/InstrumentsRuntime.log` 在首次 GetOutputData 缓冲区未填充时失败；专项现已提前初始化取样，以上最终日志为准。
Unity 编辑器 `Logs/InstrumentsEditor.log`：退出码 0，`BLOOM_INSTRUMENT_PASS`、`BLOOM_EDITOR_PLAYMODE_PASS`；同一专项在编辑器中通过。

## 2026-11-21：分类曲库与 MIDI 导入

内置曲库由 5 首扩为 14 首；原 5 首音符和时长保留。新增钢琴：Fur Elise（24 音/约45秒）、Prelude in C BWV846（32音/约58秒）、Sonata K545（32音/约54秒）、Turkish March（32音/约49秒）；小提琴作品主题：Canon in D（16音/32秒）、Spring（32音/约51秒）、Gavotte en Rondeau（32音/约44秒）；传统旋律：Happy Birthday（25音/约55秒）、Frere Jacques（32音/约66秒）。以上为当前默认 Arduino 动作预算下的主题节选，不是原作全曲。

Browse songs 分类、滚动条、实际点击选中/关闭通过。Level 1–5 改为每曲难度；旧五首本机成绩沿用，新曲和导入曲按 ID 独立记录，避免同等级多首歌共用分数。
经典 MIDI 与源许可来自 Mutopia；源 MIDI/元数据在 Reference/Scores，构建资源及出处在 Assets/Resources/Scores，Windows 附 Score-Licenses.txt。保留真实升降音与八度；在保留音高的前提下选用较少减速的七区映射。和声为简化练习伴奏。

用户确认流行歌曲先做 MIDI 导入入口。Pop 的 Viva la Vida / Coldplay 未预置受保护的曲谱，点击后使用本机 MIDI 导入；成功导入后成为可选歌曲。默认最多64个旋律音，支持格式0/1、变速、运行状态、多轨旋律选择、排除鼓轨、文件去重和本机存储恢复。多音同拍取旋律候选的最高音，建议使用单旋律 MIDI。

最终构建 Logs/CatalogCompletionBuild.log：退出码0，BLOOM_BUILD_PASS 109502028。所有14首曲目均经过完整虚拟时间的模拟串口判定、释放重入和传感器动作预算校验。
Windows 曲库专项 Logs/CatalogReleaseRuntime.log：退出码0，BLOOM_CATALOG_PASS、BLOOM_RUNTIME_PASS；包含实际行按钮射线点击、分类、真实音频原音高检查、MIDI导入/去重、挑战及回听。
Windows 系统文件对话框 Logs/MidiPickerRuntime.log：退出码0，BLOOM_RUNTIME_PASS native Windows MIDI picker and import；通过真实文件选择窗口选择项目原创测试MIDI并成功导入。验证模式没有持久化这些测试歌曲，也没有使用商业流行歌曲文件。
最终编辑器 Logs/CatalogFinalEditor.log：退出码0，BLOOM_CATALOG_PASS、BLOOM_EDITOR_PLAYMODE_PASS；导入挑战按DSP时钟对齐、跨八度重复同区的旧音反馈先显示、下一音名在反馈结束后才出现，均通过。
最终 Windows 原五首回归 Logs/CatalogFinalRegression.log：退出码0，BLOOM_UNIFIED_PASS、BLOOM_RUNTIME_PASS；24个实际输出音高、和声主旋律一致、分时琴键反馈均通过。
首轮编辑器专项 Logs/CatalogEditor.log 的固定等待后挑战断言失败；专项改为等待判定使用的DSP起点，最终日志通过。早期 CatalogReleaseBuild.log 的验证局部变量冲突已修正，以上述最终构建和日志为准。

截图已查看：Preview/Catalog-All.png、Catalog-Piano.png、Catalog-Violin.png、Catalog-Pop.png、Catalog-Editor.png；真实音频片段为 Preview/Audio/catalog-fur-elise.wav 和 catalog-spring.wav。没有重新连接或标定实体Arduino。

## 2026-11-21：五首主线

Main 5：生日快乐 Level 1、铃儿响叮当 Level 2、Viva la Vida Level 3（用户 MIDI 导入）、萨基雅尔维波尔卡 Level 4、蒙蒂查尔达什 Level 5。旧曲目继续留在分类曲库，内置可玩数量17。没有嵌入 Viva 的曲谱或音频。导入槽替换测试使用项目原创的 C4/D4/D#4 测试 MIDI，不代表已经提供 Viva 旋律。

新增曲目为项目原创 MIDI 编码的公版主题：铃儿响叮当副歌前半25音、芬兰传统 A 段32音、查尔达什 Allegro vivace 八小节29音，省略装饰音。原旋律半音与八度保留，练习节奏遵守统一手势预算。默认练习时长分别42.27、47.65、44.64秒；生日快乐 Level 1 现为73.13秒。资料与生成脚本见 Reference/Scores、Tools/make_featured_scores.py 和资源许可文件。

最终构建 Logs/FeaturedFiveReleaseBuild.log：退出码0，BLOOM_BUILD_PASS 109512228。全部17首完成规则、Arduino 分包模拟、释放重入、全对评分及手部动作预算检查。
编辑器 Play 模式 Logs/FeaturedFiveEditor.log：退出码0，BLOOM_CATALOG_PASS、BLOOM_EDITOR_PLAYMODE_PASS。
最终 Windows 成品 Logs/FeaturedFiveWindowsFinal.log：退出码0，BLOOM_CATALOG_PASS、BLOOM_RUNTIME_PASS。
专项包括 Main 5 四首可玩+一个待导入位置的数量/顺序、按钮选择、默认生日快乐、主线 Next song、导入后替换第三个位置、已有分类、实际 AudioListener 原音高与八度检查（新增三曲+致爱丽丝+春）、演示前三音、导入去重、导入挑战、原音高回放、同区跨八度反馈。

已查看 Preview/Main-Five.png，主线五行均完整显示且无遮挡；试听片段 Preview/Audio/catalog-jingle-bells.wav、catalog-sakkijarven-polkka.wav、catalog-czardas.wav。Windows 的隐藏窗口首次未渲染导致 PixelBounds=0，日志 FeaturedFiveWindows.log；使用实际可见游戏窗口复查通过，以上述 Final 日志为准。最初构建被已有 Unity 预览占用，已通过 ClarityExit.request 安全关闭后重建，以上述 ReleaseBuild 为最终结果。

没有连接实体 Arduino，传感器时延和实际用户难度仍未做硬件实测。测试模式不写入用户导入库或成绩。

## 2026-11-21：芬兰童谣与直接导入 Viva

芬兰主线改为 Ukko Nooa（诺亚爷爷），C大调 C/D/E/F/G 五音、38音符、12小节，按现有Level4游戏窗口和手势预算约38.12秒。源旋律核对芬兰教学资料 https://piano.markussilvo.fi/en/pieces/ukko-nooa/ 与芬兰学校教师手册的音级谱。原芬兰波尔卡保留在普通分类，内置曲目18首。

用户要求直接导入 Viva。下载 MIDIdb/Hit Trax 试听 MIDI：https://www.mididb.com/coldplay/viva-la-vida-midi/ ，提供方声明版权方允许下载试听文件。保留原文件 Reference/Scores/viva-la-vida-demo.mid（9103字节），选择第5轨 Vocal Guide，前38个主旋律音符（八小节），原始升降音和八度不变，按隔空弹奏预算约55.74秒。本机已持久保存至 C:/Users/7/AppData/LocalLow/Air Piano/Desert Bloom/ImportedSongs；元数据 track=5、limit=38、Source URL，曲目内容ID midi-d056bd2a795f29bedaf2。源MIDI不嵌入Windows包，当前用户在本机可直接弹奏，不需要再次选择文件。

Logs/NurseryVivaBuild.log：退出0，BLOOM_VIVA_LOCAL_IMPORT_PASS；首次完成直接导入。
Logs/NurseryVivaFinalBuild.log：退出0，BLOOM_BUILD_PASS 109523692。新Unity进程不重新导入文件即恢复本机Viva，并检查38音长度与主旋律原音高，日志 saved Viva import restores the Vocal Guide track and 38-note excerpt after restart。18内置+1本机导入全部通过动作预算和虚拟时间完整评分检查。
Logs/NurseryCatalogEditor.log：退出0，BLOOM_CATALOG_PASS、BLOOM_EDITOR_PLAYMODE_PASS；芬兰童谣、主线排序、原分类、导入、演示实际音高、判定与回放通过。
Logs/VivaRealWindowsFinal.log：退出0，BLOOM_VIVA_PASS、BLOOM_RUNTIME_PASS；实际导入真实试听文件、主线五行可玩且导入占位消失、Viva行射线点击、全部音符S评分、实际F4输出、前9个音的引导与回放一致、实际挑战首个手势判定通过。
首次 VivaRealWindows.log / Retry.log 的首个 AudioListener.GetOutputData 调用返回未初始化的分析缓冲区，音高检测失败；专项与既有Catalog测试一样先预热该缓冲区后复测。实际音频代码未改变。最终F4能量0.03164、相邻E4能量0.000744、F#4能量0.000125。

已查看并更新 Preview/Main-Five.png；新增试听采样 Preview/Audio/catalog-ukko-nooa.wav、Preview/Audio/viva-real-demo.wav，来自实际AudioListener，不含原唱或第三方录音。没有实体Arduino实测；所有硬件相关结论仍为模拟协议及手势预算验证。

## 2026-11-21：选择器修复与四种真实音色/混音

实际复现 Logs/ControlsRepro.log：退出0，BLOOM_CONTROL_REPRO_PASS。使用 BaseInput 驱动 StandaloneInputModule 的鼠标移动/按下/松开事件；空闲曲目与乐器均能点击，进入挑战后两项 interactable=false，结果遮罩又挡住上层配置。并非只从代码调用按钮回调。

修复：曲目与声音选择在挑战/回放时可打开，切换前停止当前挑战或播放；结果页增加 Close 与 Choose song。音色改为完整 Sound 面板，Done 退出。弹窗、COM输入期间拦截演奏快捷键，Escape 可退出；修复整条混响滑轨的点击区域。自由音阶进入自由演奏，选择新曲目恢复Guide，避免按钮改了音阶而源MIDI仍固定音高造成错觉。背景、和声、混响、试听、连接错误及断开、Demo与回放均纳入鼠标测试。

只保留 Piano / Violin / Guitar / Kantele。真实分音采样42个：Salamander钢琴9，VSCO2CE小提琴ArcoVib9，FreePats古典吉他12，Ajatar专业音乐会Kantele近距采样12。小提琴保留自然弓弦起音/揉弦/长音；吉他保留尼龙弦拨奏和木质琴体；Kantele保留金属弦拨奏、拍频与长共鸣。没有以振荡器模型代替任何一项。原始数据和转换脚本位于 Reference/Instruments 与 Tools/prepare_instrument_samples.py。采样许可/署名见 Assets/Resources/Instruments/ATTRIBUTION.txt；发布包包含 Instrument-Licenses.txt 和 Instrument-Sources，Kantele的GPL3原始采样、完整许可、作者说明、转换脚本与映射随包提供。已执行发布包转换脚本，12个重建Kantele WAV与资源文件SHA256逐一一致。

Original / solo关闭混音、和声和混响，默认原音钢琴。四路混音可单独加入/静音/调节，按总权重归一化。原音发声为每音1个乐器，混音为同旋律多种音色；记录逐音保存模式和四路音量，回放恢复当时设置。Preview sound播放C-E-G-C，不改变录音数量/目标进度。四路混音和三音和声仍只计算一次物理输入成绩。

Logs/ControlsFixedEditor.log：退出0，BLOOM_CONTROL_PASS、BLOOM_EDITOR_PLAYMODE_PASS。
Logs/ControlsFinalWindows.log：退出0，BLOOM_CONTROL_PASS、BLOOM_RUNTIME_PASS；覆盖真实Viva与其他四首主线的鼠标选择、挑战中换曲/换音色、四个原音按钮、推子拖动、静音/恢复、试听不改变录音、结果页换曲与关闭、和声开关、混响拖动、音阶实际输出、Guide恢复、双背景、端口列表、COM文本输入、无效COM错误反馈/停止重试、演示和录音回放。
Logs/FourRecordedFinalWindows.log：退出0，BLOOM_INSTRUMENT_PASS、BLOOM_RUNTIME_PASS；每种原音实际AudioListener输出C4、无削波、不同频谱，小提琴长音、Kantele共鸣；四路同音混合、归一化总增益、同时起音、真实静音、回放模式及推子恢复、Demo后续设置、挑战单次计分均通过。
最终构建 Logs/FourRecordedReleaseBuild.log：退出0，BLOOM_BUILD_PASS 119236875。未出现编译错误。此前初次新文件导入时的临时找不到BloomSampleBank诊断，最终编译已通过。
Logs/FourRecordedFullRegressionFinal.log：退出0，BLOOM_INSTANT_PASS、BLOOM_CLARITY_PASS、BLOOM_REPLAY_PASS、BLOOM_UNIFIED_PASS、BLOOM_GAME_SCENE_PASS、BLOOM_RUNTIME_PASS。完整曲目26次串口模拟输入全部命中，注入1次错误后获得A/4星，计分、录音与成绩不落入用户验证模式数据。
首次 FourRecordedFullRegression.log 在首音的计时验证路径中进行截图与等待而失败。将截图留给独立反馈专项，无传感器的本地注入测试采用零输入延迟，硬件延迟补偿仍由独立规则测试验证，最终完整回归通过。

已查看 Preview/Sound-Mixer.png。试听目录 Preview/Audio/Recorded/，合并试听 four-instruments-comparison.mp3 顺序钢琴/小提琴/吉他/Kantele/混音，来自真实AudioListener录音；原音比较音型为C-E-G-B，面板内Preview为C-E-G-C。完整采样录音峰值分别0.4021、0.4329、0.4375、0.4028、0.2089，接近削波的采样点数均为0。单次软件调度小于100ms、混音各路起音差小于30ms的检查通过；这些不是声卡或传感器端到端延迟测量。

没有连接真实Arduino；串口连接检查为端口枚举、无效COM反馈/断开与协议模拟，物理传感器仍需实机验证。验证模式没有覆盖本机已有曲库或用户成绩。


## 2026-11-21 音准、点击与五首高潮节选

- 发布构建：Logs/HighlightsReleaseBuild.log，BLOOM_BUILD_PASS，Unity batchmode 返回 0。
- 校音：Tools/calibrate_pitch.py 测量42个录音根频率，Assets/Resources/Instruments/tuning.json 供运行时重采样使用；原录音揉弦与拍频保留。Logs/TunedPitchWindows.log 实际 AudioListener 捕获四种乐器共28个测试音；Logs/Pitch/actual-output.csv 最大音高中心偏差3.85音分。覆盖测试音，非任意音高的保证。
- 点击：Logs/HighlightsClickWindows.log 的 BLOOM_CLICK_PASS。通过 StandaloneInputModule 的真实鼠标输入路径验证按下即发声、长按不重复、抬起不重复、8次快速点击恰好8音、下压回弹与弹窗隔离。截图 Logs/click-held.png。
- 高潮编曲：Logs/HighlightsFullEditor.log 的 BLOOM_HIGHLIGHT_PASS / BLOOM_EDITOR_PLAYMODE_PASS。五曲完整示范音符数13/13/29/25/18，伴奏声部数8/6/16/10/8；默认传感器预算下分别17.55/24.57/27.22/25.41/23.46秒。实际输出 WAV 位于 Logs/Audio/Highlights，MP3 位于 Preview/Audio/Highlights。峰值0.342–0.360，无满幅削波。
- Viva 使用 Vocal Guide 第39–67个音符（startNote=38，29音）。原始 MIDI 弦乐低音轨独立核对根音，Db–Eb–Ab–F 两轮与生产伴奏一致。仅使用已有本机导入文件，未将第三方原始 MIDI 嵌入发行包。
- 最终二进制原生回归均 PASS：HighlightsVivaFinal.log、HighlightsControlsFinal.log、HighlightsInstrumentsFinal.log、HighlightsHarmonyFinal.log、HighlightsFullRegression.log。覆盖歌曲选择、四种真实音色/混音、原音设置、Harmony实际可闻区别、录制音高/时序/设置回放、背景/分辨率、挑战评分与模拟串口。
- 发行包源码重建：运行 Instrument-Sources/prepare_instrument_samples.py 后运行 calibrate_pitch.py，12个Kantele WAV与项目版本逐个SHA-256相同，12个校音根频率逐个完全相同。依赖 numpy、scipy 和 ffmpeg。
- 初次构建中局部变量重名错误已修正；上述最终发布构建为验证对象。最后仅更新说明与试听文件。
- 未连接真实 Arduino，串口验证为协议与输入路径模拟，不代表传感器实测延迟或人体操作难度已验证。


## 2026-11-21 七键点击失效修复

复现：KeyHitRepro.log 在未修复版本通过 StandaloneInputModule 注入实际鼠标按下/松开，固定原始右下边缘位置连点3次，key 1未全部记录，BLOOM_CLICK_FAIL / Editor退出2。根因是下压动画直接缩放并移动按钮RectTransform，导致命中矩形随动画变化。

修复：按钮根节点保留固定102×89、透明但可命中的Image；所有可见图形放入非射线目标Key face子节点，下压回弹仅作用于子节点。未参与当前曲谱的琴键保留普通灰色与可播放音名，不再显示--或禁用样式。正误颜色、目标提示、评分规则和弹窗隔离保留。

验证：KeyHitFixedEditor.log 退出0；KeyHitBuild.log BLOOM_BUILD_PASS 119271976 / 退出0。最终Windows程序的KeyHitNative720.log（1280×720）、KeyHitNativeSquare.log（900×900）均BLOOM_CLICK_PASS / BLOOM_RUNTIME_PASS / 退出0。覆盖七键原始边缘各连点3次、按下即发声、长按不重复、松开不重复、稳定命中矩形与外观回弹、8次快速点击、弹窗防穿透；五首主线（包括导入的Viva）每首逐一点击七键，逐次确认恰好一个录制音及主旋律声部，包含谱面外音区；挑战中分别重开并点击七个位置确认每个位置可产生演奏音。KeyHitControls.log检查选曲、四种音色、混音、预览、挑战及结果、背景、配置控件、串口状态、示范和回放，PASS / 退出0。


## 2026-11-22 三音色与五级固定曲库

最终构建 FiveLevelsReleaseBuild.log：BLOOM_BUILD_PASS 115711308，退出0。FiveLevelsFinalNative.log、FiveLevelsFinalClicks.log、FiveLevelsFinalSquare.log 均 BLOOM_RUNTIME_PASS，退出0；分别为五曲三音色全流程、1280×720七键、900×900七键。

运行配置：Piano/Guitar/Kantele 恰好3个枚举、3个可选原音、3个混音推子。Resources包含钢琴9音、吉他12音、Kantele12音，移走小提琴录音。总增益0.88，实际音频峰值钢琴约0.306、吉他0.340、Kantele0.334，均可闻且未削波。测试真实鼠标选音色、混音推子、实际静音声部、录制回放恢复原混音参数。

曲库数组恰好5项且Level1–5各一首，去掉历史曲目和其他导入曲。缺失本机Viva时保留不可开始的第3级导入位置；当前本机五曲均存在且可演奏。主线原始旋律、源文件仍保留，额外谱及小提琴资源移到Reference/RetiredAssets供回溯。

默认参数的实际谱面：L1生日快乐13音/3音区/24.70秒/31.58音每分钟；L2铃儿响叮当26音/4音区/44.20秒/35.29；L3Viva29音/5音区/46.40秒/37.50；L4Ukko Nooa50音/5音区/70.00秒/42.86；L5查尔达什72音/6音区/90.00秒/48.00。主题轮数1/2/1/2/4。逐音核对换区/释放预算，逐级核对时长增长、平均输入间隔缩短与节奏容差收紧。每首通过完整规则模拟完成满分；实际演示逐曲播放前三音并核对音高，不声称本次完整录制五首新时长演示。旧版完整录音的时长不适用于新版。

七键验证包括边缘各3次快速点击、长按、抬起去重、固定命中区域、回弹、五首所有音区各一次发声、挑战各位置输入和弹窗防穿透。首次回弹复合断言失败，同一二进制重跑通过；测试现拆分“抬起事件已处理”和“回弹完成”，在处理事件后计时，并增加窗口失焦释放状态处理。最终两种窗口均通过。首次Editor测试接口引用错误已修正；Editor单一时刻音频断言曾失败，现采样多个后续缓冲区，最终Windows实测可闻通过。

谱面与成绩版本five-level-v4。旧23曲/四音色验证已由BloomFiveLevelVerify替代；历史验证日志仅代表当时版本。当前无真实Arduino接入，物理预算为设计值，串口仍需硬件实测。


## 2026-11-22 五首常见主题更新（core-themes-v5）

固定顺序：生日快乐、Ukko Nooa、欢乐颂、卡农、致爱丽丝。均内置可离线运行，不再读取ImportedSongs或提供额外导入入口，原有用户文件保留。钢琴、吉他、Kantele三音色及混音保留，启动默认干净钢琴原音。

最终构建：CoreFiveReleaseBuild.log，BLOOM_BUILD_PASS 115722320，退出0。CoreFiveNative.log、CoreFiveFullAudio.log、CoreFiveClicks.log、CoreFiveSquare.log均BLOOM_RUNTIME_PASS，退出0。覆盖选曲、三种实际音色、混音/静音/回放、五首示范、评分、传感器预算，以及1280×720和900×900窗口的七键点击/边缘快速连击/长按/松开去重/回弹/弹窗隔离/挑战输入。

曲谱：Tools/make_featured_scores.py从本地原始MIDI独立解析生成expected.json，C#验证所有136个旋律音高逐个一致（13+25+30+33+35），每首仅一遍代表乐句。默认时长24.70/37.50/42.00/42.90/43.75秒，平均速度31.58/40/42.86/46.15/48音每分钟，音区数3/4/5/6/7。规则逐级验证时间增加、平均间隔缩短、判定容差收紧，逐音验证移动/释放预算，并模拟整首满分完成。

卡农：Mutopia CanonInD.mid旋律轨1，跳过25音后33音，D5开始、D4收束。致爱丽丝：Mutopia右手轨1前35音，E5-D#5交替开头、A4收束。欢乐颂：完整30音主旋律，C4结束。保留谱面实际音高，时值按空气弹奏压缩，未多轮重复延长。卡农轻伴奏F#根音为-18半音（F#2），并按D-A-B-F#-G-D-G-A-D进入。卡农CC BY 3.0署名及原始资料保留。

完整实际音频：Logs/Audio/CoreFive/*.wav；试听：Preview/Audio/CoreFive/*.mp3。CoreFiveFullAudio.log确认每首全部主旋律按序播放一次且稀疏和声声部按计划进入，声部数8/10/20/18/16。Tools/check_core_five_audio.py检查五个完整立体声录音未削波（峰值0.329–0.361），并测量每首首音，偏差+3.60/+0.77/+0.76/-1.00/-0.97音分；首音测量不代表逐个音的音准测量，全部曲谱音高由独立源音符比对验证。报告Logs/Audio/CoreFive/pitch-audit.csv。

截图Preview/Core-Five-Library.png。成绩版本core-themes-v5隔离此前曲目、音区布局、时长的最佳成绩。未连接真实Arduino，预算和串口输入为软件验证，尚无硬件/玩家实测。


## 2026-11-22 Game Mode 100分制

变更：总分限制0–100并四舍五入显示；Perfect单音100%，所有其他有效正确输入统一Good60%；移除Early枚举、计数、处理分支和结果字段。Miss零分；Wrong仍扣单音满分20%，不推进谱面且可重试。连击无倍率，Travel/倒计时/截止时限/串口补偿保留。总分round((100P+60G−20W)/N)，最小0最大100。节奏指标Good权重0.6。

评级阈值按百分快速缩放为S95（准确率98%）、A85（准确率90%）、B70、C50、D大于0。新纪录命名空间DesertBloom.Score100.v1，与旧万分制纪录隔离；不删除旧纪录。谱面和曲目仍core-themes-v5。

构建Score100Build.log，BLOOM_BUILD_PASS 115731063，退出0。初次AssetDatabase刷新曾短暂报告新验证类未导入；同次自动刷新后重新编译、规则验证及最终构建成功，下面原生测试验证了最终二进制。

BloomScoringVerify.Rules覆盖全Perfect100、全Good60、过早正确音统一Good、Perfect前后边界、Good最晚边界、Miss零分、Wrong扣分与目标重试、混合5音场景2P+2G+1M+2W=56、连击/准确率/节奏一致性、Travel免罚、Arduino补偿、倒计时忽略、负分截0、S/A/B/C/D分级、提前结束不获星。五首原有完整满分规则模拟同步改为100。

Score100Native.log：BLOOM_SCORING_PASS与BLOOM_RUNTIME_PASS，退出0；通过实际原生结果面板显示全Good60/100和全Perfect100/100、没有Early、正确Good统计、旧万分制高分不会污染新高分、鼠标关闭结果仍有效。截图Logs/score100-good.png与score100-perfect.png，已实际查看Good截图。

Score100Regression.log与Score100Clicks.log均BLOOM_RUNTIME_PASS，退出0，覆盖五首选择/预算/评分、三种真实音色、混音/静音/回放、示范前三音和所有琴键点击、边缘连击、长按/抬起去重、弹窗隔离、挑战输入。歌曲数据、音频渲染、三种乐器、布局和此前AirPiano/Free Mode/Game Mode文字未改。


## 2026-11-22 全按钮、实际系统键盘与策略回归

实际发现并修复：KeyboardNativeFixed.log中，系统SendInput输入COM文本并按Enter后，BLOOM_KEYBOARD_FAIL Enter submitting COM text must not start a game；游戏误开始。根因是TMP输入框同帧提交并失焦后，BloomApp.Update将同一个Return继续视为游戏快捷键。BloomUI记录onEndEdit的当前及下一帧，KeyboardCaptured在此期间仍为true；不改变鼠标按钮功能、计分、曲谱、音色或布局。

焦点修复构建ControlsFocusReleaseBuild.log，BLOOM_BUILD_PASS 115751112，退出0。ControlsKeyboardFinal.log的BLOOM_KEYBOARD_PASS / 退出0：Windows SendInput向前台游戏实际发送数字1–7、A/S/D/F/G/H/J，逐个确认14次输入；按住A不重复；P示范启停、Space录制回放启停、R停止保留记录、Enter挑战开始/结束、Escape关闭结果和菜单；选曲与音色弹窗阻止底层快捷键；COM文本输入不弹音符，提交Enter不开始Game Mode。脚本每次发送前检查游戏窗口处于前台，避免发送到其他应用。

ControlsAllFinal.log，BLOOM_ALL_CONTROLS_PASS 41 button paths / sliders / score100，退出0。通过正常StandaloneInputModule鼠标按下/抬起、射线命中与行为后置条件，覆盖全部41个静态按钮及4个滑块。清单Logs/all-controls-coverage.txt。覆盖七键、Reset保留记录、New take清空、Demo/Stop、Replay/Stop、手调Reverb退出录制回放、Harmony、全部音阶实际发声、Guide、两背景、五个延迟值、COM输入/连接异常/断开、五首选曲及关闭、三原音/混音滑块/逐层静音及恢复/全部静音、Preview不录制不推进、Original重置效果、Done、开始/结束/错误后重试、结果回听/重试/下一曲/选曲/关闭。验证空录音回放按钮禁用、运行中offset锁定、各弹窗禁止点击穿透、挑战中选曲/音色与Demo的切换策略。

ControlsScoringFinal.log退出0：100分结果面板、全Good60、全Perfect100、删除Early、旧万分制纪录隔离，及计分/评级/边界纯规则。ControlsKeysFinal.log退出0；ControlsSquareFinal.log的极贴边断言曾失败。该测试原用局部0.2单位的边缘点，在方形留边视口缩放后小于一个屏幕像素，测试点现改为屏幕整像素且至少内缩1像素，模拟鼠标实际可到达坐标。后续结果见下。

测试工具本身曾出现请求/完成文件的共享读取竞争，已用支持并发读写的短文件读取修复；这是测试进程间握手，不属于游戏按键问题。已替换过时四音色/旧曲库的控件验证入口为当前全控件验证。COM异常响应使用不存在的COM9999；未连接实体Arduino，传感器/实际硬件连线与延迟未验证。


全控件最终构建与边缘复测：ControlsFinalBuild.log，BLOOM_BUILD_PASS 115751144，退出0。此次仅调整验证代码的边缘坐标，产品焦点修复逻辑未再改动。ControlsPixelSquare.log（900×900）与ControlsPixelWide.log（1280×720）均BLOOM_CLICK_PASS / BLOOM_RUNTIME_PASS / 退出0；每个琴键在整像素边缘分别连点3次均恰好记录3音，全部五首的七个琴键及挑战输入通过。之前的亚像素断言失败保留日志供追溯；最终发布版本及真实键盘、41按钮、4滑块、100分规则测试均已通过。


## 2026-11-22 第三背景：恐龙果园（仅呈现层）

新增BACKGROUND第三项3 / Dino orchard，前两个背景保留。新增BloomDinoScene原生矢量场景与文字池，七条轨道按BloomData.KeyX与现有琴键对齐。苹果读取已有曲谱/音频排程和判定，不新增输入、碰撞、得分、音效或独立节奏规则。挑战的有效时间窗口结束前苹果停留，Miss只消费原有事件；正确输入触发视觉吸附与跑动，错误输入不吃苹果。自由模式、引导、示范、回放分别映射各自原有状态。

实现边界：BloomVisualSchedule仅复制pending列表的键位、真实音高、时间和原判定标记；BloomDinoScene仅订阅既有NoteSounded与Miss事件。没有修改音频、谱面、串口或计分。Tools/check_visual_logic.py对比Logs/dino-logic-before.json，六个核心文件及BloomApp十二个原有音乐/输入方法的SHA-256完全一致。App只增加主题枚举、可视对象初始化及只读排程接口；键盘的位置、输入处理、录音、分数及回放逻辑保持原样。

初始DinoNative.log与完善后DinoFinalNative.log均BLOOM_DINO_PASS/退出0。DinoFinalNative.log还通过正常StandaloneInputModule指针输入完成生日快乐整关，13个音符、13个苹果、100分。验证切换三种背景不改变挑战Origin/状态/得分/已录音/声音及待播数量，21次琴键坐标对比完全一致；所有恐龙图形与文字raycastTarget=false。声音在恐龙尚未跑到目标时已经发出；到达和吃苹果不产生额外音符或录制。错键扑空、正确重试吃一次、Miss淡出不额外扣分或奖励。

三背景复用同一段真实录制回放，各3音，音符、音色、混音比、Harmony/Reverb、NoteSeconds逐项一致，相对DSP间隔与原录制偏差小于40ms。音频捕获位于Logs/Audio/DinoTheme。各背景全Perfect100、全Good60判分相同，切换背景不停止示范、不写入录音。

最终构建DinoEventBuild.log：BLOOM_BUILD_PASS 115796364，退出0。DinoControlsEvents.log：BLOOM_ALL_CONTROLS_PASS 42 button paths，退出0，覆盖新增背景按钮在内42个按钮、4个滑块、模式/音阶/三音色/混音/回放/结果/串口异常/遮挡策略。DinoScoreEvents.log退出0，100分结果UI及旧成绩隔离通过。DinoSquareEvents.log在900×900下BLOOM_DINO_PASS/退出0，同样完成13音100分，并通过三背景时序、录音与位置不变检查。

测试说明：全局鼠标与部分模拟鼠标测试受到其他前台窗口和焦点时序影响；系统鼠标安全检查在发现前台不是游戏时中止，没有向其他应用发送鼠标输入。最终使用-bloomBackgroundPointer通过Unity真实射线命中和标准pointerDown/pointerUp/pointerClick/drag事件完成不依赖桌面焦点的事件回归；该路径仅用于验证，不改变游戏处理代码。不能将这些日志表述为本次系统鼠标/键盘注入均通过。此前物理键盘回归ControlsKeyboardFinal.log已通过，当前键盘逻辑及输入方法保持原样。

视觉细节：同一背景重复选择不重置动画；角色平滑快速换道，允许打断改向；重复回放的密集同列预告避免标签叠在一起，每个实际发声音符仍单独响应；第三背景使用深色音符读数提升浅色天空上的对比。图形与文本池数量有上限，云朵、地形和角色均为项目原创程序绘制，不使用超级玛丽的角色或素材。截图Preview/Dino-Orchard.png与Dino-Result.png（方形窗口含原有等比例留边）。

## 2026-11-22 苹果/按键同步与速度设置

TempoReleaseBuild.log：BLOOM_BUILD_PASS 115810676，批处理退出0。
TempoRuntime.log：BLOOM_TEMPO_PASS，退出0；五首歌×五档倍率校验每个拍点和总时长等比例缩放，原音高不变。原生Unity射线及指针事件实际轮换全部五档；挑战/示范锁定调速，苹果当前音高/琴键/目标同时高亮，判定反馈同时抑制下一标记。2×生日快乐完整13音、13苹果、100分。随后改选0.75×，实际录音回放仍保留原记录13音及相对DSP间隔（误差小于40ms）。Guide关闭时自由演奏音长不受Game速度影响。
TempoControls.log：BLOOM_ALL_CONTROLS_PASS 43 button paths，退出0；包含速度按钮与4个滑块。TempoScoring.log：BLOOM_SCORING_PASS，退出0，Good60%、Wrong按单音权重扣20%、Miss0和100分结果UI保持通过。
Tools/check_visual_logic.py --tempo：4个核心文件、11个音乐/输入方法哈希不变；本次授权调整Chart速度、Challenge共用提示时刻及CaptureSettings引导演奏音长。音频合成、原始音符、串口输入与评分引擎未修改。以上指针测试不依赖系统前台窗口，不代表本次重新执行了物理键盘或Arduino硬件测试。
截图：Preview/Tempo-Sync.png、Tempo-Result.png、Tempo-Settings.png。速度入口在左侧Game Mode，开始前选择，正在演奏时停止后调整；更快倍率的成绩独立保存。

## 2026-11-22 恐龙模式用户体验修复与最终回归

构建DinoUXReleaseBuild.log：BLOOM_BUILD_PASS 115827500，退出0，无未解决编译错误。
DinoUXReleaseRuntime.log：BLOOM_DINO_UX_PASS，退出0。五档0.75/1/1.25/1.5/2倍速分别检查倒计时预告开始、GO落点Y=404及琴键目标一致；正误反馈与下一提示互斥。自由练习同样等待收集动作结束后恢复苹果和键盘提示。
实际指针连续0→6→0→6→3反向换道，5次输入、5次发声、5次吃苹果、5条录制，无越界，按实际采样时间测得最大移动速度8128px/s，符合连续缓动。New take、停止Demo与中止回放均清除旧飞行，等待0.6秒没有产生迟到的吃苹果或录音，角色平滑回中央。
2倍速完整生日快乐13个Perfect、13次收集、100分；过程中切换Dream再回Dino，角色位置、原挑战时钟和录音保持连续，进行中的苹果仍只收集一次。结果状态立即确定并锁住输入，成绩弹层等最后收集完成后（小于1秒）再显示，结果页速度锁定2倍避免错误标签。Level5在2倍速下前8个密集拍点无Wrong/Miss，动画不阻塞输入。
DinoUXReleaseControls.log：BLOOM_ALL_CONTROLS_PASS 43 button paths及4个滑块，退出0。DinoUXReleaseScore.log：BLOOM_SCORING_PASS，100/60/错误扣分与结果控件保持通过，退出0。DinoUXReleaseSquare.log：900×900窗口BLOOM_DINO_PASS，退出0；三背景录制回放的音高、音色、混音及DSP间隔一致，整关13音、13苹果、100分，主题切换不改变音乐、分数及键盘位置。
Tools/check_visual_logic.py --tempo通过：四个核心文件和十一个音乐/输入方法保持原样；StopPlayback仅新增Dino.ResetScene视觉清理通知，评分引擎、音频合成、串口协议、录音和回放排程未更改。本次使用Unity真实射线及标准指针事件验证，没有重新执行物理Arduino或系统键盘注入测试。
视觉复核截图：Preview/DinoUX-Go.png、DinoUX-Wrong.png、DinoUX-Finish.png、DinoUX-Result.png。当前目标有落点标记，错音角色短暂暖色摇动，Miss冷色反馈；READY/GO/FINISH显示在琴键轨道右侧空白处，避免覆盖苹果。

## 2026-11-22 开始阶段无声、不移动和苹果重影

DinoWarmupBuild.log：BLOOM_BUILD_PASS 115828672，退出0。倒计时输入原先被Challenge.Submit直接拒绝，导致TriggerNote在发声和移动之前返回；现仅恐龙背景增加Warmup反馈，途经音区同样反馈，沿用当前音色但不产生和声攻击、不计分、不推进、不记错、不消耗苹果、不写入正式录音。GO后评分沿用原规则。
恐龙Game和示范/回放移除半透明未来苹果，只保留当前目标。Game反馈期间隐藏预告，避免当前苹果与重复音预告被理解为同一个苹果的重影。
DinoWarmupRuntimeRetry.log：BLOOM_DINO_UX_PASS，退出0；五档倍率分别在倒计时通过真实Unity指针事件点击七键，总35次均产生声音并移动到对应音区，Score/Index/RecordedCount/Wrong/Eaten均不增加；每档重复音开头VisibleApples=1。音频来自实际AudioListener捕获，Logs/Audio/DinoWarmup五个WAV的RMS分别0.1471/0.1409/0.1434/0.1378/0.1435，峰值0.4881–0.5983，确认实际输出非静音。2倍速13音、13收集、100分及Level5密集输入仍通过。
首次DinoWarmupRuntime.log在首个自由弹奏的“短动画仍在飞行”时序断言失败，未执行倒计时检查；同构建重跑上述完整专项通过。该首次失败日志保留，不能作为全套通过结果。
DinoWarmupControls.log、DinoWarmupScore.log、DinoWarmupRegression.log均退出0：43按钮/4滑块、100分计分、原生完整13音13苹果100分、三背景录音回放音高/设置/时序一致。
Tools/check_visual_logic.py --tempo --warmup通过，四个核心文件和十个其余方法未改；TriggerNote的准备反馈分支为本次明确变化，评分引擎、音频合成及串口协议不变。未重新执行实体Arduino或系统键盘注入测试。
视觉复核并保存Preview/Dino-Warmup-Countdown.png，开头只有一个不透明的目标苹果。

## 2026-11-22 Background精简

BACKGROUND菜单仅创建两个按钮：1 / Desert flower、2 / Dino orchard，面板由154缩短为115高。Dream procession不再是用户可选项；旧资源保留，音乐/录音/计分/串口逻辑未改动。对应控件与恐龙回归使用两种可选背景。
TwoBackgroundsBuild.log：BLOOM_BUILD_PASS 115828627。TwoBackgroundsControls.log检查菜单恰好两个背景按钮，并通过两背景切换和42按钮/4滑块回归。旧Dream专用资源验证通过代码选择归档主题，不再依赖已删除的菜单按钮。

## 2026-11-22 Demo按钮与完整示范回归

发现并修复：Stop demo原先只清空排程，GuideStep保留在途中；现在显式停止回到开头并显示Demo stopped，完整自然结束显示Demo finished且按钮恢复Demo / P。手动弹奏接管使用StopPlayback(false)，保留输入发生时的引导位置，避免设置已捕获但引导被重置后错位。恐龙场景显式显示DEMO。
首次完整测试DemoReviewRuntime.log在Canon #32的音高/音色/40ms时间组合断言未通过；当时未输出分项数值，不能据此认定已确定唯一原因。音频ToneAt在缓存未命中时同步生成采样并以max(目标DSP,当前DSP+5ms)排程，存在越过100ms提前量的路径。本次只将Demo的音频排程提前量增加至350ms，实时输入和真实录音回放仍保留原先时序；增加逐音CSV以核对实际数值。
最终构建DemoReviewFinalBuild.log：BLOOM_BUILD_PASS 115838467，退出0。
DemoReviewFinalRuntime.log：BLOOM_DEMO_PASS，退出0。实际Unity射线和指针点击覆盖开始/停止、快速四次切换、停止后无后续音符或残留飞行、保留原录音、手动接管只记录一个实际音且保持当前音高和引导、换曲停止Demo、从Game countdown切入Demo无成绩弹层。
五首完整2倍速示范共136音：Birthday13/Piano、UkkoNooa25/Guitar、OdeToJoy30/Kantele、Canon33/Piano、FurElise35/Guitar。每个音的源音高、当前音色、DSP相对拍点均通过，Demo-*-timing.csv中最大相对拍点误差为0.000000秒；此数值为音频排程时刻，不代表硬件声卡的绝对延迟。自然结束均无剩余pending、不写入正式录音，GuideStep=0且按钮/状态正确恢复。
实际AudioListener捕获Logs/Audio/DemoReview五个WAV，RMS依次约0.0552/0.0550/0.0602/0.0668/0.0575，均为非静音。DemoReviewFinalControls.log：BLOOM_ALL_CONTROLS_PASS 42 button paths/4 sliders，退出0。
Tools/check_visual_logic.py --tempo --warmup --demo通过：历史快照中四个音频/评分/编曲/串口核心文件和八个其余方法不变；显式排除已授权的速度、准备反馈、提示文字删除以及当前Demo状态/排程变化。没有重新执行实体Arduino和系统键盘注入测试。
视觉复核：Preview/Demo-Orchard.png显示Stop demo与DEMO、当前发声音符；Preview/Demo-Finished.png显示Demo finished、按钮恢复与首音引导。

## 2026-11-22 Mega 2560 / COM3 离线配置

用户确认 HC-SR04 接线Trig=D4、Echo=D3、VCC=5V、GND=GND，并说明板子尚未连接、先配置文件。本阶段未上传、未打开实体串口，也未进行实体传感器验证。
固件Arduino/AirPiano7Notes/AirPiano7Notes.ino限制目标ATmega2560，串口9600；保留七个初始区间21–168cm、3读数中值、3次确认、2cm滞回、60ms采样。新增INFO启动标识与每秒STATE距离诊断，仅NOTE变化触发Unity。
Arduino CLI 1.5.1、本机Arduino AVR Boards 1.8.8真实编译通过，Logs/Mega2560Compile.log退出0。Flash5904/253952 bytes、RAM255/8192 bytes。输出Arduino/Output/Mega2560/AirPiano7Notes.ino.hex；SHA256 0748A5CA24DD1B3F772AC9AB863A6D8C885A74B89EB7FA567FF10874B79BDDD1。
Arduino/Mega2560.ps1默认Compile，支持Status/Upload/Monitor，默认FQBN arduino:avr:mega:cpu=atmega2560、COM3、监视9600；Upload/Monitor先检查端口存在，所有CLI失败转为明确错误。脚本自动查找已安装IDE中的CLI，构建/输出位于工作区Arduino/Build及Arduino/Output。
离线编译修复：最初CLI board attach写入default_port=COM3，导致CLI1.5.1在Compile阶段也尝试发现未连接的COM3并失败。现sketch.yaml只固定FQBN，上传/监视端口由脚本提供，因此无需硬件即可编译。README-Mega2560.md包含接线、脚本命令、区间表、诊断解释与联调步骤。
Unity BloomSerial.Port默认COM3，输入框从该配置初始化，连接仍由按钮触发。Mega2560UnityReview.log的BLOOM_PROTOCOL_PASS确认INFO/STATE被忽略且分片、非法报文、同区去重、释放重入、七键解析通过；已重新打开Unity到恐龙场景。未重新构建Windows分发包，本次Unity源码已编译并运行，已有分发包仍使用此前的端口选择方式。

## 2026-11-22 Harmony实际声音与开关修复

HarmonyReviewBuild.log：BLOOM_BUILD_PASS 115847979，退出0。HarmonyReviewRuntime.log：BLOOM_HARMONY_PASS，退出0。HarmonyReviewControls.log：42按钮/4滑块回归，退出0。
修复已预排Demo音符不跟随Harmony开关：伴奏使用独立HarmonyScheduled状态，保留BaseHarmonyAttack，关闭取消未来伴奏，打开可重排未播放伴奏；播放中途打开还会让当前和弦进入伴奏，没有新增或重排主旋律。重复ON幂等，未播放音符的实际设置同步开关。Harmony OFF当前声部35ms淡出，未来声部直接取消，换和弦60ms交接避免叠低音，Stop清空伴奏集合。
伴奏从0.11/0.055调整为0.18/0.10，音长从0.45–1.15调整为0.65–1.6秒；主音增益0.88和音色采样不变。混音全静音时停止现有伴奏且不产生新伴奏。演奏、录音、曲谱、评分与串口路径未修改，源码快照Logs/HarmonyLogicBefore.json及Tools/check_visual_logic.py --harmony通过：4文件+4方法哈希一致。
实际UI及音频覆盖：预排首音之前ON/OFF取消、乐句中途ON立即加入且主音计数不变、重复ON、OFF淡出；Piano/Guitar/Kantele各一对原音OFF/ON；将回放前开关反置后回放仍恢复录制状态和准确音高；全混音静音/恢复；倒计时试音无和声，Game错键无和声、正确重试只进入一组和弦且Hits/Wrong/Recorded原规则保留。
五首完整2倍速Harmony ON：136个主旋律音符、72个预期伴奏声部，源音高、乐句根音序列、主旋律相对DSP间隔（容差40ms）均通过，Demo不写入录音；停止后无伴奏残留。
实际AudioListener录音分析：三对ON/OFF中80–300Hz频带能量比约Piano53.18、Guitar9.86、Kantele10.39；总体RMS比0.995/1.075/1.008，说明加入低频层次而非单纯放大整体音量。三对及五曲ON样本均无接近满幅样本，最大峰值约0.4022。分析见HarmonyAudioAnalysis.json、HarmonyFullOutputAnalysis.json；不能据此声称所有播放设备上的主观听感完全一致。
未进行实体Arduino输入验证，当前硬件仍由此前用户说明为未连接；本次是Unity原生音频及UI事件验证。

## 2026-11-22 Harmony可听辨识度第二轮

用户反馈上一轮ON/OFF听不出差别。上一轮主要增加低音/五度，且提供1.4秒单音样本，不足以直观比较。此次加入中音区三度，按根音0ms、五度55ms、三度110ms轻分解进入，增益0.18/0.10/0.22，主旋律0.88不变。Canon的B/F#使用小三度，FurElise的A使用小三度、E使用大三度，其他内置和弦按大三度；自由演奏三度/五度沿用当前音阶。换和弦还取消上一组未起音的后续声部，避免快速输入留下迟到的琶音。
HarmonyClarityBuild.log：BLOOM_BUILD_PASS 115849894，退出0。HarmonyClarityRuntime.log：BLOOM_HARMONY_PASS，退出0；五首完整2倍速136个旋律音符，108个预期伴奏声部，音高、调性、原旋律DSP节奏、开关/静音/错键/回放均通过。HarmonyClarityControls.log：42按钮/4滑块通过，退出0。Tools/check_visual_logic.py --harmony：4文件+4输入/录制方法哈希不变。
新三种原音ON/OFF录音：中音E4频带315–345Hz能量比约Piano293.3、Guitar266.6、Kantele117.7；各ON样本和五曲完整ON均有实际音频、无满幅削波。分析数据HarmonyClarityAudioAnalysis.json。这是信号层面的新音符证据，不代替用户主观试听。
新录同一整段Birthday的OFF与ON，均Piano/2倍速/原音/无混响/主音增益相同。合成对比Preview/Harmony-OFF-then-ON.wav，长度26.12秒：前12.61秒OFF，0.9秒空隙，约13.51秒开始ON。仅对齐首个起音并在片段尾端做8ms防爆音淡出，无单独响度归一或旋律改变。

## 2026-11-23 固定Song melody模式并移除音阶按钮

按照用户截图固定显示Song melody / C Major，用普通TMP文字替代Scale按钮；移除箭头、点击回调及控件刷新入口，用户界面不再提供其他音阶选择。保留既有歌曲源音高、Guide、录音、音色和计分逻辑。
FixedMelodyBuild.log：BLOOM_BUILD_PASS 115849271，退出0。FixedMelodyControls.log：验证固定文字raycastTarget=false、无父Button且默认Scale=MajorScale，41个按钮与4个滑块回归通过，退出0。Tools/check_visual_logic.py --harmony：4个文件/4个音乐输入方法哈希不变。

## 2026-11-23 删除Harmony选项，永久OFF

用户明确要求移除Harmony选项，只保留OFF。移除顶栏按钮、文本刷新和点击入口；应用Harmony兼容属性固定false，SetHarmony不能开启。删除伴奏调度分支，QueueNote对所有来源强制Harmony=false/HarmonyAttack=false，包括旧ON录音回放。原有旋律发声、三种乐器、混音、Reverb、曲谱、Arduino和评分保留。
HarmonyOffBuild.log：BLOOM_BUILD_PASS 115841435，退出0。HarmonyOffRuntime.log：BLOOM_HARMONY_OFF_PASS，退出0，覆盖无选项/无法重启、三种乐器各三个原音、三层混音、注入旧ON录音后真实回放只有一个旋律声部且无伴奏、五首Demo各前三音源音高不变、Game错键/正确重试维持Wrong1/Hits1/Recorded2。全部过程中Harmony voice计数为0。
HarmonyOffControls.log：BLOOM_ALL_CONTROLS_PASS 40 button paths/4 sliders，退出0。Tools/check_visual_logic.py --harmony --permanent-off：4个歌曲/评分/串口/编曲文件及3个其余音乐/录制方法哈希保持一致；TriggerNote仅删除已不可达的Harmony入口判断。
旧ON/OFF试听、调音测试和历史日志保留为开发记录，不再代表当前产品可选功能。README已更新为永久OFF，未测试实体Arduino。

## 2026-11-23 顶部面板仅四控件

顶部Performance controls从828×165精简为828×64，仅显示Sound、Guide、Reset / R、Demo / P四个按钮，同排布置。移除该面板的AirPiano标题、副标题、Song melody文字、Reverb文字与滑块；Harmony已永久OFF。其他面板、歌曲源音高、录音、计分与Arduino保持原样。三种乐器、Sound弹窗内混音及3个混音滑块保留；本次只隐藏Reverb入口，不改变旧录音中保存的声音设置。
FourControlsBuild.log：BLOOM_BUILD_PASS 115840235，退出0。FourControlsRuntime.log：顶部恰好4按钮/4个按钮标签/0滑块检查通过，所有40个按钮及3混音滑块回归通过，退出0。Tools/check_visual_logic.py --harmony --permanent-off：4文件+3方法哈希一致。实际截图Preview/FourControlsPanel.png已目视确认四控件同排且没有额外标题或选择项。

## 2026-11-23 全量回归及ArduinoInput接板准备

当前项目实际输入已整理至Assets/Scripts/ArduinoInput.cs，BloomApp自动GetOrAdd该组件并接入TriggerNote/Zone；BloomSerial保留旧场景兼容外壳。旧根工程Assets/AirPiano7/Scripts/ArduinoSerialInput.cs不参与当前游戏。
修复：串口请求与实际连接/有效数据状态分开；后台读取、有限队列与主线程回调；同区NOTE去重、STATE/INFO只做诊断；0.5秒过期NOTE丢弃，128事件容量及每帧8个触发上限；4秒心跳超时释放区域；断线清积压、自动1.5秒重试；断开不Join阻塞UI，新连接等待旧线程释放端口；禁用/退出关闭资源。只有InputReady才启用Arduino补偿及开局驻留输入。补充传感器在选曲、Sound、端口配置与文本输入时的隔离，避免设置过程误弹。

初次全量构建PreflightBuild.log：BLOOM_BUILD_PASS 115868543，退出0。新脚本初次导入时有暂态ArduinoInput类型未登记信息，随后同进程刷新恢复并构建通过；PreflightCleanCompile.log单独干净编译与协议复核退出0，无error CS。最终构建PreflightFinalBuild.log：BLOOM_BUILD_PASS 115869731，退出0，无error CS。
全量覆盖12组：Core、Controls、Scoring、Clicks、Tempo、Dino、DinoUX、Demo、HarmonyOff、Arduino、Square、Keyboard，均通过。汇总Logs/PreflightReport.json与PreflightResults.json。最终模态输入修复后，对Arduino/Controls/Scoring/Keyboard四组重新运行并通过，其余不受该fromArduino/UI隔离分支影响的测试保留此前完整结果。

具体覆盖：五曲五级递进与硬件运动预算；100分/Good60%/Wrong扣20%单音权重/Miss0；40个按钮/3混音滑块/顶部四控件与两种背景；七键边缘三连击、长按、释放去重、八连击；三种真实音色的实际AudioListener非静音/不过载、混音静音与回放；五档速度及苹果/键位同步；恐龙倒计时/错误/Miss/快速反向/重录/换背景/结果收尾；五首完整Demo136音及逐音音高/时序；永久Harmony OFF及旧ON录音播放去伴奏；900×900控件；系统Windows SendInput实际14个演奏键/长按/P/Space/R/Enter/Escape与弹窗及COM焦点，17阶段通过。
键盘自动化首次PreflightKeyboard.log因ACK文件锁冲突中断，已在Tools/verify_keyboard.ps1改为FileShare.ReadWrite|Delete写入并仅重试ACK、不重发按键；PreflightKeyboardRetry.log和最终PreflightFinalKeyboard.log均完整通过、退出0，前台严格限定测试游戏窗口，没有向其他应用发送按键。

Arduino模拟不是只有字符串单测：实际worker/解析/主线程/游戏回调链路验证七区、保持不连发、移出重入、分包/非法帧/超长恢复、诊断不弹奏、超时释放恢复、主线程卡顿后丢过期输入、模拟拔插/同区重连、2000条洪泛恢复、开局驻留首音、250ms补偿两次Perfect、慢Open不阻塞、20次快速重连无泄漏及禁用释放，所有已打开模拟传输均Dispose。最终PreflightFinalArduino.log还通过选曲、Sound、COM文本编辑对传感器的隔离测试。

Mega2560固件由本机Arduino CLI/AVR1.8.8重新编译，PreflightMegaCompile.log退出0，Flash5904/253952、RAM255/8192 bytes。端口只读检测PreflightHardwareStatus.json为[]，当前没有检测到COM3，未上传、未打开实体串口、未做真实超声波识别或延迟校准。默认Mega2560/COM3/9600/8N1/DTR，AutoConnect=false，Trig=D4/Echo=D3。接板步骤Arduino/READY-TO-CONNECT.md；编译/上传/监视Arduino/Mega2560.ps1。
Tools/run_full_preflight.ps1为可复跑软件测试入口，含12组（可SkipKeyboard），已做语法校验；当前完整实测由记录中的顺序工具调用执行。Tools/check_visual_logic.py --current：歌曲、评分、编曲3文件及3个其余录制方法哈希保持一致，串口与输入隔离为本次明确变化。原有原音/混音、四控件布局、两背景、Harmony永久OFF、五曲策略保留。

2026-11-23 实体 Arduino 串口修复：COM3 识别为 Arduino Mega2560。直接串口探针 Logs/ArduinoPhysicalProbe.json 收到实际 INFO/NOTE/STATE，包括 NOTE,0,3.6 和 NOTE,1,16.1，证明板端10cm分区固件正在运行。原 Unity Mono SerialPort.Read(char[],0,256) 的真实编辑器测试 ArduinoPhysicalBefore.log 在15秒内始终 Connected / Waiting for sensor，未解析任何包。改为阻塞读取首字节、再仅排空当前可用字节，避免短包读取超时丢失；保留超时重试及所有主线程/队列/去重策略。ArduinoPhysicalAfter.log 同样真实 COM3 测试通过：device=AIRPIANO_MEGA2560，InputReady=True，18个NOTE回调、18条实际演奏记录、zonesMask=63（0–5共六区），移手后 zone=-1 / distance=81cm。第七区本次尚未实体验证；未声称实体音准或实际声压测试已完成。编辑器硬件探针 Assets/Editor/ArduinoHardwareVerify.cs 仅显式调用时运行；普通启动不自动连接。原先“未接板”记录是历史状态，以本条实体测试为准。
修复后 Windows 构建 ArduinoReadFixBuild.log：BLOOM_BUILD_PASS 115870414；ArduinoReadFixRegression.log：ARDUINO_INPUT_PASS / BLOOM_RUNTIME_PASS，模拟七区、短包、保持去重、断线重连、超时/洪泛、评分补偿和释放回归通过。Tools/check_visual_logic.py --current 通过，歌曲/计分/编曲保持不变。
