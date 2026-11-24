# 整理后的验证

日期：2026-11-23。

历史验证见 `History/VALIDATION.md`。本次原始报告在 `Reports/Logs`；较早的硬件修复前后记录在 `Reports/History/Logs/ArduinoPhysicalBefore.log` 和 `ArduinoPhysicalAfter.log`。

本次检查包括：资源 GUID 保留、两个场景可用、共享会话无重复、切换时录制和乐器设置保留、Game Mode 时间基准和 Demo 不重启、七键与 Arduino 模拟回归、UI 控件和键盘输入。测试结果以 `Reports/Logs/OrganizationResults.json` 为准。

实际结果：**13/13组软件回归通过**。包含场景、Arduino模拟、核心歌曲/音色、40个按钮与3滑块、计分、七键、速度、恐龙、恐龙体验、五首完整Demo、永久Harmony OFF、900×900界面、系统键盘17阶段。`check_visual_logic.py --current` 仍通过，歌曲/计分/编曲与3个音乐方法基线保持一致。

最终运行程序更名为 `AirPiano.exe` 后重新构建通过（116012304 bytes），并再跑场景和全部控件两组，均退出0，见 `OrganizationFinalResults.json`。更名前的同版运行时逻辑执行了上述13组完整回归；最终构建只变更程序名称与编辑器工具，不改运行时逻辑。

静态结构检查验证两个场景各有正确入口且无缺失脚本，Build Settings 恰有两个场景。移动清单中的58条脚本meta移动记录可解析，源文件名无重复；新目录由Unity生成对应文件夹meta。真实恐龙场景独立启动与COM3复查见 `OrganizationPhysicalDinoRetry.log`：Scene=DinoOrchard、Theme=Dino、InputReady=True、Device=AIRPIANO_MEGA2560，收到实时状态81.8cm。本次没有手势输入，不能将该次检查算作七区实体识别验证。第一次实体复查COM3暂不可用，日志 `OrganizationPhysicalDino.log` 保留；单独直接读取及Unity重试恢复，未修改端口或固件来绕过错误。

整理后的 `Arduino/Mega2560.ps1 -Action Compile` 也通过：Flash5950 bytes、RAM255 bytes。本次整理没有重新刷写开发板。原先实际18次演奏的记录在History中，仍仅覆盖六区。

旧工程、原始资料与旧输出均归档保留。工作区移动记录在 `../Archive/OrganizationManifest.json`（从工程目录起算），该清单按移动顺序记录。

按用户明确要求，最终Assets顶层改为Scripts、Audio、Music、Art、Scenes、Plugins：运行时代码、Editor和Tests统一进入Scripts；采样移至Audio/Resources；曲谱移至Music/Resources；图片移至Art/Resources；TextMesh Pro移至Plugins。保留全部资源键及meta，未改变歌曲、音高、计分或输入逻辑。首次导入短暂引用旧编译缓存，随后构建成功，AssetFoldersBuild.log：BLOOM_BUILD_PASS 116012919；再次独立导入 AssetFoldersCleanImport.log 无CS错误、结构检查通过。更新工具物理路径，check_visual_logic.py --current 保持通过。本次针对移动后资源再运行Scenes、Core（五曲/三音色/混音）、Controls（全部控件）、Arduino模拟四组，结果见Reports/Logs/AssetFoldersResults.json。
Arduino连接相关代码已独立到Assets/Scripts/Arduino（ArduinoInput.cs、BloomSerial.cs），meta随文件保留；鼠标验证工具移至Scripts/Tests/Runtime，Input只保留琴键交互。代码内容未变，核心逻辑基线校验仍通过。Unity重导入及场景结构结果见Reports/Logs/ArduinoFolderEditorReady.log。

Hierarchy改造：两个场景现在保存实际AirPiano根对象及Managers（GameManager/GameModeManager/AudioManager/ArduinoManager/SceneManager）、Cameras、Canvas/Viewport/Scene Objects、UI的Panels/Piano Keyboard/Overlays、EventSystem。七个琴键和面板RectTransform保存到场景，运行时复用序列化对象；动态曲库项不复用待销毁对象。首次复测发现泛化复用导致曲库刷新空引用，已改为仅复用AuthoredUIElements数组中的对象。原失败日志Hierarchy*保留，修正后完整回归HierarchyFixed中12组通过，DinoUX因测试采集仍挂在旧GameManager位置而失败；将所有采集测试改为挂到实际拥有AudioListener的AudioManager后，最终再跑Clicks、Dino、DinoUX、Demo四组全部通过。生产运行时代码在后一次仅测试适配构建中未变，13组有效结果汇总HierarchyValidationSummary.json全部通过；不是声称原始失败运行全部通过。
最终构建HierarchyFinalBuild.log通过116035924 bytes；HierarchyAuthoredAssetsFinal.log无CS错误，两个场景分组、对象引用、2相机/1Canvas/1EventSystem和七键检查通过；五档倒计时监听器WAV均非空且有实际声幅，HierarchyWarmupAudio.json保留样本数和峰值。歌曲/计分/编曲基线仍通过。没有在本次Hierarchy改造中重新上传或进行实体Arduino测距验证。
旧启动器场景副本保存在Reference/RetiredScenes/BeforeAuthoredHierarchy。普通Build不重建手工布局；预览/显示层级菜单不再重开并覆盖当前场景。对象层级及编辑方法见Docs/SceneHierarchy.md。
实时接板检查：现有Unity会话中COM3/Mega2560/9600连接正常，识别AIRPIANO_MEGA2560，InputReady=True、HasData=True、无串口错误。20秒窗口收到2次实际按键事件，zoneMask=3（A、S），结束时Key1/5.5cm、最近状态0.285秒。详见Reports/Logs/ArduinoLiveConnection.json；没有声称本次覆盖D或全部七区。检查后保留Unity播放和串口连接。编辑器菜单AirPiano/Arduino/Check Connection可再次检查，无需关闭编辑器或重置演奏。

2026-11-24 花朵空白与输入联调：根因是保存的DesertFlowerView对象缺少CanvasRenderer。给View加RequireComponent，EnsureView增加兼容修复，编辑器修复工具显式清除临时标记并保存到两场景；DesertFlower.unity现在实际包含CanvasRenderer序列化块。新增FlowerRenderVerify验证提交网格>10000顶点、屏幕右侧暖色沙漠像素、三次恐龙往返与七键输入，输出Flower-Restored.png，已目视确认七朵花及完整背景。完整回归入口加入Flower渲染组。
识别联调先有一段原始串口采集（不发声），该段无回波；恢复Unity实时演奏后InputReady/HasData均True，无串口错误，收到13次NOTE，zoneMask=63（A/S/D/F/G/H六区），用户确认“现在有声音”，随后单独确认“J区正常发声”。后一次窗口的日志未覆盖J，所以不声称一个自动采集窗口完整抓到七区。原始及实时证据在ArduinoRecognitionRaw.json、FlowerInputLiveSixZones.json、FlowerInputJCheck.json、FlowerInputPhysicalSummary.json。本次没有更改或重新上传固件；10cm区域、音高、歌曲和计分算法保留。修正界面陈旧NOTE,0,25.0示例为10cm per key，连接状态明确显示键盘字母/Key编号/距离。
FlowerInputFinalResults.json六组（Flower、Scenes、Arduino模拟、Core、Controls、Clicks）全部退出0。FlowerInputFinalBuild无CS错误通过116040492 bytes，随后持久化场景渲染器后的FlowerPersistedRepairBuild通过116040756 bytes；最后只改场景组件持久化，生产代码未变，重跑Flower/Scenes见FlowerPersistedResults.json。核心歌曲/计分/编曲及三个音乐方法哈希检查仍通过。

2026-11-24评分审计：100分权重与公式经1500组独立decimal预期随机组合检验一致。复现两个问题：恰好Perfect边界受浮点误差判成Good；正确键无提前边界，13音符测试曲可约0.02秒结束并拿63分。用户明确选择“限制有效时间窗”。已加入0.1微秒数值容差和GoodWindow提前限制；过早输入返回Travel、不推进曲谱、不计分、不录入正式演奏，花朵与恐龙仍可试听，不增加Early类别。目标键在准备时WAIT、可计分时PLAY NOW。100/60/0/−20单音权重、Combo、星级、记录键与既有最高分保留。
五首真实MIDI经实际解析/编曲/评分源码测试，1000次快速轮按均不能提前完成，最多命中当时首音；五首逐拍Perfect都100分。Before/AfterWindow/RealSongs.txt在Reports/Logs/ScoringAudit中，主机纯规则测试仅对未使用的音高依赖与曲目排名做最小stub，评分引擎、曲谱模型、MIDI解析、编曲均为项目实际源码。Unity最终完整14组ScoreWindowFinalResults.json全部退出0，包含两背景提前发声不计分、边界/补偿/结果UI、Arduino模拟、提示/速度/恐龙/Demo/17阶段系统键盘。最终构建116045172 bytes通过。此前在最终构建尚未完成时启动的ScoreWindow前缀试跑已终止，不纳入通过结论。
Reference/Validation/ScoreWindowBaseline.json记录此次用户确认的评分新基线，旧基线不覆盖；check_visual_logic.py --current更新为PREFLIGHT_CORE_BASELINES_PASS，其他核心与音乐方法仍按旧基线核对。完整规则见Docs/ScoringRules.md。本次未重新测量实体Arduino时间延迟，250ms为现有配置。
2026-11-24按用户要求简化Game Mode琴键：移除WAIT、PLAY NOW及键上的CORRECT/WRONG/MISS/PLAYING状态文字，保留音名、快捷键、高亮、颜色及图标反馈；运行及结算关闭后都按Game Mode隐藏。Free Mode保持原提示。评分引擎和有效时间窗没有修改，核心基线校验通过。SimpleGameCueResults.json中评分/控件两组通过；最终补充结算关闭后的隐藏验证见SimpleGameCueFinalScoring.log。
最终SimpleGameCueVerifiedScoring.log退出0，验证倒计时、有效时间和结果面板上Game Mode键无状态文字；关闭结果会调用Cancel返回Free Mode，该模式保留原有PLAY NEXT等提示，但WAIT/PLAY NOW不会出现。此前SimpleGameCueFinalScoring.log失败源于把返回Free Mode误当作仍在Game Mode的测试预期，已按实际流程修正，生产评分引擎没有改动。

2026-11-24 曲谱推进修复：旧高亮提前1.6/速度秒出现，而评分只接受Good窗口内输入，导致照着提示弹奏却只试听、不推进。现由引擎同一有效窗口谓词驱动可弹高亮；恐龙苹果保留提前下落预告，进入有效窗口后才同时高亮。Arduino提前经过非目标区不再发出试听杂音；倒计时试音保留，评分权重与有效窗口不变。

最终构建MelodyCueFinalBuild.log成功，MelodyFlowResults.json的7/7组退出0：PlayOnCue、Arduino模拟、Scoring、Tempo、DinoUX、Flower、Controls。新增PlayOnCue通过真实指针只根据可见高亮选择按键，两个场景各完整弹完五首，共10次；每次点击恰好推进一个音符，零漏音，实际发声事件音高序列逐项等于原曲谱，无额外Warmup。10个真实监听器WAV均非静音，见Audio/PlayOnCue和MelodyFlowAudio.json。Tempo包含五档速度、完整2x游戏100分和回放时间检查；Controls覆盖40按钮路径。核心基线检查通过。此轮没有进行实体Arduino完整五曲演奏，串口相关结论来自模拟输入回归。


2026-11-24 未弹完提前结束修复：之前回归仅跟随提示及时点击，漏测玩家停顿。根因是Tick超时直接增加Index并跳过未弹音符，到末尾即结算。现超时仅记一次Miss并保留当前目标；迟到正确键仍发声、录制及推进，但不追加分数，后续节拍顺延。最后一音未弹不自然结算，主动结束仍可用，待补弹Miss在主动结束时不重复计数。恐龙超时苹果保留，不创建重影；花朵与恐龙共享规则。

PendingNotesBuild.log构建成功116060228 bytes。PendingNotesResults.json的7/7组全部退出0：SlowPlay、Scoring、PlayOnCue、Arduino模拟、DinoUX、Tempo、Controls。生日快乐13音、Ukko Nooa25音、欢乐颂30音、卡农33音、致爱丽丝35音均实际指针弹完整首，每首在首音、中间和末音停顿超时，确认期间无结算、无跳音，补弹后逐音音高与源曲谱一致，每首恰好3个Miss；实际监听器录音在Reports/Logs/Audio/SlowPlay，五文件非静音。另两个背景各正常弹完五首，共10次完整回归。本轮合计15次完整演奏，摘要PendingNotesSummary.json。

ScoringAudit/PendingAfter.txt用生产引擎和曲谱模型验证1500组独立decimal公式、精确边界、早按防刷、单调时间长停顿、Arduino补偿迟到输入、主动结束无重复Miss。核心基线检查通过，显式记录当前结束策略变化及原有权重。本轮Arduino仅模拟输入，未进行实体完整歌曲复测。


2026-11-24 清理废弃背景：删除LegacyDreamView、Dream贴图及说明、专用BloomDreamVerify测试和对应meta，移除启动创建、旧命令行入口、布景分支和构建导入代码。BloomTheme显式保留Flowers=0/Dino=2，避免已保存场景枚举值错位。切换时重复场景根对象先停用后销毁；实际场景回归确认包括停用对象在内仅剩一个AirPianoScene，不再出现Legacy Dream。现有两套视觉、Overlays弹窗及管理器仍在使用，保留。

首次CleanupBuild导入仍引用已删除源文件的旧缓存，不算构建通过。重新导入后的CleanupFinalBuild成功107656880 bytes，CleanupResults.json六组全部退出0：Scenes、Flower、Core、Controls、Arduino模拟、DinoUX。覆盖反复切场景与无隐藏重复对象、实际花朵网格、五级规则/三乐器/混音/回放、40按钮路径、模拟串口和恐龙动画。check_visual_logic.py --current通过；LandNote仅移除旧Dream.StepTo调用，单独说明并记录在RetiredBackgroundCleanupBaseline.json，不覆盖历史基线。评分引擎及歌曲未改。本轮未实体演奏Arduino，删除清单在RetiredBackgroundCleanup.json。
