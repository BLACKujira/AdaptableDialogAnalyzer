using AdaptableDialogAnalyzer.Games.ProjectSekai;
using UnityEngine;

namespace AdaptableDialogAnalyzer.Unity
{
    /// <summary>
    /// 作为Scenario读取TextAsset（除了虚拟演唱会和系统语音之外的基本都是Scenario）
    /// </summary>
    public class SimpleChapterLoader_TextAsset_ProjectSekai_Scenario : SimpleChapterLoader
    {
        public ProjectSekai_MasterLoader masterLoader;
        [Header("Data")]
        public TextAsset textAsset;


        public override Chapter GetChapter() => Chapter_ProjectSekai_Scenario.LoadText(textAsset.text, masterLoader);
    }
}