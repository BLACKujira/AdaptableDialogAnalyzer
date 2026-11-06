using System;
using System.Collections.Generic;

namespace AdaptableDialogAnalyzer.DataStructures
{
    [Serializable]
    public class MentionedCountDiff
    {
        public List<MentionedCountChangeEntry> countChanges = new();
        public List<MentionedCountMatchDiffEntry> addedMatches = new();
        public List<MentionedCountMatchDiffEntry> removedMatches = new();

        public void Sort()
        {
            countChanges.Sort((a, b) => a.countDelta.CompareTo(b.countDelta));
            addedMatches.Sort((a, b) => a.mentionedPersonId.CompareTo(b.mentionedPersonId));
            removedMatches.Sort((a, b) => a.mentionedPersonId.CompareTo(b.mentionedPersonId));
        }

        public void AddCountChange(int speakerId, int mentionedPersonId, int oldCount, int newCount)
        {
            countChanges.Add(new MentionedCountChangeEntry()
            {
                speakerId = speakerId,
                mentionedPersonId = mentionedPersonId,
                oldCount = oldCount,
                newCount = newCount,
                countDelta = newCount - oldCount
            });
        }

        public void AddAddedMatch(int speakerId, int mentionedPersonId, string chapterId, string serif, string matchedRegex)
        {
            addedMatches.Add(new MentionedCountMatchDiffEntry()
            {
                speakerId = speakerId,
                mentionedPersonId = mentionedPersonId,
                chapterId = chapterId,
                serif = serif,
                matchedRegex = matchedRegex
            });
        }

        public void AddRemovedMatch(int speakerId, int mentionedPersonId, string chapterId, string serif, string matchedRegex)
        {
            removedMatches.Add(new MentionedCountMatchDiffEntry()
            {
                speakerId = speakerId,
                mentionedPersonId = mentionedPersonId,
                chapterId = chapterId,
                serif = serif,
                matchedRegex = matchedRegex
            });
        }
    }
}