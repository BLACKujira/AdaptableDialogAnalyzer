using AdaptableDialogAnalyzer.DataStructures;
using AdaptableDialogAnalyzer.Games.ProjectSekai;
using AdaptableDialogAnalyzer.Unity;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AdaptableDialogAnalyzer.View.ProjectSekai
{
    public class View_ProjectSekai_CloseToUnit : MonoBehaviour, IInitializable, IStartPage
    {
        private class CountResultEntry
        {
            public int characterId;
            public int unitId;
            public int countCToU;
            public int countUToC;

            public int Total => countCToU + countUToC;

            public CountResultEntry(int characterId, int unitId)
            {
                this.characterId = characterId;
                this.unitId = unitId;
            }
        }

        [Header("Components")]
        public List<View_ProjectSekai_CloseToUnit_Item> items;
        public RectTransform scrollContent;
        [Header("Settings")]
        public float moveDelay = 5;
        public float moveSpeed = 100;
        [Header("Adapter")]
        public MentionedCountManagerLoader mentionedCountManagerLoader;

        public void Initialize()
        {
            MentionedCountManager mentionedCountManager = mentionedCountManagerLoader.MentionedCountManager;
            List<CountResultEntry> countResult = new();

            for (int speakerId = 1; speakerId <= 20; speakerId++)
            {
                int speakerUnitId = (int)ConstData.InUnit(speakerId);

                List<CountResultEntry> countResultSelections = new();
                for (int unitId = 2; unitId <= 6; unitId++)
                {
                    if (unitId == speakerUnitId) continue;
                    countResultSelections.Add(new CountResultEntry(speakerId, unitId));
                }

                for (int mentionedPersonId = 1; mentionedPersonId <= 20; mentionedPersonId++)
                {
                    int mentionedPersonUnitId = (int)ConstData.InUnit(mentionedPersonId);
                    foreach (var selection in countResultSelections)
                    {
                        if (selection.unitId == mentionedPersonUnitId)
                        {
                            selection.countCToU += mentionedCountManager[speakerId, mentionedPersonId].Total;
                            selection.countUToC += mentionedCountManager[mentionedPersonId, speakerId].Total;
                        }
                    }
                }

                countResult.Add(countResultSelections.OrderByDescending(x => x.Total).First());
            }

            countResult = countResult.OrderByDescending(x => x.Total).ToList();

            for (int i = 0; i < items.Count && i < countResult.Count; i++)
            {
                var item = items[i];
                var result = countResult[i];
                item.SetData(i + 1, result.characterId, result.unitId, result.countCToU, result.countUToC);
            }
        }
    
        IEnumerator EMove()
        {
            Debug.Log("¿ªÊ¼ÒÆ¶¯");
            yield return new WaitForSeconds(moveDelay);
            while (true)
            {
                Vector2 anchoredPosition = scrollContent.anchoredPosition;
                anchoredPosition.y = Mathf.MoveTowards(anchoredPosition.y, 0, Time.fixedDeltaTime * moveSpeed);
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
