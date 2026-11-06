using System;

namespace AdaptableDialogAnalyzer.DataStructures
{
    [Serializable]
    public class MentionedCountChangeEntry
    { 
        public int speakerId;
        public int mentionedPersonId;
        public int oldCount;
        public int newCount;
        public int countDelta;
    }
}