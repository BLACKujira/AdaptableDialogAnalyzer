using System.Collections.Generic;

namespace AdaptableDialogAnalyzer.Games.BanGDream
{
    public class ChapterTitleGetter
    {
        SuiteMasterGetResponse suiteMasterGetResponse;

        Dictionary<string, string> chapterTypeTable_jp = new Dictionary<string, string>()
        {
            {ChapterLoader_Folder_BanGDream_Scenario.TYPE_MAINSTORY, "メインストーリー"},
            {ChapterLoader_Folder_BanGDream_Scenario.TYPE_BANDSTORY, "バンドストーリー"},
            {ChapterLoader_Folder_BanGDream_Scenario.TYPE_EVENTSTORY, "イベントストーリー"},
            {ChapterLoader_Folder_BanGDream_Scenario.TYPE_AREATALK, "エリア会話"},
            {ChapterLoader_Folder_BanGDream_Scenario.TYPE_CARDSTORY, "カードストーリー"},
            {ChapterLoader_Folder_BanGDream_Scenario.TYPE_AFTERLIVE, "LIVE後の会話"},
            {ChapterLoader_Folder_BanGDream_Scenario.TYPE_BIRTHDAYSTORY, "誕生日ストーリー"},
            {ChapterLoader_Folder_BanGDream_Scenario.TYPE_BACKSTAGETALK, "ラウンジ会話"},
            {ChapterLoader_Folder_BanGDream_Scenario.TYPE_OTHERSTORY, "その他のストーリー"}
        };

        Dictionary<string, string> chapterTypeTable_en = new Dictionary<string, string>()
        {
            {ChapterLoader_Folder_BanGDream_Scenario.TYPE_MAINSTORY, "Main Story"},
            {ChapterLoader_Folder_BanGDream_Scenario.TYPE_BANDSTORY, "Band Story"},
            {ChapterLoader_Folder_BanGDream_Scenario.TYPE_EVENTSTORY, "Event Story"},
            {ChapterLoader_Folder_BanGDream_Scenario.TYPE_AREATALK, "Area Talk"},
            {ChapterLoader_Folder_BanGDream_Scenario.TYPE_CARDSTORY, "Card Story"},
            {ChapterLoader_Folder_BanGDream_Scenario.TYPE_AFTERLIVE, "Live End Talk"},
            {ChapterLoader_Folder_BanGDream_Scenario.TYPE_BIRTHDAYSTORY, "Birthday Story"},
            {ChapterLoader_Folder_BanGDream_Scenario.TYPE_BACKSTAGETALK, "Backstage Talk"},
            {ChapterLoader_Folder_BanGDream_Scenario.TYPE_OTHERSTORY, "Other Story"}
        };

        public ChapterTitleGetter(SuiteMasterGetResponse suiteMasterGetResponse)
        {
            this.suiteMasterGetResponse = suiteMasterGetResponse;
        }

        public string GetChapterTitle(string chapterType, string chapterId, Language language = Language.zhs)
        {
            switch (chapterType)
            {
                case ChapterLoader_Folder_BanGDream_Scenario.TYPE_CARDSTORY: return GetChapterTitle_Card(chapterId, language);
                default:
                    return chapterId;
            }
        }

        public string GetChapterType(string chapterType, Language language = Language.zhs)
        {
            switch(language)
            {
                case Language.jp: return chapterTypeTable_jp[chapterType];
                case Language.en: return chapterTypeTable_en[chapterType];
                default: return chapterType;
            }
        }

        string GetChapterTitle_Card(string chapterId, Language language)
        {
            foreach (var masterCharacterSituation in suiteMasterGetResponse.MasterCharacterSituationMap.Entries)
            {
                if (masterCharacterSituation.Value == null || masterCharacterSituation.Value.Episodes == null) continue;
                foreach (var masterEpisode in masterCharacterSituation.Value.Episodes.Entries)
                {
                    if (chapterId.Equals($"Scenario{masterEpisode.ScenarioId}"))
                    {
                        return GetChapterTitle_Card_I18n(masterCharacterSituation, masterEpisode, language);
                    }
                }
            }
            return chapterId;
        }

        string GetChapterTitle_Card_I18n(KeyValuePair<uint, MasterCharacterSituation> masterCharacterSituation, MasterEpisode masterEpisode, Language language)
        {
            string episodeType = masterEpisode.EpisodeType.Equals("standard") ? "前篇" : "后篇";

            switch (language)
            {
                case Language.jp:
                    // 日语标题
                    return $"{masterEpisode.Title}（カード {masterCharacterSituation.Value.Prefix} {episodeType}ストーリー）";

                case Language.en:
                    // 英文标题
                    episodeType = masterEpisode.EpisodeType.Equals("standard") ? "Part 1" : "Part 2";
                    return $"{masterEpisode.Title} (Card {masterCharacterSituation.Value.Prefix} {episodeType} Story)";

                default:
                    // 默认语言（可以根据需要调整）
                    return $"{masterEpisode.Title} (卡片 {masterCharacterSituation.Value.Prefix} {episodeType}剧情)";
            }
        }
    }
}