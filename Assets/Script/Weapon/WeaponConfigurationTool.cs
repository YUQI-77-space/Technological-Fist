using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// 武器配置工具，用于在编辑器中保存武器配置
/// </summary>
public class WeaponConfigurationTool : MonoBehaviour
{
    [Header("预制体拖放区")]
    public GameObject weaponPrefab; // 当前配置的武器预制体
    
    private int _currentWeaponId = 0;
    private WeaponData _currentWeaponData;
    
    private void Start()
    {
        // 初始化武器数据库
        WeaponDatabase.Initialize();
    }
    
    /// <summary>
    /// 保存当前配置
    /// </summary>
    public void SaveWeaponConfiguration()
    {
        if (weaponPrefab == null) 
        {
            Debug.LogWarning("没有要保存的武器预制体");
            return;
        }
        
        // 获取武器的路径名
        string prefabName = weaponPrefab.name;
        int weaponId = 0;
        
        // 根据预制体名称确定武器ID
        if (prefabName.Contains("Axe"))
        {
            weaponId = 1;
        }
        else if (prefabName.Contains("Mace"))
        {
            weaponId = 2;
        }
        else if (prefabName.Contains("Spear"))
        {
            weaponId = 3;
        }
        
        if (weaponId == 0)
        {
            Debug.LogError("无法识别武器类型: " + prefabName);
            return;
        }
        
        // 获取当前武器数据
        _currentWeaponData = WeaponDatabase.GetWeaponData(weaponId);
        if (_currentWeaponData == null)
        {
            _currentWeaponData = new WeaponData(weaponId, prefabName, "Weapons/" + prefabName);
        }
        
        // 更新位置和旋转信息
        _currentWeaponData.positionOffset = weaponPrefab.transform.localPosition;
        _currentWeaponData.rotationOffset = weaponPrefab.transform.localEulerAngles;
        
        // 保存到数据库
        WeaponDatabase.UpdateWeaponData(_currentWeaponData);
        
        Debug.Log("武器 " + prefabName + " 的配置已保存");
    }
    
#if UNITY_EDITOR
    /// <summary>
    /// 在Inspector中绘制自定义UI
    /// </summary>
    [CustomEditor(typeof(WeaponConfigurationTool))]
    public class WeaponConfigurationToolEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            
            WeaponConfigurationTool tool = (WeaponConfigurationTool)target;
            
            EditorGUILayout.Space();
            EditorGUILayout.HelpBox("1. 在场景中调整武器预制体的位置和旋转", MessageType.Info);
            EditorGUILayout.HelpBox("2. 将调整好的预制体拖拽到上方的预制体拖放区", MessageType.Info);
            EditorGUILayout.HelpBox("3. 点击下方按钮保存配置", MessageType.Info);
            
            EditorGUILayout.Space();
            if (GUILayout.Button("保存当前配置"))
            {
                tool.SaveWeaponConfiguration();
                EditorUtility.SetDirty(tool);
            }
        }
    }
#endif
} 