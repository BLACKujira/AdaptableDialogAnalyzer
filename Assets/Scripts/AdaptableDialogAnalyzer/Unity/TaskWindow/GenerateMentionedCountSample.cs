using AdaptableDialogAnalyzer.DataStructures;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

namespace AdaptableDialogAnalyzer.Unity
{
    public class GenerateMentionedCountSample : TaskWindow
    {
        [Header("Components")]
        public MentionedCountManagerLoader mentionedCountManagerLoader;
        [Header("Settings")]
        public int speakerIdMin;
        public int speakerIdMax;
        public int mentionedPersonIdMin;
        public int mentionedPersonIdMax;
        public int samplePerSpeaker = 20;
        public bool prettyPrint = true;
        [Header("Save")]
        public string saveFolder;

        List<MentionedCountSample> samples;

        /// <summary>
        /// 已编译的正则缓存，key：正则字符串
        /// </summary>
        readonly Dictionary<string, Regex> regexCache = new Dictionary<string, Regex>();

        /// <summary>
        /// 一条候选采样，保存了从矩阵中还原出来的台词信息
        /// </summary>
        readonly struct SampleCandidate
        {
            public readonly string chapterId;
            public readonly int refIdx;
            public readonly string serif;

            public SampleCandidate(string chapterId, int refIdx, string serif)
            {
                this.chapterId = chapterId;
                this.refIdx = refIdx;
                this.serif = serif;
            }
        }

        private void Start()
        {
            Generate();
        }

        public void Generate()
        {
            if (mentionedCountManagerLoader == null)
            {
                Debug.LogError("未指定 MentionedCountManagerLoader");
                return;
            }

            if (string.IsNullOrEmpty(saveFolder))
            {
                Debug.LogError("未指定采样保存目录 saveFolder");
                return;
            }

            samples = new List<MentionedCountSample>();

            MentionedCountManager mentionedCountManager = mentionedCountManagerLoader.MentionedCountManager;
            List<MentionedCountMatrix> countMatrices = mentionedCountManager.mentionedCountMatrices
                .Where(m => m != null && m.chapterInfo != null)
                .OrderBy(m => m.chapterInfo.chapterID, StringComparer.Ordinal)
                .ToList();

            // 先把矩阵展开成「说话者 → 被提及者 → 台词列表」的索引，
            // 这样后面按角色采样时就不需要反复遍历整个三维矩阵了。
            Dictionary<(int speakerId, int mentionedPersonId), List<SampleCandidate>> candidateDictionary =
                BuildCandidateDictionary(countMatrices);

            Directory.CreateDirectory(saveFolder);

            int personCount = mentionedPersonIdMax - mentionedPersonIdMin + 1;
            if (personCount < 0) personCount = 0;
            int finishedPersonCount = 0;

            for (int mentionedPersonId = mentionedPersonIdMin; mentionedPersonId <= mentionedPersonIdMax; mentionedPersonId++)
            {
                Progress = $"正在生成角色 {mentionedPersonId} 的采样...";
                Priority = personCount == 0 ? 1 : (float)finishedPersonCount / personCount;

                if (!GlobalConfig.CharacterDefinition.HasDefinition(mentionedPersonId))
                {
                    Debug.LogWarning($"角色定义中不存在ID为 {mentionedPersonId} 的角色，已跳过");
                    finishedPersonCount++;
                    continue;
                }

                MentionedCountSample sample = new MentionedCountSample(mentionedPersonId);

                for (int speakerId = speakerIdMin; speakerId <= speakerIdMax; speakerId++)
                {
                    if (!GlobalConfig.CharacterDefinition.HasDefinition(speakerId)) continue;

                    if (!candidateDictionary.TryGetValue((speakerId, mentionedPersonId), out List<SampleCandidate> candidates))
                        continue;

                    // 每个说话者对该角色的提及最多取 samplePerSpeaker 条
                    List<SampleCandidate> sampledCandidates = SampleEvenly(candidates, samplePerSpeaker);

                    foreach (SampleCandidate candidate in sampledCandidates)
                    {
                        sample.entries.Add(new MentionedCountSampleEntry
                        {
                            speakerId = speakerId,
                            chapterId = candidate.chapterId,
                            serif = candidate.serif,
                            matchedRegex = FindMatchedRegex(speakerId, mentionedPersonId, candidate.serif)
                        });
                    }
                }

                samples.Add(sample);
                SaveSample(sample);

                finishedPersonCount++;
            }

            Priority = 1;
            Progress = "完成";
            Debug.Log($"共生成 {samples.Count} 个角色的采样，保存至 {saveFolder}");
        }

        /// <summary>
        /// 把「章节 → 说话者 → 被提及者 → 匹配到的台词索引」展开成以角色对为键的候选列表。
        /// 矩阵中只保存 refIdx，所以这里通过 Chapter.TalkSnippets 还原出台词文本。
        /// </summary>
        Dictionary<(int speakerId, int mentionedPersonId), List<SampleCandidate>> BuildCandidateDictionary(
            List<MentionedCountMatrix> countMatrices)
        {
            Dictionary<(int speakerId, int mentionedPersonId), List<SampleCandidate>> candidateDictionary =
                new Dictionary<(int speakerId, int mentionedPersonId), List<SampleCandidate>>();

            foreach (MentionedCountMatrix countMatrix in countMatrices)
            {
                Chapter chapter = countMatrix.TryGetChapter();
                if (chapter == null)
                {
                    Debug.LogWarning($"章节 {countMatrix.chapterInfo.chapterID} 未加载，已跳过其中的采样");
                    continue;
                }

                // refIdx 在同一章节中应当唯一，这里做一次容错，避免重复键异常
                Dictionary<int, BasicTalkSnippet> snippetDictionary = new Dictionary<int, BasicTalkSnippet>();
                foreach (BasicTalkSnippet talkSnippet in chapter.TalkSnippets)
                {
                    if (!snippetDictionary.ContainsKey(talkSnippet.RefIdx))
                        snippetDictionary.Add(talkSnippet.RefIdx, talkSnippet);
                }

                foreach (MentionedCountRow row in countMatrix.mentionedCountRows)
                {
                    if (row == null) continue;
                    if (row.speakerId < speakerIdMin || row.speakerId > speakerIdMax) continue;

                    foreach (MentionedCountGrid grid in row.mentionedCountGrids)
                    {
                        if (grid == null) continue;
                        if (grid.mentionedPersonId < mentionedPersonIdMin || grid.mentionedPersonId > mentionedPersonIdMax) continue;

                        (int speakerId, int mentionedPersonId) key = (row.speakerId, grid.mentionedPersonId);
                        if (!candidateDictionary.TryGetValue(key, out List<SampleCandidate> candidates))
                        {
                            candidates = new List<SampleCandidate>();
                            candidateDictionary.Add(key, candidates);
                        }

                        foreach (int refIdx in grid.matchedIndexes)
                        {
                            if (!snippetDictionary.TryGetValue(refIdx, out BasicTalkSnippet snippet)) continue;
                            candidates.Add(new SampleCandidate(countMatrix.chapterInfo.chapterID, refIdx, snippet.Content));
                        }
                    }
                }
            }

            // 按章节、台词顺序排序，让采样结果稳定且覆盖整个时间线
            foreach (List<SampleCandidate> candidates in candidateDictionary.Values)
            {
                candidates.Sort((a, b) =>
                {
                    int chapterCompare = string.CompareOrdinal(a.chapterId, b.chapterId);
                    return chapterCompare != 0 ? chapterCompare : a.refIdx.CompareTo(b.refIdx);
                });
            }

            return candidateDictionary;
        }

        /// <summary>
        /// 均匀采样：从列表中等间隔地取 sampleCount 条，保证样本分散在整个列表上。
        /// 候选数量不足时全部返回。
        /// </summary>
        static List<SampleCandidate> SampleEvenly(List<SampleCandidate> candidates, int sampleCount)
        {
            if (candidates == null || candidates.Count == 0 || sampleCount <= 0)
                return new List<SampleCandidate>();

            if (candidates.Count <= sampleCount)
                return new List<SampleCandidate>(candidates);

            List<SampleCandidate> result = new List<SampleCandidate>(sampleCount);
            double step = (double)candidates.Count / sampleCount;
            for (int i = 0; i < sampleCount; i++)
            {
                int index = Math.Min((int)(i * step), candidates.Count - 1);
                result.Add(candidates[index]);
            }
            return result;
        }

        /// <summary>
        /// 还原这句台词是被哪一个昵称正则匹配到的。
        /// 统计时的顺序是：先通用昵称，再角色专属昵称；多个正则同时匹配时取第一个。
        /// 找不到时返回空字符串（例如昵称定义在统计之后被修改过）。
        /// </summary>
        string FindMatchedRegex(int speakerId, int mentionedPersonId, string serif)
        {
            if (string.IsNullOrEmpty(serif)) return string.Empty;

            NicknameDefinition nicknameDefinition = GlobalConfig.NicknameDefinition;

            string commonMatchedRegex = FindMatchedRegex(nicknameDefinition.CommonNicknameMapping.TryGetNicknameList(mentionedPersonId), serif);
            if (commonMatchedRegex != null) return commonMatchedRegex;

            NicknameMapping specificMapping = nicknameDefinition.GetSpecificNicknameMapping(speakerId);
            if (specificMapping == null) return string.Empty;

            string specificMatchedRegex = FindMatchedRegex(specificMapping.TryGetNicknameList(mentionedPersonId), serif);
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

        void SaveSample(MentionedCountSample sample)
        {
            string fileName = $"{sample.mentionedPersonId:D3}.json";
            string filePath = Path.Combine(saveFolder, fileName);
            string json = JsonUtility.ToJson(sample, prettyPrint);
            File.WriteAllText(filePath, json);
            Debug.Log($"已保存角色 {sample.mentionedPersonName} 的采样：{filePath}（{sample.entries.Count} 条）");
        }
    }
}
