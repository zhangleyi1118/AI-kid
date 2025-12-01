using UnityEngine;
using UnityEditor;
using DivineHeir.Core;

namespace DivineHeir.Editor
{
    /// <summary>
    /// 编辑器工具：创建活动数据库
    /// </summary>
    public class CreateActivityDatabase
    {
        [MenuItem("Divine Heir/Create Activity Database")]
        public static void CreateDatabase()
        {
            // 创建ActivityDatabase实例
            ActivityDatabase database = ScriptableObject.CreateInstance<ActivityDatabase>();
            
            // 初始化默认数据
            database.InitializeDefaultActivities();
            
            // 保存为资源文件
            string path = "Assets/Resources/ActivityDatabase.asset";
            AssetDatabase.CreateAsset(database, path);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            
            // 选中创建的资源
            EditorUtility.FocusProjectWindow();
            Selection.activeObject = database;
            
            Debug.Log($"ActivityDatabase 已创建并保存到: {path}");
        }
    }
}