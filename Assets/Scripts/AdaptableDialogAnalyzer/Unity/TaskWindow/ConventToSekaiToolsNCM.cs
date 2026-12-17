using AdaptableDialogAnalyzer.DataStructures;
using AdaptableDialogAnalyzer.Games.ProjectSekai;
using SekaiTools.Count;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace AdaptableDialogAnalyzer.Unity
{
    public class ConventToSekaiToolsNCM : TaskWindow
    {
        [Header("Components")]
        public MentionedCountManagerLoader mcmLoader;
        [Header("Settings")]
        public string saveFolder;

        private void Start()
        {
            Process();
        }

        private NicknameCountMatrix_Scenario CreateNCMSCE(MentionedCountMatrix source, StoryType storyType)
        {
            if (source.Chapter is not Chapter_ProjectSekai_Scenario chapter)
            {
                Debug.LogError($"章节类型不一致，无法转换");
                return null;
            }

            NicknameCountMatrix_Scenario ncm = new(storyType, source.Chapter.ChapterTime);
            ncm.LoadDataFrom(source);
            ncm.scenarioSceneData = chapter.ScenarioSceneData;
            return ncm;
        }

        private NicknameCountMatrix_Ceremony CreateNCMCER(MentionedCountMatrix source, StoryType storyType)
        {
            if (source.Chapter is not Chapter_ProjectSekai_Ceremony chapter)
            {
                Debug.LogError($"章节类型不一致，无法转换");
                return null;
            }

            NicknameCountMatrix_Ceremony ncm = new(storyType, source.Chapter.ChapterTime);
            ncm.LoadDataFrom(source);
            ncm.masterOfCeremonyData = chapter.MasterOfCeremonyData;
            ncm.characterIdInTalkEvents  = chapter.characterIdInTalkEvents;
            return ncm;
        }

        private NicknameCountMatrix_ADA CreateNCMADA(MentionedCountMatrix source, StoryType storyType)
        {
            NicknameCountMatrix_ADA ncm = new(storyType, source.Chapter.ChapterTime);
            ncm.LoadDataFrom(source);
            ncm.talkSnippets = source.Chapter.TalkSnippets;
            return ncm;
        }

        private void Save(NicknameCountMatrix ncm, MentionedCountMatrix source)
        {
            if (ncm is NicknameCountMatrix_Scenario ncmsce)
            {
                string fileName = $"{source.Chapter.ChapterID}.ncmsce";
                string filePath = Path.Combine(saveFolder, fileName);
                string json = JsonUtility.ToJson(ncmsce);
                File.WriteAllText(filePath, json);
            }
            else if (ncm is NicknameCountMatrix_Ceremony ncmcer)
            {
                string fileName = $"{source.Chapter.ChapterID}.ncmcer";
                string filePath = Path.Combine(saveFolder, fileName);
                string json = JsonUtility.ToJson(ncmcer);
                File.WriteAllText(filePath, json);
            }
            else if (ncm is NicknameCountMatrix_ADA ncmada)
            {
                string fileName = $"{source.Chapter.ChapterID}.ncmada";
                string filePath = Path.Combine(saveFolder, fileName);
                string json = JsonUtility.ToJson(ncmada);
                File.WriteAllText(filePath, json);
            }
        }

        private void Process()
        {
            foreach (var countMatrix in mcmLoader.MentionedCountManager.mentionedCountMatrices)
            {
                NicknameCountMatrix result = null;
                switch (countMatrix.Chapter.ChapterType)
                {
                    case "乐队剧情":
                        result = CreateNCMSCE(countMatrix, StoryType.UnitStory);
                        break;
                    case "活动剧情":
                        result = CreateNCMSCE(countMatrix, StoryType.EventStory);
                        break;
                    case "卡片剧情":
                        result = CreateNCMSCE(countMatrix, StoryType.CardStory);
                        break;
                    case "地图对话":
                        result = CreateNCMSCE(countMatrix, StoryType.MapTalk);
                        break;
                    case "其他剧情":
                        result = CreateNCMSCE(countMatrix, StoryType.OtherStory);
                        break;
                    case "LIVE对话":
                        result = CreateNCMCER(countMatrix, StoryType.LiveTalk);
                        break;
                    case "MySekai对话":
                        result = CreateNCMADA(countMatrix, StoryType.MySekaiTalk);
                        break;
                    case "系统L2D":
                        result = CreateNCMADA(countMatrix, StoryType.SystemVoice);
                        break;
                }

                if (result != null)
                {
                    Save(result, countMatrix);
                }
            }

            Priority = 1;
            Progress = "完成";
        }
    }
}