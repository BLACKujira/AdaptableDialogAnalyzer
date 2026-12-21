using UnityEngine;
using UnityEngine.UI;

namespace AdaptableDialogAnalyzer.Unity
{
    public class SimpleUGUITextLocalizer : MonoBehaviour
    {
        public Text targetText;
        [Header("Localizations")]
        [TextArea] public string text_en;
        [TextArea] public string text_jp;

        private void Start()
        {
            string overrideText = targetText.text;
            switch (GlobalConfig.Language)
            {
                case Language.jp:
                    overrideText = text_jp;
                    break;
                case Language.en:
                    overrideText = text_en;
                    break;
            }

            if(overrideText != null)
                targetText.text = overrideText;
        }
    }
}