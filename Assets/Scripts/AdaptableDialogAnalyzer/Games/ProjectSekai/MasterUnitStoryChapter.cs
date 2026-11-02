// Sekai.MasterUnitStoryChapter
using System;

namespace AdaptableDialogAnalyzer.Games.ProjectSekai
{
    /// <summary>
    /// A chapter of a unit story.
    /// </summary>
    [Serializable]
    public class MasterUnitStoryChapter
    {
        public string unit;
        public int chapterNo;
        public string title;
        public string assetbundleName;
        public MasterUnitStoryEpisode[] episodes;
    }
}
