using AdaptableDialogAnalyzer.DataStructures;
using AdaptableDialogAnalyzer.UIElements;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AdaptableDialogAnalyzer.Unity
{
    public class SelectPairs : MonoBehaviour
    {
        public Window window;
        [Header("Components")]
        public EquidistantLayoutGenerator2D layoutGenerator;
        [Header("Prefab")]
        public GameObject addPairsItemPrefab;

        MentionedCountManager mentionedCountManager;
        List<SelectPairsItem> pairsItems = new List<SelectPairsItem>();
        Action<int[][]> onApply;

        public void Initialize(MentionedCountManager mentionedCountManager, int[][] initPairs)
        {
            this.mentionedCountManager = mentionedCountManager;
            pairsItems.Clear();

            layoutGenerator.ClearItems();
            layoutGenerator.Generate(initPairs.Length, (gobj, index) =>
            {
                if (index < initPairs.Length)
                {
                    SelectPairsItem item = gobj.GetComponent<SelectPairsItem>();
                    int a = initPairs[index][0];
                    int b = initPairs[index][1];

                    CharacterMentionStats data = mentionedCountManager[a, b];
                    item.SetData(data);
                    item.Initialize(() =>
                    {
                        layoutGenerator.RemoveItem(gobj);
                        pairsItems.Remove(item);
                        layoutGenerator.RearrangeItems();
                    });

                    pairsItems.Add(item);
                }
            });
            layoutGenerator.AddItem(addPairsItemPrefab, (gobj, id) =>
            {
                AddPair();
            });
        }

        public void AddPair()
        {
            layoutGenerator.RemoveLastItem();
            layoutGenerator.AddItem((gobj, id) =>
            {
                SelectPairsItem selectPairsItem = gobj.GetComponent<SelectPairsItem>();
                selectPairsItem.Initialize(() => layoutGenerator.RemoveItem(gobj));
                CharacterMentionStats characterMentionStats = mentionedCountManager[1, 2];
                selectPairsItem.SetData(characterMentionStats);
            });
            layoutGenerator.AddItem(addPairsItemPrefab, (gobj, id) =>
            {
                AddPair();
            });
        }

        public void Apply()
        {
            int[][] result = pairsItems
                .Select(item => new int[] { item.StatsAToB.SpeakerId, item.StatsAToB.MentionedPersonId })
                .ToArray();

            onApply?.Invoke(result);
        }

    }
}