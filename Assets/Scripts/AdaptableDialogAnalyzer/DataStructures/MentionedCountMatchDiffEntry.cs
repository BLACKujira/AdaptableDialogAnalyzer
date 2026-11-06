using System;

namespace AdaptableDialogAnalyzer.DataStructures
{
    [Serializable]
    public class MentionedCountMatchDiffEntry
    {
        public int speakerId;
        public int mentionedPersonId;
        public string chapterId;
        public string serif;
        public string matchedRegex;
    }
}