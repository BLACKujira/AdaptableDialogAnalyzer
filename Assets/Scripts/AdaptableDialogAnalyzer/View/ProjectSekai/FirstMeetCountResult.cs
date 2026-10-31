using System;
using System.Collections.Generic;

namespace AdaptableDialogAnalyzer.View.ProjectSekai
{
    [Serializable]
    public class FirstMeetCountResult
    {
        public int characterId;
        public List<FirstMeetCountResultEntry> entries = new();
    }

    [Serializable]
    public class FirstMeetCountResultEntry
    {
        public int meetCharacterId;
        public FirstMeetCountResultChapterInfo selectedEvidence;
        public FirstMeetCountResultChapterInfo firstMentioned;
        public FirstMeetCountResultChapterInfo firstAdjacent;
        public FirstMeetCountResultChapterInfo firstCoAppeared;
        public string firstCoBonus;
    }

    [Serializable]
    public class FirstMeetCountResultChapterInfo
    {
        public string eventID;
        public string chapterID;
        public string chapterType;
    }
}
