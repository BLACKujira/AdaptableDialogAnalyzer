using AdaptableDialogAnalyzer.DataStructures;
using AdaptableDialogAnalyzer.Games.ProjectSekai;
using System;
using System.Collections.Generic;

namespace SekaiTools.Count
{
    [Serializable]
    public abstract class NicknameCountMatrix
    {
        public StoryType storyType;
        public long publishedAt;
        public NicknameCountRow[] nicknameCountRows;
        public List<AmbiguitySerifSet> ambiguitySerifSets = new();

        public NicknameCountMatrix(StoryType storyType, long publishedAt)
        {
            this.storyType = storyType;
            this.publishedAt = publishedAt;
            nicknameCountRows = new NicknameCountRow[27];
            for (int i = 1; i < 27; i++)
            {
                nicknameCountRows[i] = new NicknameCountRow();
            }
        }

        public NicknameCountGrid this[int talkerId, int nameId] => nicknameCountRows[talkerId].nicknameCountGrids[nameId];
        public NicknameCountRow this[int talkerId] => nicknameCountRows[talkerId];

        public void LoadDataFrom(MentionedCountMatrix source)
        {
            for (int speakerId = 1; speakerId < 27; speakerId++)
            {
                for (int mentionedPersonId = 1; mentionedPersonId < 27; mentionedPersonId++)
                {
                    MentionedCountGrid sourceGrid = source[speakerId, mentionedPersonId];
                    if (sourceGrid != null)
                    {
                        this[speakerId, mentionedPersonId].matchedIndexes.AddRange(sourceGrid.matchedIndexes);
                    }
                }
            }

            foreach (var talkSnippet in source.Chapter.GetTalkSnippets())
            {
                if (talkSnippet.speakerId > 0 & talkSnippet.speakerId < 27)
                {
                    this[talkSnippet.speakerId].serifCount.Add(talkSnippet.refIdx);
                }
            }

            foreach (var unidentifiedMentions in source.unidentifiedMentionsList)
            {
                ambiguitySerifSets.Add(AmbiguitySerifSet.ConvertFrom(unidentifiedMentions));
            }
        }
    }
}