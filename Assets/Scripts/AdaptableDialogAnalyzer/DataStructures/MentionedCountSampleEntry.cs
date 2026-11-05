using System;

namespace AdaptableDialogAnalyzer.DataStructures
{
    [Serializable]
    public class MentionedCountSampleEntry
    {
        public int speakerId;
        public string chapterId;
        public string serif;
        public string matchedRegex;
    }
}