using AdaptableDialogAnalyzer.Unity;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace AdaptableDialogAnalyzer.View.ProjectSekai
{
    public class View_ProjectSekai_CloseToUnit_Item : MonoBehaviour
    {
        [Header("Components")]
        public List<Image> imgCharIcon;
        public List<Image> imgUnitIcon;
        public Text txtRank;
        public Text txtCount;
        public Text txtC2U;
        public Text txtU2C;
        public IndividualColorElement individualColorElement;
        [Header("Settings")]
        public SpriteList charSpriteList;
        public SpriteList unitSpriteList; 
        public int fontSize_digit1 = 26;
        public int fontSize_digit2 = 20;

        public void SetData(int rank, int characterId, int unitId, int countCToU, int countUToC)
        {
            Character character = GlobalConfig.CharacterDefinition[characterId];

            txtRank.text = rank.ToString();
            txtCount.text = $"ºÏ¼Æ\n{(countCToU + countUToC).ToString()}´Î";
            foreach (Image image in imgCharIcon)
            {
                image.sprite = charSpriteList.sprites[characterId];
            }
            foreach (Image image in imgUnitIcon)
            {
                image.sprite = unitSpriteList.sprites[unitId];
            }
            txtC2U.text = countCToU.ToString();
            txtU2C.text = countUToC.ToString();

            individualColorElement.SetIndividualColor(character.color);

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
