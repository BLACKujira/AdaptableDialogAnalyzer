using AdaptableDialogAnalyzer.DataStructures;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace AdaptableDialogAnalyzer.Unity
{
    // 好吧这是个垃圾，基本上没什么用
    public class MentionedDensityCounter : TaskWindow
    {
        [Serializable]
        public class MentionedDensityCountResult
        {
            public List<MentionedDensityCountResultEntry> entries = new();

            public MentionedDensityCountResult(List<MentionedDensityCountResultEntry> entries)
            {
                this.entries = entries;
            }
        }

        [Serializable]
        public class MentionedDensityCountResultEntry
        {
            public string chapterId;
            public int speakerId;
            public List<int> mentionedPersonIds = new();
            public string serif;

            public float Density => (float)mentionedPersonIds.Count / serif.Length;
        }

        [Header("Components")]
        public MentionedCountManagerLoader mentionedCountManagerLoader;
        [Header("Settings")]
        public int takeRange = 20;
        public int speakerIdMin;
        public int speakerIdMax;
        public int mentionedPersonIdMin;
        public int mentionedPersonIdMax;
        public int minMentionedPersonCount = 2;
        public int minSerifLength = 5;
        [Header("Save")]
        public string saveFile;

        private void Start()
        {
            Process();
        }

        private void Process()
        {
            List<MentionedDensityCountResultEntry> entries = new();

            MentionedCountManager mentionedCountManager = mentionedCountManagerLoader.MentionedCountManager;
            foreach (var mentionedCountMatrix in mentionedCountManager.mentionedCountMatrices)
            {
                BasicTalkSnippet[] talkSnippets = mentionedCountMatrix.Chapter.GetTalkSnippets();
                Dictionary<int, MentionedDensityCountResultEntry> rawEntry = new();
                foreach (var row in mentionedCountMatrix.mentionedCountRows)
                {
                    if (row == null || row.speakerId < speakerIdMin || row.speakerId > speakerIdMax) continue;
                    foreach (var grid in row.mentionedCountGrids)
                    {
                        if (grid == null || grid.Count <= 0 || grid.mentionedPersonId < mentionedPersonIdMin || grid.mentionedPersonId > mentionedPersonIdMax) continue;
                        foreach (var refIdx in grid.matchedIndexes)
                        {
                            if (!rawEntry.TryGetValue(refIdx, out var entry))
                            {
                                entry = new()
                                {
                                    chapterId = mentionedCountMatrix.chapterInfo.chapterID,
                                    speakerId = row.speakerId,
                                    serif = talkSnippets.First(s => s.refIdx == refIdx).content,
                                    mentionedPersonIds = new()
                                };
                                rawEntry.Add(refIdx, entry);
                            }

                            entry.mentionedPersonIds.Add(grid.mentionedPersonId);
                        }
                    }
                }
                entries.AddRange(rawEntry.Values);
            }

            List<MentionedDensityCountResultEntry> result = entries
                .Where(e => e.mentionedPersonIds.Count >= minMentionedPersonCount && e.serif.Length >= minSerifLength)
                .OrderByDescending(e => e.Density)
                .Take(takeRange)
                .ToList();

            MentionedDensityCountResult mentionedDensityCountResult = new(result);

            string json = JsonUtility.ToJson(mentionedDensityCountResult, true);
            File.WriteAllText(saveFile, json);

            Priority = 1;
            Progress = "完成";
        }
    }
}