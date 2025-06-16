using AdaptableDialogAnalyzer.DataStructures;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace AdaptableDialogAnalyzer.Unity
{
    public class SelectPairsItem : MonoBehaviour
    {
        [Header("Components")]
        public IndividualColorElement iceCharColorA;
        public IndividualColorElement iceCharColorB;
        public Button btnCharIconA;
        public Button btnCharIconB;
        public Text txtCountAToB;
        public Button btnDelete;

        CharacterMentionStats statsAToB;
        public CharacterMentionStats StatsAToB => statsAToB;

        public void Initialize(Action deleteAction)
        {
            btnDelete.onClick.AddListener(() => deleteAction());
        }

        public void SetData(CharacterMentionStats statsAToB)
        {
            this.statsAToB = statsAToB;

            Character characterA = GlobalConfig.CharacterDefinition[statsAToB.SpeakerId];
            Character characterB = GlobalConfig.CharacterDefinition[statsAToB.MentionedPersonId];

            iceCharColorA.SetIndividualColor(characterA.color);
            iceCharColorB.SetIndividualColor(characterB.color);
            btnCharIconA.image.sprite = characterA.icon;
            btnCharIconB.image.sprite = characterB.icon;

            txtCountAToB.text = statsAToB.Total.ToString();
        }
    }
}