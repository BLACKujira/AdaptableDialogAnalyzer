using AdaptableDialogAnalyzer.DataStructures;
using UnityEngine;

namespace AdaptableDialogAnalyzer.Unity
{
    public class PasteMarkedUnidentifiedMentions : TaskWindow
    {
        [Header("Components")]
        public MentionedCountManagerLoader fromMCMLoader;
        public MentionedCountManagerLoader toMCMLoader;

        private void Start()
        {
            Process();
        }

        private void Process()
        {
            foreach (var toCountMatrix in toMCMLoader.MentionedCountManager.mentionedCountMatrices)
            {
                MentionedCountMatrix fromCountMatrix = fromMCMLoader.MentionedCountManager.GetCountMatrix(toCountMatrix.Chapter.ChapterID);
                if(fromCountMatrix == null) continue;

                bool changed = toCountMatrix.PasteMarkedUnidentifiedMentions(fromCountMatrix);
                toCountMatrix.HasChanged = changed;
            }

            toMCMLoader.SaveChangedMatrices();

            Priority = 1;
            Progress = "Íê³É";
        }
    }
}
