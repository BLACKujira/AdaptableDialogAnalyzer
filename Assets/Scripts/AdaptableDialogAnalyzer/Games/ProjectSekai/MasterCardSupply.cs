// Sekai.MasterCardSupply
using System;

namespace AdaptableDialogAnalyzer.Games.ProjectSekai
{
    /// <summary>
    /// Subset of the cardSupplies table. cardSupplyType == "birthday" marks birthday cards.
    /// </summary>
    [Serializable]
    public class MasterCardSupply
    {
        public int id;
        public string cardSupplyType;

        public bool IsBirthday => cardSupplyType == "birthday";
    }
}
