[English](Readme/README.en.md) | [日本語](Readme/README.ja.md)

# Adaptable Dialog Analyzer 可适配型对话分析器

这个程序抽离并通用化了 [SekaiTools](https://github.com/BLACKujira/SekaiTools) 的对话统计逻辑。需要在Unity编辑器使用，所需的Unity版本为 `2022.3.62f3c1`。

![MentionCountEditor](Readme/Image/MentionCountEditor.png)

## 使用方法

1. 打开 `Assets/Scenes/CharacterEditor.unity` 场景
2. 将所需的角色定义和昵称定义放入场景中 `SceneBase` 的 `Global Config` 组件中
3. 从 `Assets/Windows` 选择需要的功能拖到场景中
4. 添加窗口所需的适配组件，并设置窗口中组件的引用
5. 点击 `Play` 按钮运行程序

基本流程：先统计对话并生成提及矩阵，再在剧情选择器和对话标记窗口中人工校正，最后通过编辑器或批处理窗口保存、检查、导出结果，或流程化生成展示视频。

抱歉由于此程序的功能过于零碎，我无法详细的说明这些窗口的用法，建议安装 [Unity MCP](https://github.com/CoplayDev/unity-mcp) 配合智能体使用此程序。

## 功能列表

### 统计录入

- `CharacterMentionCounter` — 按角色昵称定义扫描已加载剧情，统计角色之间的提及，实时显示进度，并按章节保存 `.mcm` 数据。
- `ObjectMentionCounter` — 用 `ObjectNameDefinition` 扫描剧情，统计每个说话者对指定对象的提及（每句每条规则取一次），保存 `.omcm`。
- `ObjectMentionCounterMuti` — 同上，但保留同一句中的多次匹配及匹配位置，保存 `.omcmm`，用于按出现次数统计。

### 结果查看与人工校正

- `MentionCountEditor` — 角色提及主界面。按说话者查看提及总数，打开剧情选择、对话标记、多义昵称和差异检查等子窗口，并保存修改、导出已匹配台词和昵称定义。
- `ObjectMentionCountEditor` — 对象提及主界面。选择说话者查看对象提及次数，打开单角色、多角色或歧义处理等子窗口，并保存修改。
- `DialogueViewer` — 只读剧情查看器，用对话气泡顺序显示章节台词，适合核对原文。

### 批处理与工具

- `GenerateMentionedCountDiff` — 比较新旧两份角色提及数据，输出次数变化、新增/移除匹配及命中规则到 `diff.json`。
- `GenerateMentionedCountSample` — 按“说话者 → 被提及角色”均匀抽样台词，每个组合最多取 `samplePerSpeaker` 条，并按角色保存 JSON。
- `GenerateOMCResult` — 导出对象提及的汇总结果（角色、提及次数、台词数）为 JSON。
- `GenerateOMCMResult` — 导出多次对象提及的汇总结果为 JSON。
- `MentionedDensityCounter` — 统计“提及人数相对台词长度”的高密度台词，筛选后取前若干条并保存 JSON。
- `PasteMarkedUnidentifiedMentions` — 把一份数据中已消除歧义的标记复制到另一份同章节数据，并保存目标数据。
- `ProjectSekai_CoAppearedCounter` — 针对 Project Sekai 剧情，统计同一场景中同场出现的角色两两组合，按章节输出 JSON。
- `ProjectSekai_MeetCounter` — 针对 Project Sekai 剧情，统计相邻连续对话的角色组合，遇到转场重置，按章节输出 JSON。
- `ConventToSekaiToolsNCM` — 将 `.mcm` 矩阵转换成 [SekaiTools](https://github.com/BLACKujira/SekaiTools) 可以读取的 `.ncm` 矩阵
- `UpdateMCMChapterInfo` — 用当前章节数据刷新角色提及矩阵中的章节信息，并保存有变化的文件。
- `MentionedCountMatrixMerger` — 把所有章节的角色提及矩阵合并成一张全局总表（以各组合总数覆盖），保存为 JSON。
- `SpineAtlasPreviewCapturer` — 对共用同一骨骼、使用不同图集资源的 Spine 模型切换图集、播放指定动画，并把预览逐张截图到文件夹。

### Pixiv 数据工具

- `Pixiv_EscapedTagDetector` — 扫描标签目录下的 illust、manga、novel 响应，检查作品标签是否缺少目录名中的目标标签，并提示可能含有转义标签的作品。
- `Pixiv_SearchResponseMerger` — 合并一组搜索响应并按顺序排列，序列化为 ProtoBuf 文件。
- `Pixiv_SearchResponseIntegrityCheck` — 检查每个标签目录的分页响应，记录空响应、错误、`lastPage` 变化、`total` 负增长以及最大页码与文件名不一致等问题，并可保存日志。
- `Pixiv_SearchResponseIntegrityCheck 1` — 附加的检查辅助预制体，实际挂载的是 `Pixiv_SearchResponseOutput`，把合并后的作品和小说逐条输出到 Console。
- `Pixiv_SearchResponseComparator` — 比较两份搜索响应，输出双方缺失的作品 ID 及对应日期范围。
