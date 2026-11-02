// Sekai.MasterCard
using System;

namespace AdaptableDialogAnalyzer.Games.ProjectSekai
{
    /// <summary>
    /// Subset of the cards table (only fields used by the loader).
    /// </summary>
    [Serializable]
    public class MasterCard
    {
        public int id;
        public int seq;
        public int characterId;
        public string cardRarityType;
        public string attr;
        public string prefix;
        public string assetbundleName;
        public long releaseAt;
        public int cardSupplyId;
    }
}
