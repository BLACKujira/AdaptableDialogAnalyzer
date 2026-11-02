// Sekai.MasterCardEpisode
using System;

namespace AdaptableDialogAnalyzer.Games.ProjectSekai
{
    /// <summary>
    /// Subset of the cardEpisodes table.
    /// </summary>
    [Serializable]
    public class MasterCardEpisode
    {
        public int id;
        public int seq;
        public int cardId;
        public string title;
        public string scenarioId;
        public string assetbundleName;
    }
}
