using AdaptableDialogAnalyzer.Games.ProjectSekai;
using System;

namespace SekaiTools.Count
{
    [Serializable]
    public class NicknameCountMatrix_Ceremony : NicknameCountMatrix
    {
        public MasterOfCeremonyData masterOfCeremonyData;
        public int[] characterIdInTalkEvents;

        public NicknameCountMatrix_Ceremony(StoryType storyType, long publishedAt) : base(storyType, publishedAt)
        {
        }
    }
    }