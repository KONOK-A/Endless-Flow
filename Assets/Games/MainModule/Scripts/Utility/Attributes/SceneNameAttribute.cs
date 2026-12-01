using System;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

namespace Games.MainModule.Scripts.Utility.CustomAttribute
{
    /// <summary>
    /// 显示场景名字选择列表的自定义属性特性
    /// </summary>
    public class SceneNameAttribute : PropertyAttribute
    {
    
    }

#if UNITY_EDITOR

    [CustomPropertyDrawer(typeof(SceneNameAttribute))]
    public class SceneNameDrawer : PropertyDrawer
    {
        /// <summary>
        /// 选择的场景序号
        /// </summary>
        private int sceneIndex = -1;
        private GUIContent[] sceneNames;
        private readonly string[] scenePathSplit = { "/", ".unity" };
    
        public override void OnGUI(Rect position,SerializedProperty property,GUIContent label)
        {
            if (EditorBuildSettings.scenes.Length == 0)
            {
                GetSceneNameArray(property);
                return;
            }
            if(sceneIndex == -1)
                GetSceneNameArray(property);

            int oldIndex = sceneIndex;
            //Popup 返回 The index of the option that has been selected by the user.
            sceneIndex = EditorGUI.Popup(position, label, sceneIndex, sceneNames);
            if (oldIndex != sceneIndex)
            {
                property.stringValue = sceneNames[sceneIndex].text;
            }

        }

        private void GetSceneNameArray(SerializedProperty property)
        {
            var scenes = EditorBuildSettings.scenes;
        
            //初始化
            sceneNames = new GUIContent[scenes.Length];
            for(int i = 0;i <　sceneNames.Length;i++)
            {
                string path = scenes[i].path;
                var splitPath = path.Split(scenePathSplit, StringSplitOptions.RemoveEmptyEntries);
                string sceneName = string.Empty;
                sceneName = splitPath.Length > 0 ? splitPath[^1] : "(Deleted Scene)";

                sceneNames[i] = new GUIContent(sceneName);
            }

            if (scenes.Length == 0)
            {
                sceneNames = new[] { new GUIContent("Check Your Build Settings") };
            }

            if (!string.IsNullOrEmpty(property.stringValue))
            {
                bool nameFound = false;
                for (int i = 0; i < sceneNames.Length; i++)
                {
                    if (sceneNames[i].text == property.stringValue)
                    {
                        sceneIndex = i;
                        nameFound = true;
                        break;
                    }

                    if (!nameFound)
                    {
                        sceneIndex = 0;
                    }
                }
            }
            else
            {
                sceneIndex = 0;
            }

            property.stringValue = sceneNames[sceneIndex].text;
        }
    }

#endif
}