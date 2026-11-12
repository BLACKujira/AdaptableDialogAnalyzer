using AdaptableDialogAnalyzer.Unity;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace AdaptableDialogAnalyzer.View.ProjectSekai
{
    public class View_ProjectSekai_InitRelationship : MonoBehaviour, IStartPage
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
        public float moveDelay = 5;
        public float moveSpeed = 35;
        [Header("Data")]
        public string dataFile;

        private FirstMeetCountResultViewData[] dataArray;

        private void Awake()
        {
            string json = File.ReadAllText(dataFile);
            dataArray = JsonHelper.getJsonArray<FirstMeetCountResultViewData>(json);
        }

        private void Start()
        {
            List<CountResultEntry> results = new();
            foreach (var data in dataArray)
            {
                CountResultEntry resultEntry = new(data.characterId);
                resultEntry.relationshipList[data.characterId] = true;
                foreach (var dataEntry in data.entries)
                {
                    resultEntry.relationshipList[dataEntry.meetCharacterId] = !string.IsNullOrEmpty(dataEntry.selectedEvidence.chapterID);
                }
                results.Add(resultEntry);
            }

            results = results.OrderByDescending(x => x.Count)
                    .ThenBy(x => x.characterId)
                    .ToList();

            int rank = 0;
            int previousCount = -1;

            for (int i = 0; i < items.Count && i < results.Count; i++)
            {
                var item = items[i];
                var result = results[i];

                if (result.Count != previousCount)
                {
                    rank = i + 1;
                    previousCount = result.Count;
                }

                string label = "";
                switch (GlobalConfig.Language)
                {
                    case Language.zhs:
                        label = $"初期认识\n{result.Count - 1}人";
                        break;
                    case Language.jp:
                        label = $"知り合い\n{result.Count - 1}人";
                        break;
                    case Language.en:
                        label = (result.Count - 1).ToString();
                        break;
                }

                item.SetData(rank, result.characterId, result.relationshipList, label);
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
