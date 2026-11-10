using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace AdaptableDialogAnalyzer.View.ProjectSekai
{
    public class View_ProjectSekai_InitRelationship_IconList : MonoBehaviour
    {
        [Header("Components")]
        public List<Image> icons;
        [Header("Settings")]
        public float alphaInvalid = 0.5f;
        public float alphaValid = 1f;

        public void SetData(List<bool> validMask)
        {
            for (int i = 0; i < icons.Count; i++)
            {
                if(icons[i] == null) continue;
                icons[i].color = new Color(1, 1, 1, validMask[i] ? alphaValid : alphaInvalid);
            }
        }
    }
}
