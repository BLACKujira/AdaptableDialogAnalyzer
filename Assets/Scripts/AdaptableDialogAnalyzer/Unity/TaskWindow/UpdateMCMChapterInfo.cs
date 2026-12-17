using AdaptableDialogAnalyzer.DataStructures;
using AdaptableDialogAnalyzer.Games.ProjectSekai;
using UnityEngine;

namespace AdaptableDialogAnalyzer.Unity
{
    public class UpdateMCMChapterInfo : TaskWindow
    {
        [Header("Components")]
        public MentionedCountManagerLoader mentionedCountManagerLoader;

        private void Start()
        {
            Process();
        }

        private void Process()
        {
            MentionedCountManager mentionedCountManager = mentionedCountManagerLoader.MentionedCountManager;
            foreach (var mentionedCountMatrix in mentionedCountManager.mentionedCountMatrices)
            {
                bool success = mentionedCountMatrix.UpdateChapterInfo();
                if(!success)
                {
                    Debug.LogWarning("更新章节信息失败：" + mentionedCountMatrix.chapterInfo.chapterID);
                }
            }
            mentionedCountManagerLoader.SaveChangedMatrices();

            Priority = 1;
            Progress = "完成";
        }
    }
}
