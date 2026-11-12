using AdaptableDialogAnalyzer.Games.ProjectSekai;
using AdaptableDialogAnalyzer.Unity;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AdaptableDialogAnalyzer.View.ProjectSekai
{
    public class View_ProjectSekai_BondsHonorOtherUnit : MonoBehaviour, IStartPage
    {
        private class CountResultEntry
        {
            public int characterId;
            public List<bool> relationshipList = new();

            public int Count => relationshipList.Count(x => x);

            public CountResultEntry(int characterId)
            {
                this.characterId = characterId;
                for (int i = 0; i < 21; i++)
                {
                    relationshipList.Add(false);
                }
            }
        }

        [Header("Components")]
        public List<View_ProjectSekai_InitRelationship_Item> items;
        public RectTransform scrollContent;
        [Header("Settings")]
        public float moveDelay = 3;
        public float moveSpeed = 60;
        [Header("Adapter")]
        public ProjectSekai_MasterLoader masterLoader;


        private void Start()
        {
            MasterBondsHonorWord[] bondsHonorWords = masterLoader.BondsHonorWords;

            // 初始化角色统计
            var resultDictionary = Enumerable.Range(1, 20).ToDictionary(id => id, id => new CountResultEntry(id));
            foreach (var result in resultDictionary.Values)
            {
                result.relationshipList[result.characterId] = true;
            }

            // 遍历 Kizuna 称号数据
            foreach (var data in bondsHonorWords)
            {
                // 排除特殊粉丝称号
                if (data.assetbundleName.Contains("default"))
                    continue;

                int characterAId = (data.bondsGroupId / 100) % 100;
                int characterBId = data.bondsGroupId % 100;

                // 排除 Virtual Singers 及无效角色
                if (characterAId < 1 || characterAId > 20 ||
                    characterBId < 1 || characterBId > 20)
                    continue;

                // 双向记录关系
                resultDictionary[characterAId]
                    .relationshipList[characterBId] = true;

                resultDictionary[characterBId]
                    .relationshipList[characterAId] = true;
            }

            // 排序（团外关系数量 = 总关系数量 - 自身及团内4人）
            var results = resultDictionary.Values
                .OrderByDescending(x => x.Count - 4)
                .ThenBy(x => x.characterId)
                .ToList();

            // 显示（竞赛排名，并列共享名次）
            int rank = 0;
            int previousCount = -1;

            for (int i = 0; i < items.Count && i < results.Count; i++)
            {
                var result = results[i];
                int count = result.Count - 4;

                if (count != previousCount)
                {
                    rank = i + 1;
                    previousCount = count;
                }

                string label = "";
                switch(GlobalConfig.Language)
                {
                    case Language.zhs:
                    case Language.jp:
                        label = $"9 + {count}人";
                        break;
                    case Language.en:
                        label = $"9 + {count}";
                        break;
                }

                items[i].SetData(rank, result.characterId, result.relationshipList, label);
            }
        }

        IEnumerator EMove()
        {
            Debug.Log("开始移动");
            yield return new WaitForSeconds(moveDelay);
            while (true)
            {
                Vector2 anchoredPosition = scrollContent.anchoredPosition;
                anchoredPosition.y = Mathf.MoveTowards(anchoredPosition.y, 0, Time.deltaTime * moveSpeed);
                scrollContent.anchoredPosition = anchoredPosition;
                yield return 1;
            }
        }

        public void StartPage()
        {
            StartCoroutine(EMove());
        }
    }
}
