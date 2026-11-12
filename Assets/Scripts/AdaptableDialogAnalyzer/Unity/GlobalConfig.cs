using UnityEngine;

namespace AdaptableDialogAnalyzer.Unity
{
    public class GlobalConfig : MonoBehaviour
    {
        public CharacterDefinition characterDefinition;
        public NicknameDefinition nicknameDefinition;
        public Language language;

        public static CharacterDefinition CharacterDefinition => Instance.characterDefinition;
        public static NicknameDefinition NicknameDefinition => Instance.nicknameDefinition;
        // 语言切换是后期加上去的，大部分窗口和视图并不会做出改变，仅用于本地化新的View
        public static Language Language => Instance.language;

        private static GlobalConfig instance;
        public static GlobalConfig Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindObjectOfType<GlobalConfig>();

                    if (instance == null)
                    {
                        // 如果场景中不存在 GlobalConfig 实例，则报个错
                        Debug.LogError("不存在GlobalConfig实例，请创建一个gameobject并挂载GlobalConfig脚本");
                    }
                }

                return instance;
            }
        }

        /// <summary>
        /// 提前初始化已获得实例
        /// </summary>
        public static void ForceInitialize()
        {
            _ = Instance;
        }
    }
}