using AdaptableDialogAnalyzer;
using AdaptableDialogAnalyzer.Games.ProjectSekai;
using System;
using System.Collections.Generic;

namespace SekaiTools.Count
{
    [Serializable]
    public class NicknameCountMatrix_ADA : NicknameCountMatrix
    {
        public BasicTalkSnippet[] talkSnippets;

        public NicknameCountMatrix_ADA(StoryType storyType, long publishedAt) : base(storyType, publishedAt)
        {
        }
    }
}