using AdaptableDialogAnalyzer.DataStructures;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

namespace AdaptableDialogAnalyzer.Unity
{
    public class GenerateMentionedCountDiff : TaskWindow
    {
        [Header("Components")]
        public MentionedCountManagerLoader oldMCMLoader;
        public MentionedCountManagerLoader newMCMLoader;
        [Header("Settings")]
        public int speakerIdMin;
        public int speakerIdMax;
        public int mentionedPersonIdMin;
        public int mentionedPersonIdMax;
        public bool prettyPrint = true;
        [Header("Save")]
        public string saveFolder;

        private MentionedCountDiff mentionedCountDiff = new();

        /// <summary>
        /// 已编译的正则缓存，key：正则字符串
        /// </summary>
        readonly Dictionary<string, Regex> regexCache = new Dictionary<string, Regex>();

        /// <summary>
        /// 一条匹配记录，用于在旧/新统计之间做差集
        /// </summary>
        readonly struct MatchInfo
        {
            public readonly int speakerId;
            public readonly int mentionedPersonId;
            public readonly string chapterId;
            public readonly string serif;

            public MatchInfo(int speakerId, int mentionedPersonId, string chapterId, string serif)
            {
                this.speakerId = speakerId;
                this.mentionedPersonId = mentionedPersonId;
                this.chapterId = chapterId;
                this.serif = serif;
            }
        }

        private void Start()
        {
            Generate();
        }

        public void Generate()
        {
            if (oldMCMLoader == null || newMCMLoader == null)
            {
                Debug.LogError("未指定旧/新 MentionedCountManagerLoader");
                return;
            }

            if (string.IsNullOrEmpty(saveFolder))
            {
                Debug.LogError("未指定差异保存目录 saveFolder");
                return;
            }

            mentionedCountDiff = new MentionedCountDiff();

            MentionedCountManager oldManager = oldMCMLoader.MentionedCountManager;
            MentionedCountManager newManager = newMCMLoader.MentionedCountManager;

            // 1. 先比较每个「说话者 → 被提及者」的合计次数
            Progress = "正在比较提及次数...";
            GenerateCountChanges(oldManager, newManager);

            // 2. 再展开两边的匹配记录，按「章节 + 说话者 + 被提及者 + refIdx」做差集，
            //    这样可以知道具体是哪几句台词的匹配被新增或移除了。
            Progress = "正在比较匹配记录...";
            Dictionary<(string chapterId, int speakerId, int mentionedPersonId, int refIdx), MatchInfo> oldMatches =
                BuildMatchDictionary(oldManager, "旧");
            Dictionary<(string chapterId, int speakerId, int mentionedPersonId, int refIdx), MatchInfo> newMatches =
                BuildMatchDictionary(newManager, "新");

            foreach (var kvp in newMatches)
            {
                if (oldMatches.ContainsKey(kvp.Key)) continue;

                MatchInfo match = kvp.Value;
                mentionedCountDiff.AddAddedMatch(
                    match.speakerId,
                    match.mentionedPersonId,
                    match.chapterId,
                    match.serif,
                    FindMatchedRegex(match.speakerId, match.mentionedPersonId, match.serif));
            }

            foreach (var kvp in oldMatches)
            {
                if (newMatches.ContainsKey(kvp.Key)) continue;

                MatchInfo match = kvp.Value;
                mentionedCountDiff.AddRemovedMatch(
                    match.speakerId,
                    match.mentionedPersonId,
                    match.chapterId,
                    match.serif,
                    FindMatchedRegex(match.speakerId, match.mentionedPersonId, match.serif));
            }

            mentionedCountDiff.Sort();
            Save();

            Priority = 1;
            Progress = "完成";
            Debug.Log($"差异比较完成：次数变化 {mentionedCountDiff.countChanges.Count} 条，" +
                      $"新增匹配 {mentionedCountDiff.addedMatches.Count} 条，移除匹配 {mentionedCountDiff.removedMatches.Count} 条");
        }

        /// <summary>
        /// 比较每个角色组合的提及总次数
        /// </summary>
        void GenerateCountChanges(MentionedCountManager oldManager, MentionedCountManager newManager)
        {
            for (int speakerId = speakerIdMin; speakerId <= speakerIdMax; speakerId++)
            {
                for (int mentionedPersonId = mentionedPersonIdMin; mentionedPersonId <= mentionedPersonIdMax; mentionedPersonId++)
                {
                    CharacterMentionStats oldStats = oldManager[speakerId, mentionedPersonId];
                    CharacterMentionStats newStats = newManager[speakerId, mentionedPersonId];

                    if (oldStats.Total != newStats.Total)
                    {
                        mentionedCountDiff.AddCountChange(speakerId, mentionedPersonId, oldStats.Total, newStats.Total);
                    }
                }
            }
        }

        /// <summary>
        /// 把统计矩阵展开成以「章节 + 说话者 + 被提及者 + refIdx」为键的匹配字典。
        /// 矩阵里只保存 refIdx，所以这里通过 Chapter.TalkSnippets 还原台词文本。
        /// </summary>
        Dictionary<(string chapterId, int speakerId, int mentionedPersonId, int refIdx), MatchInfo> BuildMatchDictionary(
            MentionedCountManager manager, string label)
        {
            Dictionary<(string chapterId, int speakerId, int mentionedPersonId, int refIdx), MatchInfo> matchDictionary =
                new Dictionary<(string chapterId, int speakerId, int mentionedPersonId, int refIdx), MatchInfo>();

            // 同一章节未加载时只提示一次，避免刷屏
            HashSet<string> warnedChapterIds = new HashSet<string>();

            foreach (MentionedCountMatrix countMatrix in manager.mentionedCountMatrices)
            {
                if (countMatrix == null || countMatrix.chapterInfo == null) continue;

                string chapterId = countMatrix.chapterInfo.chapterID ?? string.Empty;
                Chapter chapter = countMatrix.TryGetChapter();

                Dictionary<int, BasicTalkSnippet> snippetDictionary = new Dictionary<int, BasicTalkSnippet>();
                if (chapter == null)
                {
                    if (warnedChapterIds.Add(chapterId))
                        Debug.LogWarning($"{label}统计中章节 {chapterId} 未加载，匹配的台词文本将为空");
                }
                else
                {
                    // refIdx 在同一章节中应当唯一，这里做一次容错，避免重复键异常
                    foreach (BasicTalkSnippet talkSnippet in chapter.TalkSnippets)
                    {
                        if (!snippetDictionary.ContainsKey(talkSnippet.RefIdx))
                            snippetDictionary.Add(talkSnippet.RefIdx, talkSnippet);
                    }
                }

                foreach (MentionedCountRow row in countMatrix.mentionedCountRows)
                {
                    if (row == null) continue;
                    if (row.speakerId < speakerIdMin || row.speakerId > speakerIdMax) continue;

                    foreach (MentionedCountGrid grid in row.mentionedCountGrids)
                    {
                        if (grid == null) continue;
                        if (grid.mentionedPersonId < mentionedPersonIdMin || grid.mentionedPersonId > mentionedPersonIdMax) continue;

                        foreach (int refIdx in grid.matchedIndexes)
                        {
                            var key = (chapterId, row.speakerId, grid.mentionedPersonId, refIdx);
                            if (matchDictionary.ContainsKey(key)) continue;

                            snippetDictionary.TryGetValue(refIdx, out BasicTalkSnippet snippet);
                            string serif = snippet?.Content ?? string.Empty;

                            matchDictionary.Add(key, new MatchInfo(
                                row.speakerId,
                                grid.mentionedPersonId,
                                chapterId,
                                serif));
                        }
                    }
                }
            }

            return matchDictionary;
        }

        /// <summary>
        /// 还原这句台词是被哪一个昵称正则匹配到的。
        /// 统计时的顺序是：先通用昵称，再角色专属昵称；多个正则同时匹配时取第一个。
        /// 找不到时返回空字符串（例如该昵称在重新统计之后被删除了）。
        /// </summary>
        string FindMatchedRegex(int speakerId, int mentionedPersonId, string serif)
        {
            if (string.IsNullOrEmpty(serif)) return string.Empty;

            NicknameDefinition nicknameDefinition = GlobalConfig.NicknameDefinition;

            string commonMatchedRegex = FindMatchedRegex(
                nicknameDefinition.CommonNicknameMapping.TryGetNicknameList(mentionedPersonId), serif);
            if (commonMatchedRegex != null) return commonMatchedRegex;

            NicknameMapping specificMapping = nicknameDefinition.GetSpecificNicknameMapping(speakerId);
            if (specificMapping == null) return string.Empty;

            string specificMatchedRegex = FindMatchedRegex(
                specificMapping.TryGetNicknameList(mentionedPersonId), serif);
            return specificMatchedRegex ?? string.Empty;
        }

        string FindMatchedRegex(NicknameList nicknameList, string serif)
        {
            if (nicknameList == null) return null;

            foreach (string pattern in nicknameList.nicknames)
            {
                if (string.IsNullOrEmpty(pattern)) continue;

                if (!regexCache.TryGetValue(pattern, out Regex regex))
                {
                    regex = new Regex(pattern);
                    regexCache.Add(pattern, regex);
                }

                if (regex.IsMatch(serif)) return pattern;
            }

            return null;
        }

        void Save()
        {
            Directory.CreateDirectory(saveFolder);

            string fileName = "diff.json";
            string filePath = Path.Combine(saveFolder, fileName);
            string json = JsonUtility.ToJson(mentionedCountDiff, prettyPrint);
            File.WriteAllText(filePath, json);
            Debug.Log($"已保存差异：{filePath}");
        }
    }
}
