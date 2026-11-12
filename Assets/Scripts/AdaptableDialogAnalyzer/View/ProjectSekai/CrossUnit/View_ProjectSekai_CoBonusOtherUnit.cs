using AdaptableDialogAnalyzer.Games.ProjectSekai;
using AdaptableDialogAnalyzer.Unity;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AdaptableDialogAnalyzer.View.ProjectSekai
{
    public class View_ProjectSekai_CoBonusOtherUnit : MonoBehaviour
    {
        [Header("Components")]
        public List<View_ProjectSekai_MentionedOtherUnit_Item> items;
        [Header("Settings")]
        public StringList romajiName;
        [Header("Adapter")]
        public ProjectSekai_MasterLoader masterLoader;

        private void Start()
        {
            MasterEventDeckBonus[] eventDeckBonuses = masterLoader.EventDeckBonuses;

            var storyEventIds = masterLoader.EventStories
                .Select(x => x.eventId)
                .ToHashSet();

            var mixedEventIds = eventDeckBonuses
                .Where(x => storyEventIds.Contains(x.eventId))
                .Where(x => x.gameCharacterUnitId > 0)
                .GroupBy(x => x.eventId)
                .Where(g => g.Select(x => ConstData.InUnit(x.gameCharacterUnitId))
                    .Distinct()
                    .Count() > 1)
                .Select(g => g.Key)
                .ToHashSet();

            // 统计每名角色参加混合活动的次数
            var results = Enumerable.Range(1, 20)
                .Select(id => (
                    characterId: id,
                    count: eventDeckBonuses
                        .Where(x =>
                            x.gameCharacterUnitId == id &&
                            mixedEventIds.Contains(x.eventId))
                        .Select(x => x.eventId)
                        .Distinct()
                        .Count()
                ))
                .OrderByDescending(x => x.count)
                .ToList();

            // 显示（竞赛排名，并列共享名次）
            int rank = 0;
            int previousCount = -1;

            for (int i = 0; i < items.Count && i < results.Count; i++)
            {
                var result = results[i];

                if (result.count != previousCount)
                {
                    rank = i + 1;
                    previousCount = result.count;
                }

                string label = "";
                switch (GlobalConfig.Language)
                {
                    case Language.zhs:
                        label = "参加混合活动";
                        break;
                    case Language.jp:
                        label += "混イベボーナス";
                        break;
                    case Language.en:
                        label += romajiName[result.characterId].Split(' ')[1];
                        break;
                }

                string count = result.count.ToString();
                switch (GlobalConfig.Language)
                {
                    case Language.zhs:
                        count += "次";
                        break;
                    case Language.jp:
                        count += "回";
                        break;
                }

                items[i].SetData(result.characterId, rank, label, count);
            }
        }
    }
}
