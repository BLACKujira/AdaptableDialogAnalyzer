using AdaptableDialogAnalyzer.Unity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

namespace AdaptableDialogAnalyzer.Games.ProjectSekai
{
    public class ChapterLoader_Folder_ProjectSekai : ChapterLoader
    {
        public string assetBundleFolder;
        public ProjectSekai_MasterLoader masterLoader;
        [Header("Settings")]
        public bool loadUnitStory = true;
        public bool loadEventStory = true;
        public bool loadCardStory = true;
        public bool loadMapTalk = true;
        public bool loadLiveTalk = true;
        public bool loadOtherStory = true;
        public bool loadMySekaiTalk = true;
        public bool loadSystemLive2D = true;

        private StoryPublishTimeGetter storyPublishTimeGetter = new();

        #region 获取剧情文件
        // 是否是.json（从SV上下载或使用AS提取）或.asset（从SV上下载）文件
        bool IsSampleFile(string filePath)
        {
            string extension = Path.GetExtension(filePath).ToLower();
            return extension.Equals(".json") || extension.Equals(".asset");
        }

        bool IsLUAFile(string filePath)
        {
            string extension = Path.GetExtension(filePath).ToLower();
            return extension.Equals(".lua") || extension.Equals(".asset");
        }

        public string[] GetUnitStoryFiles_Server(string folder_Sample)
        {
            string folderBase = $"{folder_Sample}/scenario/unitstory";
            string[] folders = Directory.GetDirectories(folderBase);
            string[] files = folders.SelectMany(folder => Directory.GetFiles(folder)).Where(IsSampleFile).ToArray();
            return files;
        }

        public string[] GetEventStoryFiles_Server(string folder_Sample)
        {
            string folderBase = $"{folder_Sample}/event_story";
            string[] folders = Directory.GetDirectories(folderBase);
            string[] files = folders.SelectMany(folder =>
            {
                string[] folderSubs = new string[]
                {
                    Path.Combine(folder, "scenario"),
                    Path.Combine(folder, "scenario_rip")
                };
                foreach (var folderSub in folderSubs)
                {
                    if (Directory.Exists(folderSub))
                        return Directory.GetFiles(folderSub);
                }
                return new string[0];
            }).Where(IsSampleFile).ToArray();
            return files;
        }

        public string[] GetCardStoryFiles_Server(string folder_Sample)
        {
            string folderBase = $"{folder_Sample}/character/member";
            string[] folders = Directory.GetDirectories(folderBase);
            string[] files = folders.SelectMany(folder => Directory.GetFiles(folder)).Where(IsSampleFile).ToArray();
            return files;
        }

        public string[] GetMapTalkFiles_Server(string folder_Sample)
        {
            string folderBase = $"{folder_Sample}/scenario/actionset";
            string[] folders = Directory.GetDirectories(folderBase);
            string[] files = folders.SelectMany(folder => Directory.GetFiles(folder)).Where(IsSampleFile).ToArray();
            return files;
        }

        public string[] GetLiveTalkFiles_Server(string folder_Sample)
        {
            string folderBase = $"{folder_Sample}/virtual_live/mc/scenario";
            string[] folders = Directory.GetDirectories(folderBase);
            string[] files = folders.SelectMany(folder => Directory.GetFiles(folder)).Where(IsSampleFile).ToArray();
            return files;
        }

        public string[] GetOtherStoryFiles_Server(string folder_Sample)
        {
            List<string> files = new List<string>();
            for (int i = 1; i < 27; i++)
            {
                files.Add($"{folder_Sample}/scenario/profile_rip/self_{(Character)i}.json");
            }

            string folderBase = $"{folder_Sample}/scenario/special";
            string[] folders = Directory.GetDirectories(folderBase);
            IEnumerable<string> spStories = folders.SelectMany(folder => Directory.GetFiles(folder)).Where(IsSampleFile);

            files.AddRange(spStories);
            return files.ToArray();
        }

        public string[] GetMySekaiTalk_Server(string folder_Sample)
        {
            string folder = $"{folder_Sample}/mysekai/talk/scenario/talk";
            string[] files = Directory.GetFiles(folder).Where(IsLUAFile).ToArray();
            return files;
        }
        #endregion

        public List<Chapter> LoadChapter_Scenario(string[] files, string type)
        {
            List<Chapter> chapters = new List<Chapter>();
            foreach (string file in files)
            {
                Chapter chapter = Chapter_ProjectSekai_Scenario.LoadText(File.ReadAllText(file), masterLoader);
                chapter.ChapterID = Path.GetFileNameWithoutExtension(file);
                chapter.ChapterType = type;
                chapter.ChapterTitle = TryGetChapterName(chapter.ChapterID, chapter.ChapterType);
                chapter.ChapterTime = TryGetChapterTime(chapter.ChapterID, chapter.ChapterType);
                chapters.Add(chapter);
            }
            return chapters;
        }

        public List<Chapter> LoadChapter_Ceremony(string[] files, string type)
        {
            List<Chapter> chapters = new List<Chapter>();
            foreach (string file in files)
            {
                Chapter chapter = Chapter_ProjectSekai_Ceremony.LoadText(File.ReadAllText(file), masterLoader.Character3Ds);
                chapter.ChapterID = Path.GetFileNameWithoutExtension(file);
                chapter.ChapterType = type;
                chapters.Add(chapter);
            }
            return chapters;
        }

        public List<Chapter> LoadChapter_MySekaiTalk(string[] files, string type)
        {
            List<Chapter> chapters = new List<Chapter>();
            foreach (string file in files)
            {
                Chapter chapter = Chapter_ProjectSekai_MySekaiTalk.LoadText(file);
                chapter.ChapterID = Path.GetFileNameWithoutExtension(file);
                chapter.ChapterType = type;
                chapters.Add(chapter);
            }
            return chapters;
        }

        public List<Chapter> LoadChapter_SystemLive2D(string type)
        {
            List<Chapter> chapters = new List<Chapter>();
            Chapter chapter = Chapter_ProjectSekai_SystemLive2D.Load(masterLoader);
            chapter.ChapterID = "SystemLive2D";
            chapter.ChapterType = type;
            chapters.Add(chapter);
            return chapters;
        }

        public override Chapter[] InitializeChapters()
        {
            storyPublishTimeGetter.Init(masterLoader);
            List<Chapter> chapters = new List<Chapter>();
            if (loadUnitStory) chapters.AddRange(LoadChapter_Scenario(GetUnitStoryFiles_Server(assetBundleFolder), "乐队剧情"));
            if (loadEventStory) chapters.AddRange(LoadChapter_Scenario(GetEventStoryFiles_Server(assetBundleFolder), "活动剧情"));
            if (loadCardStory) chapters.AddRange(LoadChapter_Scenario(GetCardStoryFiles_Server(assetBundleFolder), "卡片剧情"));
            if (loadMapTalk) chapters.AddRange(LoadChapter_Scenario(GetMapTalkFiles_Server(assetBundleFolder), "地图对话"));
            if (loadLiveTalk) chapters.AddRange(LoadChapter_Ceremony(GetLiveTalkFiles_Server(assetBundleFolder), "LIVE对话"));
            if (loadOtherStory) chapters.AddRange(LoadChapter_Scenario(GetOtherStoryFiles_Server(assetBundleFolder), "其他剧情"));
            if (loadMySekaiTalk) chapters.AddRange(LoadChapter_MySekaiTalk(GetMySekaiTalk_Server(assetBundleFolder), "MySekai对话"));
            if (loadSystemLive2D) chapters.AddRange(LoadChapter_SystemLive2D("系统L2D"));
            return chapters.ToArray();
        }

        public string TryGetChapterName(string chapterID, string chapterType)
        {
            if (masterLoader == null) return chapterID;

            switch (chapterType)
            {
                case "活动剧情":
                    {
                        EventStoryEpisode episode = FindEventStoryEpisode(chapterID);
                        if (episode != null)
                        {
                            MasterEventStory eventStory = masterLoader.EventStories
                                .FirstOrDefault(story => story.id == episode.eventStoryId);

                            if (eventStory != null)
                                return $"Event {eventStory.eventId} Episode {episode.episodeNo}";
                        }

                        // 数据表里找不到时，从 event_219_01 这种命名里硬拆
                        Match match = Regex.Match(chapterID, @"^event_(\d+)_(\d+)$");
                        if (match.Success)
                            return $"Event {int.Parse(match.Groups[1].Value)} Episode {int.Parse(match.Groups[2].Value)}";

                        return chapterID;
                    }
                case "乐队剧情":
                    {
                        foreach (MasterUnitStory unitStory in masterLoader.UnitStories)
                        {
                            foreach (MasterUnitStoryChapter unitStoryChapter in unitStory.chapters)
                            {
                                MasterUnitStoryEpisode episode = unitStoryChapter.episodes
                                    .FirstOrDefault(candidate => candidate.scenarioId == chapterID);

                                if (episode != null)
                                    return $"Unit {unitStory.unit} Chapter {unitStoryChapter.chapterNo} Episode {episode.episodeNo}";
                            }
                        }

                        return chapterID;
                    }
                case "卡片剧情":
                    return TryGetCardStoryName(chapterID) ?? chapterID;
                default:
                    // 地图对话 / 其他剧情 / LIVE对话 不处理，保持原样
                    return chapterID;
            }
        }

        public long TryGetChapterTime(string chapterID, string chapterType)
        {
            if (masterLoader == null) return 0;

            switch (chapterType)
            {
                case "活动剧情":
                    {
                        EventStoryEpisode episode = FindEventStoryEpisode(chapterID);
                        if (episode == null) return 0;

                        MasterEventStory eventStory = masterLoader.EventStories
                            .FirstOrDefault(story => story.id == episode.eventStoryId);
                        if (eventStory == null) return 0;

                        MasterEvent masterEvent = masterLoader.Events
                            .FirstOrDefault(candidate => candidate.id == eventStory.eventId);
                        return masterEvent == null ? 0 : masterEvent.startAt;
                    }
                case "卡片剧情":
                    {
                        MasterCard card = FindCardByScenarioId(chapterID);
                        return card == null ? 0 : card.releaseAt;
                    }
                default:
                    // 乐队剧情没有发布时间，其他类型也不参与排序，统一当作最早
                    return 0;
            }
        }

        EventStoryEpisode FindEventStoryEpisode(string chapterID)
        {
            return masterLoader.EventStories
                .SelectMany(story => story.eventStoryEpisodes)
                .FirstOrDefault(episode => episode.scenarioId == chapterID);
        }

        MasterCard FindCardByScenarioId(string chapterID)
        {
            MasterCardEpisode episode = masterLoader.CardEpisodes
                .FirstOrDefault(candidate => candidate.scenarioId == chapterID);
            if (episode == null) return null;

            return masterLoader.Cards.FirstOrDefault(card => card.id == episode.cardId);
        }

        string TryGetCardStoryName(string chapterID)
        {
            MasterCard card = FindCardByScenarioId(chapterID);
            if (card == null) return null;

            string baseName = $"Character {card.characterId} Card {card.id}";

            MasterEventCard eventCard = masterLoader.EventCards
                .FirstOrDefault(candidate => candidate.cardId == card.id);
            if (eventCard != null)
                return $"{baseName} Event {eventCard.eventId}";

            MasterCardSupply supply = masterLoader.CardSupplies
                .FirstOrDefault(candidate => candidate.id == card.cardSupplyId);
            if (supply != null && supply.IsBirthday)
                return $"{baseName} Birthday";

            return baseName;
        }
    }
}
