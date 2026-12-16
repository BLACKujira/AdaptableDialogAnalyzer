using AdaptableDialogAnalyzer.DataStructures;
using System;
using System.Collections.Generic;

namespace SekaiTools.Count
{
    [Serializable]
    public class AmbiguitySerifSet
    {
        public string ambiguityRegex;

        public AmbiguitySerifSet(string ambiguityRegex)
        {
            this.ambiguityRegex = ambiguityRegex;
        }

        public List<int> matchedIndexes = new();

        public static AmbiguitySerifSet ConvertFrom(UnidentifiedMentions unidentifiedMentions)
        {
            AmbiguitySerifSet result = new(unidentifiedMentions.unidentifiedNickname);
            result.matchedIndexes.AddRange(unidentifiedMentions.matchedIndexes);
            return result;
        }
    }
}