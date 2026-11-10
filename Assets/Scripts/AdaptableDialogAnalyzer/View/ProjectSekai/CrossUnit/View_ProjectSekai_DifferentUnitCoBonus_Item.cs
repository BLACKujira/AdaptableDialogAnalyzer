using AdaptableDialogAnalyzer.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace AdaptableDialogAnalyzer.View.ProjectSekai
{
    public class View_ProjectSekai_DifferentUnitCoBonus_Item : MonoBehaviour
    {
        [Header("Components")]
        public Text txtLabel;
        public Text txtRank;
        public Text txtCount;
        public Image imgIconCharA;
        public Image imgIconCharB;
        public IndividualColorElement individualColorElement;
        [Header("Settings")]
        public SpriteList iconSpriteList;
        public int fontSize_digit1 = 26;
        public int fontSize_digit2 = 20;

        public void SetData(int characterAId, int characterBId, int rank, string label, string count)
        {
            Character character = GlobalConfig.CharacterDefinition[characterAId];
            individualColorElement.SetIndividualColor(character.color);
            imgIconCharA.sprite = iconSpriteList.sprites[characterAId];
            imgIconCharB.sprite = iconSpriteList.sprites[characterBId];
            txtLabel.text = label;
            txtRank.text = rank.ToString();
            txtCount.text = count;

            if (rank >= 10)
            {
                txtRank.fontSize = fontSize_digit2;
            }
            else
            {
                txtRank.fontSize = fontSize_digit1;
            }
        }
    }
}
