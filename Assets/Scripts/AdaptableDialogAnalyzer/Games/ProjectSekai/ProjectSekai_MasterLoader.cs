using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace AdaptableDialogAnalyzer.Games.ProjectSekai
{
    public class ProjectSekai_MasterLoader : MonoBehaviour
    {
        public string masterFolder;

        MasterEvent[] events;
        public MasterEvent[] Events => events ??= LoadMaster<MasterEvent>("events");

        MasterEventStory[] eventStories;
        public MasterEventStory[] EventStories => eventStories ??= LoadMaster<MasterEventStory>("eventStories");

        MasterCharacter3D[] character3Ds;
        public MasterCharacter3D[] Character3Ds => character3Ds ??= LoadMaster<MasterCharacter3D>("character3Ds");

        MasterCharacter2D[] character2Ds;
        public MasterCharacter2D[] Character2Ds => character2Ds ??= LoadMaster<MasterCharacter2D>("character2Ds");

        MasterCard[] cards;
        public MasterCard[] Cards => cards ??= LoadMaster<MasterCard>("cards");

        MasterCardEpisode[] cardEpisodes;
        public MasterCardEpisode[] CardEpisodes => cardEpisodes ??= LoadMaster<MasterCardEpisode>("cardEpisodes");

        MasterCardSupply[] cardSupplies;
        public MasterCardSupply[] CardSupplies => cardSupplies ??= LoadMaster<MasterCardSupply>("cardSupplies");

        MasterEventCard[] eventCards;
        public MasterEventCard[] EventCards => eventCards ??= LoadMaster<MasterEventCard>("eventCards");

        MasterUnitStory[] unitStories;
        public MasterUnitStory[] UnitStories => unitStories ??= LoadMaster<MasterUnitStory>("unitStories");

        MasterEventDeckBonus[] eventDeckBonuses;
        public MasterEventDeckBonus[] EventDeckBonuses => eventDeckBonuses ??= LoadMaster<MasterEventDeckBonus>("eventDeckBonuses");

        MasterBondsHonorWord[] bondsHonorWords;
        public MasterBondsHonorWord[] BondsHonorWords => bondsHonorWords ??= LoadMaster<MasterBondsHonorWord>("bondsHonorWords");

        MasterSystemLive2D[] masterSystemLive2Ds;
        public MasterSystemLive2D[] MasterSystemLive2Ds => masterSystemLive2Ds ??= LoadMaster<MasterSystemLive2D>("systemLive2Ds");

        MasterActionSet[] actionSets;
        public MasterActionSet[] ActionSets => actionSets ??= LoadMaster<MasterActionSet>("actionSets");

        MasterReleaseCondition[] releaseConditions;
        public MasterReleaseCondition[] ReleaseConditions => releaseConditions ??= LoadMaster<MasterReleaseCondition>("releaseConditions");

        MasterSpecialSeason[] specialSeasons;
        public MasterSpecialSeason[] SpecialSeasons => specialSeasons ??= LoadMaster<MasterSpecialSeason>("specialSeasons");

        MasterVirtualLive[] virtualLives;
        public MasterVirtualLive[] VirtualLives => virtualLives ??= LoadMaster<MasterVirtualLive>("virtualLives");

        MasterSpecialStory[] specialStories;
        public MasterSpecialStory[] SpecialStories => specialStories ??= LoadMaster<MasterSpecialStory>("specialStories");

        MasterMySekaiCharacterTalk[] mySekaiCharacterTalks;
        public MasterMySekaiCharacterTalk[] MySekaiCharacterTalks => mySekaiCharacterTalks ??= LoadMaster<MasterMySekaiCharacterTalk>("mysekaiCharacterTalks");

        MasterMySekaiCharacterTalkTerm[] mySekaiCharacterTalkTerms;
        public MasterMySekaiCharacterTalkTerm[] MySekaiCharacterTalkTerms => mySekaiCharacterTalkTerms ??= LoadMaster<MasterMySekaiCharacterTalkTerm>("mysekaiCharacterTalkTerms");

        MasterMySekaiCharacterTalkConditionGroup[] mySekaiCharacterTalkConditionGroups;
        public MasterMySekaiCharacterTalkConditionGroup[] MySekaiCharacterTalkConditionGroups => mySekaiCharacterTalkConditionGroups ??= LoadMaster<MasterMySekaiCharacterTalkConditionGroup>("mysekaiCharacterTalkConditionGroups");

        MasterMySekaiCharacterTalkCondition[] mySekaiCharacterTalkConditions;
        public MasterMySekaiCharacterTalkCondition[] MySekaiCharacterTalkConditions => mySekaiCharacterTalkConditions ??= LoadMaster<MasterMySekaiCharacterTalkCondition>("mysekaiCharacterTalkConditions");

        /// <summary>
        /// 读取指定名称的数据表
        /// </summary>
        T[] LoadMaster<T>(string masterName)
        {
            string file = Path.Combine(masterFolder, $"{masterName}.json");
            if(!File.Exists(file))
            {
                Debug.LogError($"未找到数据表文件{file}");
            }

            string json = File.ReadAllText(file);
            T[] t = JsonHelper.getJsonArray<T>(json);
            return t;
        }
    }
}