using AdaptableDialogAnalyzer.Games.ProjectSekai;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static AdaptableDialogAnalyzer.Unity.ProjectSekai_MeetCounter;

namespace AdaptableDialogAnalyzer.Unity
{
    public class ProjectSekai_CoAppearedCounter : TaskWindow
    {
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

            HashSet<int> appearCharacters = new();
            foreach (var character in scenarioSceneData.AppearCharacters)
            {
                int characterId = ConstData.GetCharacterIdFromCharacter2dId(character.Character2dId, masterLoader);
                appearCharacters.Add(characterId);
            }

            foreach (int characterA in appearCharacters)
            {
                foreach (int characterB in appearCharacters)
                {
                    if (characterA >= characterB) continue;

                    result.Add(characterA, characterB);
                }
            }

            return result;
        }
    }
}