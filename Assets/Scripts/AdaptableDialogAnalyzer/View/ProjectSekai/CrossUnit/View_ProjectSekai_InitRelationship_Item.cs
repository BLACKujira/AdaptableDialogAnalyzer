using AdaptableDialogAnalyzer.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace AdaptableDialogAnalyzer.View.ProjectSekai
{
    public class View_ProjectSekai_InitRelationship_Item : MonoBehaviour
    {
        [Header("Components")]
        public Text txtRank;
        public Text txtCount;
        public Image imgIcon;
        public IndividualColorElement individualColorElement;
        [Header("Settings")]
        public SpriteList iconSpriteList;
        public int fontSize_digit1 = 26;
        public int fontSize_digit2 = 20;
    }
}
