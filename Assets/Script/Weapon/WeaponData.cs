using UnityEngine;

/// <summary>
/// 武器数据类，用于存储单个武器的属性信息
/// </summary>
[System.Serializable]
public class WeaponData
{
    public int id;                    // 武器ID
    public string name;               // 武器名称
    public string prefabPath;         // 预制体路径
    public Vector3 positionOffset;    // 位置偏移
    public Vector3 rotationOffset;    // 旋转角度偏移
    public float attackPower;         // 攻击力（预留）

    public WeaponData()
    {
        id = 0;
        name = "空手";
        prefabPath = "";
        positionOffset = Vector3.zero;
        rotationOffset = Vector3.zero;
        attackPower = 0;
    }

    public WeaponData(int id, string name, string prefabPath)
    {
        this.id = id;
        this.name = name;
        this.prefabPath = prefabPath;
        positionOffset = Vector3.zero;
        rotationOffset = Vector3.zero;
        attackPower = id * 5; // 简单设置攻击力，可以根据需求调整
    }
} 