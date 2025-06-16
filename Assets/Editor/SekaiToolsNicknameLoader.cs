using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AdaptableDialogAnalyzer.Unity;
using System;
using SekaiTools.Count;

namespace AdaptableDialogAnalyzer.UnityEditor
{
    public class SekaiToolsNicknameLoader : EditorWindow
    {
        private string configPath;
        private string savePath = "Assets/Games/ProjectSekai/NicknameDefinition";

        public const string FOLDER_CFG = "NicknameCounter";
        public string ConfigFolder => Path.Combine(configPath, FOLDER_CFG);
        public string NicknameSetGlobalPath => Path.Combine(ConfigFolder, "NicknameSetGlobal.json");
        public string AmbiguityNicknameSetPath => Path.Combine(ConfigFolder, "AmbiguityNicknameSet.json");
        public string GetNicknameSetPath(int charId) => Path.Combine(ConfigFolder, $"NicknameSet_{charId:00}.json");

        [MenuItem("Window/AdaptableDialogAnalyzer/ProjectSekai/SekaiToolsNicknameLoader")]
        public static void ShowWindow()
        {
            SekaiToolsNicknameLoader window = GetWindow<SekaiToolsNicknameLoader>();
            window.titleContent = new GUIContent("SekaiToolsNicknameLoader");
            window.Show();
        }

        private void OnGUI()
        {
            GUILayout.Label("Character Definition", EditorStyles.boldLabel);
            configPath = EditorGUILayout.TextField("ConfigPath", configPath);
            savePath = EditorGUILayout.TextField("SavePath", savePath);

            if (!string.IsNullOrEmpty(configPath))
            {
                GUILayout.Space(10);
                if (GUILayout.Button("Generate"))
                {
                    Generate();
                }
            }
        }

        private void Generate()
        {
            if (!Directory.Exists(savePath))
                Directory.CreateDirectory(savePath);

            List<NicknameMapping> specificNicknameMappings = new List<NicknameMapping>();

            // 假设角色ID为1-26
            for (int i = 1; i <= 26; i++)
            {
                string path = GetNicknameSetPath(i);
                if (!File.Exists(path)) continue;

                NicknameSet nicknameSet = NicknameSet.LoadData(path);
                NicknameMapping mapping = nicknameSet.ToNicknameMapping(i);

                string assetPath = Path.Combine(savePath, $"NicknameMapping_{i:00}.asset");
                AssetDatabase.CreateAsset(mapping, assetPath);
                specificNicknameMappings.Add(mapping);
            }

            // 通用昵称
            NicknameMapping commonNicknameMapping = null;
            if (File.Exists(NicknameSetGlobalPath))
            {
                NicknameSet globalNicknameSet = NicknameSet.LoadData(NicknameSetGlobalPath);
                commonNicknameMapping = globalNicknameSet.ToNicknameMapping(-1);
                string commonMappingPath = Path.Combine(savePath, "NicknameMapping_Common.asset");
                AssetDatabase.CreateAsset(commonNicknameMapping, commonMappingPath);
            }

            // 歧义昵称
            //NicknameList unidentifiedNicknameList = null;
            //if (File.Exists(AmbiguityNicknameSetPath))
            //{
            //    NicknameSet ambiguitySet = NicknameSet.LoadData(AmbiguityNicknameSetPath);
            //    unidentifiedNicknameList = new NicknameList
            //    {
            //        mentionedPersonId = -1,
            //        nicknames = ambiguitySet.nicknameItems
            //            .Where(item => item != null)
            //            .SelectMany(item => item.nickNames)
            //            .Distinct()
            //            .ToList()
            //    };
            //}

            // 创建 NicknameDefinition
            NicknameDefinition nicknameDefinition = ScriptableObject.CreateInstance<NicknameDefinition>();

            // 使用反射赋值 private serialized fields
            SerializedObject so = new SerializedObject(nicknameDefinition);
            so.FindProperty("specificNicknameMappings").ClearArray();
            for (int i = 0; i < specificNicknameMappings.Count; i++)
            {
                so.FindProperty("specificNicknameMappings").InsertArrayElementAtIndex(i);
                so.FindProperty("specificNicknameMappings").GetArrayElementAtIndex(i).objectReferenceValue = specificNicknameMappings[i];
            }

            if (commonNicknameMapping != null)
            {
                so.FindProperty("commonNicknameMapping").objectReferenceValue = commonNicknameMapping;
            }

            //if (unidentifiedNicknameList != null)
            //{
            //    SerializedProperty unidentifiedListProp = so.FindProperty("unidentifiedNicknameList");
            //    unidentifiedListProp.managedReferenceValue = unidentifiedNicknameList;
            //}

            so.ApplyModifiedProperties();

            // 保存 NicknameDefinition
            string defPath = Path.Combine(savePath, "NicknameDefinition.asset");
            AssetDatabase.CreateAsset(nicknameDefinition, defPath);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("NicknameDefinition 生成完成！");
        }
    }
}
