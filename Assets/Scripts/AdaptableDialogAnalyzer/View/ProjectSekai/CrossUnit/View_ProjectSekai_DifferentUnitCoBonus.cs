using AdaptableDialogAnalyzer.Games.ProjectSekai;
using AdaptableDialogAnalyzer.Unity;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AdaptableDialogAnalyzer.View.ProjectSekai
{
    public class View_ProjectSekai_DifferentUnitCoBonus : MonoBehaviour
    {
        public class CountResultEntry
        {
            public int characterAId;
            public int characterBId;
            public int count;
        }

        [Header("Components")]
        public List<View_ProjectSekai_DifferentUnitCoBonus_Item> items;
        [Header("Adapter")]
        public ProjectSekai_MasterLoader masterLoader;

        private void Start()
        {
            MasterEventDeckBonus[] eventDeckBonuses = masterLoader.EventDeckBonuses;

            // 按活动统计不同团体角色的共同加成次数
            Dictionary<(int, int), int> countDictionary = new();

            var storyEventIds = masterLoader.EventStories
                .Select(x => x.eventId)
                .ToHashSet();

            var eventGroups = eventDeckBonuses
                .Where(x => storyEventIds.Contains(x.eventId))
                .Where(x => x.gameCharacterUnitId >= 1 && x.gameCharacterUnitId <= 20)
                .GroupBy(x => x.eventId);

            foreach (var eventGroup in eventGroups)
            {
                // 获取该活动中出现的不同角色
                var characterIds = eventGroup
                    .Select(x => x.gameCharacterUnitId)
                    .Distinct()
                    .OrderBy(x => x)
                    .ToList();

                // 两两组合
                for (int i = 0; i < characterIds.Count; i++)
                {
                    for (int j = i + 1; j < characterIds.Count; j++)
                    {
                        int characterAId = characterIds[i];
                        int characterBId = characterIds[j];

                        // 排除同团角色
                        int unitAId = (characterAId - 1) / 4;
                        int unitBId = (characterBId - 1) / 4;

                        if (unitAId == unitBId)
                            continue;

                        var key = (characterAId, characterBId);

                        if (!countDictionary.ContainsKey(key))
                            countDictionary[key] = 0;

                        countDictionary[key]++;
                    }
                }
            }

            // 转换为结果列表
            var results = countDictionary
                .Select(x => new CountResultEntry
                {
                    characterAId = x.Key.Item1,
                    characterBId = x.Key.Item2,
                    count = x.Value
                })
                .OrderByDescending(x => x.count)
                .ThenBy(x => x.characterAId)
                .ThenBy(x => x.characterBId)
                .ToList();

            // 显示结果
            for (int i = 0; i < items.Count && i < results.Count; i++)
            {
                var result = results[i];

                string label = "";
                switch (GlobalConfig.Language)
                {
                    case Language.zhs:
                        label = " 共同加成次数";
                        break;
                    case Language.jp:
                        label += "ボーナス";
                        break;
                    case Language.en:
                        label += "Bonus Pair";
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

                items[i].SetData(result.characterAId, result.characterBId, i + 1, label, count);
            }
        }
    }
}
