// Sekai.MasterEventCard
using System;

namespace AdaptableDialogAnalyzer.Games.ProjectSekai
{
    /// <summary>
    /// Subset of the eventCards table.
    /// </summary>
    [Serializable]
    public class MasterEventCard
    {
        public int id;
        public int cardId;
        public int eventId;
    }
}
