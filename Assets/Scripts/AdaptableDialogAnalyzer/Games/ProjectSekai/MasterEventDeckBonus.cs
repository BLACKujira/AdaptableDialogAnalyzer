// Sekai.MasterEventDeckBonus
using System;

namespace AdaptableDialogAnalyzer.Games.ProjectSekai
{
    [Serializable]
    public class MasterEventDeckBonus
    {
        public int id;
        public int eventId;
        public int gameCharacterUnitId;
        public string cardAttr;
        public float bonusRate;
    }
}