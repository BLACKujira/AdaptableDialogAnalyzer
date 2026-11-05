using AdaptableDialogAnalyzer.DataStructures;
using System.Collections.Generic;
using UnityEngine;

namespace AdaptableDialogAnalyzer.Unity
{
    public class GenerateMentionedCountSample : TaskWindow
    {
        [Header("Components")]
        public MentionedCountManagerLoader mentionedCountManagerLoader;
        [Header("Settings")]
        public int speakerIdMin;
        public int speakerIdMax;
        public int mentionedPersonIdMin;
        public int mentionedPersonIdMax;
        public int samplePerSpeaker = 20;
        [Header("Save")]
        public string saveFolder;

        List<MentionedCountSample> samples;

        private void Start()
        {
            Generate();
        }

        private void Generate()
        {
            for (int mentionedPersonId = mentionedPersonIdMin; mentionedPersonId <= mentionedPersonIdMax; mentionedPersonId++)
            {
                MentionedCountSample sample = new(mentionedPersonId);
                for (int speakerId = speakerIdMin; speakerId <= speakerIdMax; speakerId++)
                {
                }
                samples.Add(sample);
            }

            Priority = 1;
            Progress = "完成";
        }
    }
}