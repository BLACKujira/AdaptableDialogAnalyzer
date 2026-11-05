using AdaptableDialogAnalyzer.Unity;
using System;
using System.Collections.Generic;

namespace AdaptableDialogAnalyzer.DataStructures
{
    /// <summary>
    /// 采样统计结果，主要用于发送给LLM进行检测
    /// </summary>
    [Serializable]
    public class MentionedCountSample
    {
        public int mentionedPersonId;
        public string mentionedPersonName;
        public List<MentionedCountSampleEntry> entries = new();

        public MentionedCountSample()
        {
        }

        public MentionedCountSample(int mentionedPersonId)
        {
            this.mentionedPersonId = mentionedPersonId;
            mentionedPersonName = GlobalConfig.CharacterDefinition[mentionedPersonId].Namae;
        }
    }
}