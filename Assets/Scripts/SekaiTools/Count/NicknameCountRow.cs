using System;
using System.Collections.Generic;

namespace SekaiTools.Count
{
    [Serializable]
    public class NicknameCountRow
    {
        public List<int> serifCount = new();
        public NicknameCountGrid[] nicknameCountGrids;

        public NicknameCountRow()
        {
            nicknameCountGrids = new NicknameCountGrid[27];
            for (int i = 1; i < 27; i++)
            {
                nicknameCountGrids[i] = new NicknameCountGrid();
            }
        }
    }
}