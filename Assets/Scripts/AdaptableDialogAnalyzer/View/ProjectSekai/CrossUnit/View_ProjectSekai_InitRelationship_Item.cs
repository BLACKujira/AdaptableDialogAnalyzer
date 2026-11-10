using AdaptableDialogAnalyzer.Unity;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace AdaptableDialogAnalyzer.View.ProjectSekai
{
    public class View_ProjectSekai_InitRelationship_Item : MonoBehaviour
    {
        [Header("Components")]
        public View_ProjectSekai_InitRelationship_IconList iconList;
        public Text txtRank;
        public Text txtCount;
        public Image imgIcon;
        public IndividualColorElement individualColorElement;
        [Header("Settings")]
        public SpriteList iconSpriteList;
        public int fontSize_digit1 = 26;
        public int fontSize_digit2 = 20;

        public void SetData(int rank, int characterId, List<bool> relationshipMask, string countText)
        {
            Character character = GlobalConfig.CharacterDefinition[characterId];

            iconList.SetData(relationshipMask);
            txtRank.text = rank.ToString();
            txtCount.text = countText;
            imgIcon.sprite = iconSpriteList.sprites[characterId];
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
