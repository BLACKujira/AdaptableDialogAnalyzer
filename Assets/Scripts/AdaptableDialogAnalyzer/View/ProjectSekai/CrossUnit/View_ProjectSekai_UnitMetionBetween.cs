using AdaptableDialogAnalyzer.DataStructures;
using AdaptableDialogAnalyzer.Games.ProjectSekai;
using AdaptableDialogAnalyzer.Unity;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AdaptableDialogAnalyzer.View.ProjectSekai
{
    public class View_ProjectSekai_UnitMetionBetween : MonoBehaviour
    {
        private class UnitMentionBetween
        {
            public int unitAId;
            public int unitBId;
            public int countAToB;
            public int countBToA;

            public int Total => countAToB + countBToA;
        }

        public List<View_ProjectSekai_UnitMetionBetween_Item> items;
        [Header("Adapter")]
        public MentionedCountManagerLoader mentionedCountManagerLoader;

        private void Start()
        {
            MentionedCountManager mentionedCountManager = mentionedCountManagerLoader.MentionedCountManager;

            // 1. 按角色所属团体统计所有跨团体提及
            var results = new List<UnitMentionBetween>();

            for (int unitAId = 2; unitAId <= 6; unitAId++)
            {
                for (int unitBId = unitAId + 1; unitBId <= 6; unitBId++)
                {
                    var result = new UnitMentionBetween
                    {
                        unitAId = unitAId,
                        unitBId = unitBId
                    };

                    for (int characterAId = 1; characterAId <= 20; characterAId++)
                    {
                        if ((int)ConstData.InUnit(characterAId) != unitAId)
                            continue;

                        for (int characterBId = 1; characterBId <= 20; characterBId++)
                        {
                            if ((int)ConstData.InUnit(characterBId) != unitBId)
                                continue;

                            result.countAToB += mentionedCountManager[characterAId, characterBId].Total;
                            result.countBToA += mentionedCountManager[characterBId, characterAId].Total;
                        }
                    }
                    results.Add(result);
                }
            }

            // 2. 按双向提及总次数排序
            results = results
                .OrderByDescending(x => x.Total)
                .ToList();

            // 3. 显示结果
            for (int i = 0; i < items.Count && i < results.Count; i++)
            {
                var result = results[i];

                string label = "";
                switch (GlobalConfig.Language)
                {
                    case Language.zhs:
                        label = "合计";
                        break;
                    case Language.jp:
                        label = "合計";
                        break;
                    case Language.en:
                        label = "Total";
                        break;
                }

                items[i].SetData(i + 1, result.unitAId, result.unitBId, label, result.countAToB, result.countBToA);
            }
        }
    }
}
