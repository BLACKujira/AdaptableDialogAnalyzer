using AdaptableDialogAnalyzer.DataStructures;
using AdaptableDialogAnalyzer.Games.ProjectSekai;
using AdaptableDialogAnalyzer.Unity;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AdaptableDialogAnalyzer.View.ProjectSekai
{
    public class View_ProjectSekai_MentionedByOtherUnit : MonoBehaviour, IInitializable
    {
        [Header("Components")]
        public List<View_ProjectSekai_MentionedOtherUnit_Item> items;
        [Header("Settings")]
        public StringList romajiName;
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
                        .Sum(m => mentionedCountManager[m, id].Total)
                ))
                .OrderByDescending(x => x.count)
                .ToList();

            results.Sort((x, y) => y.count.CompareTo(x.count));
            for (int i = 0; i < 20; i++)
            {
                var item = items[i];
                var resultEntry = results[i];

                string label = "";
                switch (GlobalConfig.Language)
                {
                    case Language.zhs:
                        label = "被团外成员提及";
                        break;
                    case Language.jp:
                        label += GlobalConfig.CharacterDefinition[resultEntry.speakerId].name.Split(' ')[1] + "への";
                        break;
                    case Language.en:
                        label += romajiName[resultEntry.speakerId].Split(' ')[1];
                        break;
                }

                string count = resultEntry.count.ToString();
                switch (GlobalConfig.Language)
                {
                    case Language.zhs:
                        count += "次";
                        break;
                    case Language.jp:
                        count += "回";
                        break;
                }

                item.SetData(resultEntry.speakerId, i + 1, label, count);
            }
        }
    }
}
