// Sekai.MasterUnitStoryEpisode
using System;

namespace AdaptableDialogAnalyzer.Games.ProjectSekai
{
    /// <summary>
    /// An episode of a unit story.
    /// The table itself has no "unit" field, take it from the parent MasterUnitStory.
    /// </summary>
    [Serializable]
    public class MasterUnitStoryEpisode
    {
        public int id;
        public int chapterNo;
        public int episodeNo;
        public string episodeNoLabel;
        public string title;
        public string assetbundleName;
        public string scenarioId;
        public int releaseConditionId;
    }
}
