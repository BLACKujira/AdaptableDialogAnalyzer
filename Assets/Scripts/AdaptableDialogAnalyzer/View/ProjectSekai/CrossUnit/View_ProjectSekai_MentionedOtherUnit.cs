using AdaptableDialogAnalyzer.DataStructures;
using AdaptableDialogAnalyzer.Games.ProjectSekai;
using AdaptableDialogAnalyzer.Unity;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AdaptableDialogAnalyzer.View.ProjectSekai
{
    public class View_ProjectSekai_MentionedOtherUnit : MonoBehaviour, IInitializable
    {
        [Header("Components")]
        public List<View_ProjectSekai_MentionedOtherUnit_Item> items;
        [Header("Adapter")]
        public MentionedCountManagerLoader mentionedCountManagerLoader;

        public void Initialize()
        {
            MentionedCountManager mentionedCountManager = mentionedCountManagerLoader.MentionedCountManager;
            var results = Enumerable.Range(1, 20)
                .Select(id => (
                    speakerId: id,
                    count: Enumerable.Range(1, 20)
                        .Where(m => !ConstData.IsInTheSameUnit(id, m))
                        .Sum(m => mentionedCountManager[id, m].Total)
                ))
                .OrderByDescending(x => x.count)
                .ToList();

            results.Sort((x, y) => y.count.CompareTo(x.count));
            for (int i = 0; i < 20; i++)
            {
                var item = items[i];
                var resultEntry = results[i];
                string label = "提及团外成员";
                string count = $"{resultEntry.count}次";
                item.SetData(resultEntry.speakerId, i + 1, label, count);
            }
        }
    }
}
