using AdaptableDialogAnalyzer.Games.ProjectSekai;
using System;

namespace SekaiTools.Count
{
    [Serializable]
    public class NicknameCountMatrix_Scenario : NicknameCountMatrix
    {
        public ScenarioSceneData scenarioSceneData;

        public NicknameCountMatrix_Scenario(StoryType storyType, long publishedAt) : base(storyType, publishedAt)
        {
        }
    }
}