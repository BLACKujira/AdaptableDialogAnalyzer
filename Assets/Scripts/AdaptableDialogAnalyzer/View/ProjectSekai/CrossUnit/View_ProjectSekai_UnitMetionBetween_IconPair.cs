using AdaptableDialogAnalyzer.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace AdaptableDialogAnalyzer.View.ProjectSekai
{
    public class View_ProjectSekai_UnitMetionBetween_IconPair : MonoBehaviour
    {
        [Header("Components")]
        public Image unitIconA;
        public Image unitIconB;
        public Text countAToB;
        [Header("Components")]
        public SpriteList iconUnitList;

        public void SetData(int unitAId, int unitBid, int countAToB)
        {
            unitIconA.sprite = iconUnitList.sprites[unitAId];
            unitIconB.sprite = iconUnitList.sprites[unitBid];
            this.countAToB.text = countAToB.ToString();
        }
    }
}
