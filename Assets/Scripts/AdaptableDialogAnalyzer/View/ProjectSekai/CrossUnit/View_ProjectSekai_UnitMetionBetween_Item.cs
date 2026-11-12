using AdaptableDialogAnalyzer.Unity;
using AdaptableDialogAnalyzer.View.BanGDream;
using UnityEngine;
using UnityEngine.UI;

namespace AdaptableDialogAnalyzer.View.ProjectSekai
{
    public class View_ProjectSekai_UnitMetionBetween_Item : MonoBehaviour
    {
        [Header("Components")]
        public View_ProjectSekai_UnitMetionBetween_IconPair iconPairAToB;
        public View_ProjectSekai_UnitMetionBetween_IconPair iconPairBToA;
        public Text txtRank;
        public Text txtCount;
        public IndividualColorElement individualColorElement;
        [Header("Settings")]
        public ColorList unitColorList;
        public int fontSize_digit1 = 26;
        public int fontSize_digit2 = 20;

        public void SetData(int rank, int unitAId, int unitBId, string label, int countAToB, int countBToA)
        {
            string countText = label + "\n" + (countAToB + countBToA).ToString();
            switch (GlobalConfig.Language)
            {
                case Language.zhs:
                    countText += "´Î";
                    break;
                case Language.jp:
                    countText += "»Ø";
                    break;
            }

            iconPairAToB.SetData(unitAId, unitBId, countAToB);
            iconPairBToA.SetData(unitBId, unitAId, countBToA);
            txtRank.text = rank.ToString();
            txtCount.text = countText;
            individualColorElement.SetIndividualColor(unitColorList.colors[unitAId]);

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
