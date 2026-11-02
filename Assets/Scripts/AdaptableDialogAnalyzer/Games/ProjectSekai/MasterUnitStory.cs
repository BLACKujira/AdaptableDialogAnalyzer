// Sekai.MasterUnitStory
using System;

namespace AdaptableDialogAnalyzer.Games.ProjectSekai
{
    /// <summary>
    /// Subset of the unitStories table.
    /// </summary>
    [Serializable]
    public class MasterUnitStory
    {
        public string unit;
        public int seq;
        public MasterUnitStoryChapter[] chapters;
    }
}
