using AdaptableDialogAnalyzer.DataStructures;
using AdaptableDialogAnalyzer.Games.ProjectSekai;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static AdaptableDialogAnalyzer.Games.ProjectSekai.ScenarioSnippet;
using static AdaptableDialogAnalyzer.Games.ProjectSekai.ScenarioSnippetSpecialEffect;

namespace AdaptableDialogAnalyzer.Unity
{
    public class ProjectSekai_MeetCounter : TaskWindow
    {
        [Serializable]
        public class MeetCounterResult
        {
            public ChapterInfo chapterInfo;
            public List<MeetCounterResultEntry> entries = new();

            public MeetCounterResult(Chapter chapter)
            {
                chapterInfo = new ChapterInfo(chapter);
            }

            public void Add(int characterAId, int characterBId)
            {
                if (characterAId == characterBId) return;
                MeetCounterResultEntry newEntry = new MeetCounterResultEntry(characterAId, characterBId);
                foreach (var entry in entries)
                {
                    if (entry.Equals(newEntry))
                    {
                        return;
                    }
                }
                entries.Add(newEntry);
            }
        }

        [Serializable]
        public class MeetCounterResultEntry
        {
            public int characterAId;
            public int characterBId;

            public MeetCounterResultEntry(int characterAId, int characterBId)
            {
                this.characterAId = characterAId;
                this.characterBId = characterBId;
            }

            public override bool Equals(object obj)
            {
                if (obj is MeetCounterResultEntry other)
                {
                    return characterAId == other.characterAId && characterBId == other.characterBId || characterAId == other.characterBId && characterBId == other.characterAId;
                }
                return false;
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(
                    Math.Min(characterAId, characterBId),
                    Math.Max(characterAId, characterBId)
                );
            }
        }

        [Header("Components")]
        public ChapterLoader chapterLoader;
        public ProjectSekai_MasterLoader masterLoader;
        [Header("Settings")]
        public string saveFolder;

        private List<MeetCounterResult> results = new List<MeetCounterResult>();

        private void Start()
        {
            Process();
        }

        private void Process()
        {
            foreach (var chapter in chapterLoader.Chapters)
            {
                if (chapter is Chapter_ProjectSekai_Scenario scenarioChapter)
                {
                    results.Add(CountChapter(scenarioChapter));
                }
            }

            Save();

            Priority = 1;
            Progress = "Íê³É";
        }

        private void Save()
        {
            foreach (var result in results)
            {
                string json = JsonUtility.ToJson(result, true);
                string savePath = Path.Combine(saveFolder, result.chapterInfo.chapterID + ".json");
                File.WriteAllText(savePath, json);
            }
        }

        private MeetCounterResult CountChapter(Chapter_ProjectSekai_Scenario scenarioChapter)
        {
            ScenarioSceneData scenarioSceneData = scenarioChapter.ScenarioSceneData;
            MeetCounterResult result = new(scenarioChapter);

            int characterAId = -1;
            int characterBId = -1;
            foreach (var snippet in scenarioSceneData.Snippets)
            {
                if (snippet.Action == ActionType.Talk && snippet.ReferenceIndex < scenarioSceneData.TalkData.Length)
                {
                    ScenarioSnippetTalk snippetTalk = scenarioSceneData.TalkData[snippet.ReferenceIndex];
                    characterAId = characterBId;
                    characterBId = ConstData.GetCharacterId_Scenario(snippetTalk, masterLoader);
                }
                else if (snippet.Action == ActionType.SpecialEffect && snippet.ReferenceIndex < scenarioSceneData.SpecialEffectData.Length)
                {
                    ScenarioSnippetSpecialEffect specialEffect = scenarioSceneData.SpecialEffectData[snippet.ReferenceIndex];
                    if (IsTransitionEffect(specialEffect))
                    {
                        characterAId = -1;
                        characterBId = -1;
                    }
                }

                if (characterAId > 0 && characterBId > 0 && characterAId != characterBId)
                {
                    result.Add(characterAId, characterBId);
                }
            }
            return result;
        }

        public bool IsTransitionEffect(ScenarioSnippetSpecialEffect effect)
        {
            switch (effect.EffectType)
            {
                case SpecialEffectType.BlackIn:
                case SpecialEffectType.BlackOut:
                case SpecialEffectType.WhiteIn:
                case SpecialEffectType.WhiteOut:
                case SpecialEffectType.ChangeBackground:
                case SpecialEffectType.FlashbackIn:
                case SpecialEffectType.FlashbackOut:
                case SpecialEffectType.SekaiIn:
                case SpecialEffectType.SekaiOut:
                    return true;
            }
            return false;
        }
    }
}