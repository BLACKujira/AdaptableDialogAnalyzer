using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace AdaptableDialogAnalyzer.Games.ProjectSekai
{
    /// <summary>
    /// 计算剧情在时间轴上的位置。
    /// 优先使用 Master 数据能直接确定的时间；无法直接确定的剧情只回溯到
    /// 最近一个已知时间节点作为下限，不做插值。
    /// </summary>
    public class StoryPublishTimeGetter
    {
        /// <summary>游戏开始运营的时间，2020-09-30 00:00 JST。</summary>
        public const long GamePublishedAt = 1601391600000;

        /// <summary>MySekai 上线时间，2023-06-21 00:00 JST。仅在数据表缺失时兜底。</summary>
        private const long MySekaiPublishedAtFallback = 1687273200000;

        private static readonly Regex EventStoryIDRegex = new(@"^event_(\d+)_\d+$");

        private ProjectSekai_MasterLoader masterLoader;

        private Dictionary<int, MasterEvent> eventsById;
        private Dictionary<string, long> eventStoryTimeByScenarioId;
        private Dictionary<int, long> eventStoryTimeByEpisodeId;

        private Dictionary<int, MasterCard> cardsById;
        private Dictionary<string, MasterCardEpisode> cardEpisodesByScenarioId;
        private Dictionary<int, MasterEventCard> eventCardsByCardId;

        private Dictionary<string, MasterActionSet> actionSetsByScenarioId;
        private Dictionary<int, MasterReleaseCondition> releaseConditionsById;
        private Dictionary<int, MasterSpecialSeason> specialSeasonsById;
        private List<(int actionSetId, long time)> actionSetAnchors;

        private Dictionary<string, long> liveTalkTimeBySetlist;
        private Dictionary<string, long> otherStoryTimeByScenarioId;

        private Dictionary<string, MasterMySekaiCharacterTalk> mySekaiTalksByLua;
        private Dictionary<int, long> mySekaiExactTimeByTalkId;
        private Dictionary<int, long> mySekaiTermStartById;
        private List<(int talkId, long time)> mySekaiAnchors;
        private long mySekaiDefaultTime;

        private long? systemLive2DTime;

        public void Init(ProjectSekai_MasterLoader masterLoader)
        {
            this.masterLoader = masterLoader;

            eventsById = null;
            eventStoryTimeByScenarioId = null;
            eventStoryTimeByEpisodeId = null;

            cardsById = null;
            cardEpisodesByScenarioId = null;
            eventCardsByCardId = null;

            actionSetsByScenarioId = null;
            releaseConditionsById = null;
            specialSeasonsById = null;
            actionSetAnchors = null;

            liveTalkTimeBySetlist = null;
            otherStoryTimeByScenarioId = null;

            mySekaiTalksByLua = null;
            mySekaiExactTimeByTalkId = null;
            mySekaiTermStartById = null;
            mySekaiAnchors = null;
            mySekaiDefaultTime = 0;

            systemLive2DTime = null;
        }

        public long GetStoryPublishTime(string chapterID, string chapterType)
        {
            if (masterLoader == null) return 0;

            switch (chapterType)
            {
                case "乐队剧情":
                    // 乐队剧情没有逐篇的发布时间，只能确定不早于游戏上线。
                    return GamePublishedAt;
                case "活动剧情":
                    return GetEventStoryTime(chapterID);
                case "卡片剧情":
                    return GetCardStoryTime(chapterID);
                case "地图对话":
                    return GetMapTalkTime(chapterID);
                case "LIVE对话":
                    return GetLiveTalkTime(chapterID);
                case "其他剧情":
                    return GetOtherStoryTime(chapterID);
                case "MySekai对话":
                    return GetMySekaiTalkTime(chapterID);
                case "系统L2D":
                    return GetSystemLive2DTime();
                default:
                    return GamePublishedAt;
            }
        }

        #region 活动 / 卡片

        private void EnsureEventLookups()
        {
            if (eventsById != null) return;

            eventsById = new Dictionary<int, MasterEvent>();
            foreach (MasterEvent masterEvent in masterLoader.Events)
            {
                if (masterEvent != null) eventsById[masterEvent.id] = masterEvent;
            }

            eventStoryTimeByScenarioId = new Dictionary<string, long>();
            eventStoryTimeByEpisodeId = new Dictionary<int, long>();

            foreach (MasterEventStory story in masterLoader.EventStories)
            {
                if (story == null || !eventsById.TryGetValue(story.eventId, out MasterEvent masterEvent))
                    continue;

                if (story.eventStoryEpisodes == null) continue;

                foreach (EventStoryEpisode episode in story.eventStoryEpisodes)
                {
                    if (episode == null) continue;

                    eventStoryTimeByEpisodeId[episode.id] = masterEvent.startAt;

                    if (!string.IsNullOrEmpty(episode.scenarioId))
                        eventStoryTimeByScenarioId[episode.scenarioId] = masterEvent.startAt;
                }
            }
        }

        private long GetEventStoryTime(string chapterID)
        {
            if (string.IsNullOrEmpty(chapterID)) return GamePublishedAt;

            EnsureEventLookups();

            if (eventStoryTimeByScenarioId.TryGetValue(chapterID, out long time))
                return time;

            // Master 中找不到时，从 event_{id}_{chapter} 的命名解析活动 ID。
            Match match = EventStoryIDRegex.Match(chapterID);
            if (match.Success &&
                int.TryParse(match.Groups[1].Value, out int eventId) &&
                eventsById.TryGetValue(eventId, out MasterEvent masterEvent))
            {
                return masterEvent.startAt;
            }

            return GamePublishedAt;
        }

        private void EnsureCardLookups()
        {
            if (cardsById != null) return;

            EnsureEventLookups();

            cardsById = new Dictionary<int, MasterCard>();
            foreach (MasterCard card in masterLoader.Cards)
            {
                if (card != null) cardsById[card.id] = card;
            }

            eventCardsByCardId = new Dictionary<int, MasterEventCard>();
            foreach (MasterEventCard eventCard in masterLoader.EventCards)
            {
                if (eventCard != null && !eventCardsByCardId.ContainsKey(eventCard.cardId))
                    eventCardsByCardId[eventCard.cardId] = eventCard;
            }

            cardEpisodesByScenarioId = new Dictionary<string, MasterCardEpisode>();
            foreach (MasterCardEpisode episode in masterLoader.CardEpisodes)
            {
                if (episode == null || string.IsNullOrEmpty(episode.scenarioId)) continue;

                cardEpisodesByScenarioId[episode.scenarioId] = episode;
            }
        }

        private long GetCardStoryTime(string chapterID)
        {
            if (string.IsNullOrEmpty(chapterID)) return GamePublishedAt;

            EnsureCardLookups();

            if (!cardEpisodesByScenarioId.TryGetValue(chapterID, out MasterCardEpisode episode))
                return GamePublishedAt;

            if (!cardsById.TryGetValue(episode.cardId, out MasterCard card))
                return GamePublishedAt;

            // 活动卡在所属活动开始时就已出现。
            if (eventCardsByCardId.TryGetValue(card.id, out MasterEventCard eventCard) &&
                eventsById.TryGetValue(eventCard.eventId, out MasterEvent masterEvent))
            {
                return masterEvent.startAt;
            }

            return Math.Max(card.releaseAt, GamePublishedAt);
        }

        #endregion

        #region 地图对话

        private void EnsureMapTalkLookups()
        {
            if (actionSetsByScenarioId != null) return;

            EnsureEventLookups();

            actionSetsByScenarioId = new Dictionary<string, MasterActionSet>();
            releaseConditionsById = new Dictionary<int, MasterReleaseCondition>();
            specialSeasonsById = new Dictionary<int, MasterSpecialSeason>();

            MasterReleaseCondition[] releaseConditions = masterLoader.ReleaseConditions;
            if (releaseConditions != null)
            {
                foreach (MasterReleaseCondition releaseCondition in releaseConditions)
                {
                    if (releaseCondition != null) releaseConditionsById[releaseCondition.id] = releaseCondition;
                }
            }

            MasterSpecialSeason[] specialSeasons = masterLoader.SpecialSeasons;
            if (specialSeasons != null)
            {
                foreach (MasterSpecialSeason specialSeason in specialSeasons)
                {
                    if (specialSeason != null) specialSeasonsById[specialSeason.id] = specialSeason;
                }
            }

            actionSetAnchors = new List<(int actionSetId, long time)>();
            MasterActionSet[] actionSets = masterLoader.ActionSets;

            if (actionSets == null) return;

            foreach (MasterActionSet actionSet in actionSets.OrderBy(set => set.id))
            {
                if (actionSet == null) continue;

                if (!string.IsNullOrEmpty(actionSet.scenarioId))
                    actionSetsByScenarioId[actionSet.scenarioId] = actionSet;

                // 只有能直接确定时间的 actionSet 才作为回溯锚点。
                if (TryGetDirectMapTalkTime(actionSet, out long time))
                    actionSetAnchors.Add((actionSet.id, time));
            }
        }

        private bool TryGetDirectMapTalkTime(MasterActionSet actionSet, out long time)
        {
            time = 0;

            // 特殊赛季（愚人节等）使用赛季本身的开始时间，不再硬编码。
            if (actionSet.specialSeasonId != 0 &&
                specialSeasonsById.TryGetValue(actionSet.specialSeasonId, out MasterSpecialSeason specialSeason) &&
                specialSeason.startAt > 0)
            {
                time = specialSeason.startAt;
                return true;
            }

            // 由活动剧情解锁的地图对话，时间不早于对应活动开始。
            if (actionSet.releaseConditionId != 0 &&
                releaseConditionsById.TryGetValue(actionSet.releaseConditionId, out MasterReleaseCondition releaseCondition) &&
                releaseCondition.releaseConditionType == "event_story" &&
                eventStoryTimeByEpisodeId.TryGetValue(releaseCondition.releaseConditionTypeId, out long eventTime))
            {
                time = eventTime;
                return true;
            }

            // 新数据的 archivePublishedAt 可以直接使用；旧数据的占位值早于游戏上线。
            if (actionSet.archivePublishedAt >= GamePublishedAt)
            {
                time = actionSet.archivePublishedAt;
                return true;
            }

            return false;
        }

        private long GetMapTalkTime(string chapterID)
        {
            if (string.IsNullOrEmpty(chapterID)) return GamePublishedAt;

            EnsureMapTalkLookups();

            if (!actionSetsByScenarioId.TryGetValue(chapterID, out MasterActionSet actionSet))
                return GamePublishedAt;

            if (TryGetDirectMapTalkTime(actionSet, out long time))
                return time;

            // 无法直接确定时，回溯 actionSet.id 之前最近的已知节点作为下限。
            long lowerBound = GamePublishedAt;
            foreach ((int actionSetId, long anchorTime) in actionSetAnchors)
            {
                if (actionSetId >= actionSet.id) break;
                lowerBound = anchorTime;
            }

            return lowerBound;
        }

        #endregion

        #region LIVE 对话 / 其他剧情

        private void EnsureLiveTalkLookups()
        {
            if (liveTalkTimeBySetlist != null) return;

            liveTalkTimeBySetlist = new Dictionary<string, long>();
            MasterVirtualLive[] virtualLives = masterLoader.VirtualLives;

            if (virtualLives == null) return;

            foreach (MasterVirtualLive virtualLive in virtualLives)
            {
                if (virtualLive == null || virtualLive.virtualLiveSetlists == null) continue;

                foreach (MasterVirtualLiveSetlist setlist in virtualLive.virtualLiveSetlists)
                {
                    if (setlist == null || string.IsNullOrEmpty(setlist.assetbundleName)) continue;

                    liveTalkTimeBySetlist[setlist.assetbundleName] = virtualLive.startAt;
                }
            }
        }

        private long GetLiveTalkTime(string chapterID)
        {
            if (string.IsNullOrEmpty(chapterID)) return GamePublishedAt;

            EnsureLiveTalkLookups();

            if (!liveTalkTimeBySetlist.TryGetValue(chapterID, out long time))
                return GamePublishedAt;

            return Math.Max(time, GamePublishedAt);
        }

        private void EnsureOtherStoryLookups()
        {
            if (otherStoryTimeByScenarioId != null) return;

            otherStoryTimeByScenarioId = new Dictionary<string, long>();
            MasterSpecialStory[] specialStories = masterLoader.SpecialStories;

            if (specialStories == null) return;

            foreach (MasterSpecialStory specialStory in specialStories)
            {
                if (specialStory == null || specialStory.episodes == null) continue;

                long time = Math.Max(specialStory.startAt, GamePublishedAt);

                foreach (MasterSpecialStoryEpisode episode in specialStory.episodes)
                {
                    if (episode == null || string.IsNullOrEmpty(episode.scenarioId)) continue;

                    otherStoryTimeByScenarioId[episode.scenarioId] = time;
                }
            }
        }

        private long GetOtherStoryTime(string chapterID)
        {
            if (string.IsNullOrEmpty(chapterID)) return GamePublishedAt;

            EnsureOtherStoryLookups();

            return otherStoryTimeByScenarioId.TryGetValue(chapterID, out long time)
                ? time
                : GamePublishedAt;
        }

        #endregion

        #region MySekai 对话

        private void EnsureMySekaiLookups()
        {
            if (mySekaiTalksByLua != null) return;

            EnsureEventLookups();

            mySekaiTalksByLua = new Dictionary<string, MasterMySekaiCharacterTalk>();
            mySekaiExactTimeByTalkId = new Dictionary<int, long>();
            mySekaiTermStartById = new Dictionary<int, long>();
            mySekaiAnchors = new List<(int talkId, long time)>();
            mySekaiDefaultTime = MySekaiPublishedAtFallback;

            MasterMySekaiCharacterTalkTerm[] talkTerms = masterLoader.MySekaiCharacterTalkTerms;
            if (talkTerms != null)
            {
                foreach (MasterMySekaiCharacterTalkTerm term in talkTerms)
                {
                    if (term == null || term.startAt <= 0) continue;
                    mySekaiTermStartById[term.id] = term.startAt;
                }

                if (mySekaiTermStartById.Count > 0)
                    mySekaiDefaultTime = mySekaiTermStartById.Values.Min();
            }

            Dictionary<int, MasterMySekaiCharacterTalkCondition> conditionsById =
                new Dictionary<int, MasterMySekaiCharacterTalkCondition>();
            MasterMySekaiCharacterTalkCondition[] conditions = masterLoader.MySekaiCharacterTalkConditions;
            if (conditions != null)
            {
                foreach (MasterMySekaiCharacterTalkCondition condition in conditions)
                {
                    if (condition != null) conditionsById[condition.id] = condition;
                }
            }

            Dictionary<int, List<int>> conditionIdsByGroupId = new Dictionary<int, List<int>>();
            MasterMySekaiCharacterTalkConditionGroup[] conditionGroups = masterLoader.MySekaiCharacterTalkConditionGroups;
            if (conditionGroups != null)
            {
                foreach (MasterMySekaiCharacterTalkConditionGroup group in conditionGroups)
                {
                    if (group == null) continue;

                    if (!conditionIdsByGroupId.TryGetValue(group.groupId, out List<int> conditionIds))
                    {
                        conditionIds = new List<int>();
                        conditionIdsByGroupId[group.groupId] = conditionIds;
                    }

                    conditionIds.Add(group.mysekaiCharacterTalkConditionId);
                }
            }

            MasterMySekaiCharacterTalk[] talks = masterLoader.MySekaiCharacterTalks;
            if (talks == null) return;

            foreach (MasterMySekaiCharacterTalk talk in talks.OrderBy(t => t.id))
            {
                if (talk == null || string.IsNullOrEmpty(talk.lua)) continue;

                mySekaiTalksByLua[talk.lua] = talk;

                // 只有 “读完活动剧情后解锁” 的对话能直接获得一个明确的时间锚点。
                if (TryGetDirectMySekaiTalkTime(talk, conditionIdsByGroupId, conditionsById, out long time))
                {
                    mySekaiExactTimeByTalkId[talk.id] = time;
                    mySekaiAnchors.Add((talk.id, time));
                }
            }
        }

        private bool TryGetDirectMySekaiTalkTime(
            MasterMySekaiCharacterTalk talk,
            Dictionary<int, List<int>> conditionIdsByGroupId,
            Dictionary<int, MasterMySekaiCharacterTalkCondition> conditionsById,
            out long time)
        {
            time = 0;

            if (!conditionIdsByGroupId.TryGetValue(talk.mysekaiCharacterTalkConditionGroupId, out List<int> conditionIds))
                return false;

            foreach (int conditionId in conditionIds)
            {
                if (!conditionsById.TryGetValue(conditionId, out MasterMySekaiCharacterTalkCondition condition))
                    continue;

                if (condition.mysekaiCharacterTalkConditionType != "read_event_story_episode_id")
                    continue;

                if (!eventStoryTimeByEpisodeId.TryGetValue(condition.mysekaiCharacterTalkConditionTypeValue, out time))
                    continue;

                return true;
            }

            return false;
        }

        private long GetMySekaiTalkTime(string chapterID)
        {
            if (string.IsNullOrEmpty(chapterID)) return MySekaiPublishedAtFallback;

            EnsureMySekaiLookups();

            if (!mySekaiTalksByLua.TryGetValue(chapterID, out MasterMySekaiCharacterTalk talk))
                return mySekaiDefaultTime;

            if (mySekaiExactTimeByTalkId.TryGetValue(talk.id, out long exactTime))
                return exactTime;

            // 没有直接依据时，回溯 talk.id 之前最近的锚点作为下限。
            long lowerBound = mySekaiDefaultTime;
            if (mySekaiTermStartById.TryGetValue(talk.mysekaiCharacterTalkTermId, out long termStart) &&
                termStart > lowerBound)
            {
                lowerBound = termStart;
            }

            foreach ((int talkId, long anchorTime) in mySekaiAnchors)
            {
                if (talkId >= talk.id) break;

                if (anchorTime > lowerBound) lowerBound = anchorTime;
            }

            return lowerBound;
        }

        #endregion

        private long GetSystemLive2DTime()
        {
            if (systemLive2DTime.HasValue) return systemLive2DTime.Value;

            long time = GamePublishedAt;
            bool found = false;
            MasterSystemLive2D[] systemLive2Ds = masterLoader.MasterSystemLive2Ds;

            if (systemLive2Ds != null)
            {
                foreach (MasterSystemLive2D systemLive2D in systemLive2Ds)
                {
                    if (systemLive2D == null || systemLive2D.publishedAt <= 0) continue;

                    if (!found || systemLive2D.publishedAt < time)
                    {
                        time = systemLive2D.publishedAt;
                        found = true;
                    }
                }
            }

            systemLive2DTime = Math.Max(time, GamePublishedAt);
            return systemLive2DTime.Value;
        }
    }

    // 仅包含发布时间计算所需的字段，减少反序列化开销。

    [Serializable]
    public class MasterActionSet
    {
        public int id;
        public string scenarioId;
        public int specialSeasonId;
        public long archivePublishedAt;
        public int releaseConditionId;
    }

    [Serializable]
    public class MasterReleaseCondition
    {
        public int id;
        public string releaseConditionType;
        public int releaseConditionTypeId;
    }

    [Serializable]
    public class MasterSpecialSeason
    {
        public int id;
        public long startAt;
    }

    [Serializable]
    public class MasterVirtualLive
    {
        public int id;
        public long startAt;
        public MasterVirtualLiveSetlist[] virtualLiveSetlists;
    }

    [Serializable]
    public class MasterVirtualLiveSetlist
    {
        public string assetbundleName;
    }

    [Serializable]
    public class MasterSpecialStory
    {
        public int id;
        public long startAt;
        public MasterSpecialStoryEpisode[] episodes;
    }

    [Serializable]
    public class MasterSpecialStoryEpisode
    {
        public string scenarioId;
    }

    [Serializable]
    public class MasterMySekaiCharacterTalk
    {
        public int id;
        public int mysekaiCharacterTalkConditionGroupId;
        public int mysekaiCharacterTalkTermId;
        public string lua;
    }

    [Serializable]
    public class MasterMySekaiCharacterTalkTerm
    {
        public int id;
        public long startAt;
    }

    [Serializable]
    public class MasterMySekaiCharacterTalkConditionGroup
    {
        public int id;
        public int groupId;
        public int mysekaiCharacterTalkConditionId;
    }

    [Serializable]
    public class MasterMySekaiCharacterTalkCondition
    {
        public int id;
        public string mysekaiCharacterTalkConditionType;
        public int mysekaiCharacterTalkConditionTypeValue;
    }
}
