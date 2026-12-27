using AdaptableDialogAnalyzer.DataStructures;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace AdaptableDialogAnalyzer.Unity
{
    /// <summary>
    /// 单角色模式选择器
    /// </summary>
    public class ChapterSelectorOneToOne : ChapterSelector
    {
        public Toggle togHideUnmatched;
        [Header("Prefabs")]
        public Window dialogueEditorPrefab;
        [Header("RunTime")]
        public string outputFolder;

        int speakerId;
        int mentionedPersonId;

        public void Initialize(MentionedCountManager mentionedCountManager, int speakerId, int mentionedPersonId)
        {
            this.speakerId = speakerId;
            this.mentionedPersonId = mentionedPersonId;

            togHideUnmatched.onValueChanged.AddListener((value) =>
            {
                Refresh();
            });

            base.Initialize(mentionedCountManager);
        }

        protected override List<CountMatrix> FilterCountMatrices(List<CountMatrix> countMatrices)
        {
            countMatrices = countMatrices.Where(cm => cm is MentionedCountMatrix mcm && mcm[speakerId] != null && mcm[speakerId].serifCount > 0).ToList();

            if (togHideUnmatched.isOn)
            {
                countMatrices = countMatrices.Where(cm => cm is MentionedCountMatrix mcm && mcm[speakerId, mentionedPersonId] != null && mcm[speakerId, mentionedPersonId].Count > 0).ToList();
            }

            return countMatrices;
        }

        protected override string GetTip()
        {
            return $"选择剧情 | 单角色模式 | {GlobalConfig.CharacterDefinition[speakerId].name} | {GlobalConfig.CharacterDefinition[mentionedPersonId].name}";
        }

        protected override void InitializeChapterItem(CountMatrix countMatrix, ChapterSelector_ChapterItem chapterItem)
        {
            MentionedCountMatrix mentionedCountMatrix = countMatrix as MentionedCountMatrix;

            Vector2Int vector2Int = new Vector2Int(mentionedPersonId, mentionedCountMatrix[speakerId, mentionedPersonId]?.Count ?? 0);

            if (vector2Int.y > 0) chapterItem.SetData(countMatrix.chapterInfo, mentionedCountMatrix[speakerId].serifCount, vector2Int);
            else chapterItem.SetData(countMatrix.chapterInfo, mentionedCountMatrix[speakerId].serifCount);

            chapterItem.button.onClick.AddListener(() =>
            {
                MentionCountDialogueEditorOneToOne dialogueEditor = window.OpenWindow<MentionCountDialogueEditorOneToOne>(dialogueEditorPrefab);
                dialogueEditor.Initialize(mentionedCountMatrix, speakerId, mentionedPersonId);
                dialogueEditor.window.OnClose.AddListener(() => Refresh());
            });
        }

        public void OutputMatchedSerifs()
        {
            if (string.IsNullOrEmpty(outputFolder))
            {
                Debug.LogError("请填写输出文件夹");
                return;
            }

            if (CountManager is MentionedCountManager mentionedCountManager)
            {
                mentionedCountManager.OutputMatchedSerifs(speakerId, mentionedPersonId, outputFolder);
            }
            else
            {
                Debug.LogError("CountManager is not MentionedCountManager");
            }
        }
    }
}