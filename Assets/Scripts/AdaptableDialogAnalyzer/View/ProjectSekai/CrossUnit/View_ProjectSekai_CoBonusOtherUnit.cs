using AdaptableDialogAnalyzer.Games.ProjectSekai;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AdaptableDialogAnalyzer.View.ProjectSekai
{
    public class View_ProjectSekai_CoBonusOtherUnit : MonoBehaviour
    {
        [Header("Components")]
        public List<View_ProjectSekai_MentionedOtherUnit_Item> items;
        [Header("Adapter")]
        public ProjectSekai_MasterLoader masterLoader;

        private void Start()
        {
            MasterEventDeckBonus[] eventDeckBonuses = masterLoader.EventDeckBonuses;

            // 找出所有混合活动
            var mixedEventIds = eventDeckBonuses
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

            for (int i = 0; i < items.Count && i < results.Count; i++)
            {
                var result = results[i];
                items[i].SetData(
                    result.characterId,
                    i + 1,
                    "参加混合活动",
                    $"{result.count}次"
                );
            }
        }
    }
}
