using UnityEngine;
using System.Collections.Generic;
using System.IO;

/// <summary>
/// 武器数据库，用于管理所有武器的数据
/// </summary>
public class WeaponDatabase
{
    [System.Serializable]
    public class SerializableWeaponDatabase
    {
        public List<WeaponData> weapons = new List<WeaponData>();
    }

    private static SerializableWeaponDatabase _database;
    private static string _filePath;

    /// <summary>
    /// 初始化武器数据库
    /// </summary>
    public static void Initialize()
    {
        _filePath = Path.Combine(Application.persistentDataPath, "WeaponDatabase.json");
        LoadDatabase();
        
        // 如果数据库为空，则创建默认武器
        if (_database.weapons.Count == 0)
        {
            CreateDefaultWeapons();
        }
    }

    /// <summary>
    /// 创建默认武器数据
    /// </summary>
    private static void CreateDefaultWeapons()
    {
        _database = new SerializableWeaponDatabase();
        
        // 添加默认武器 - 空手
        WeaponData emptyHand = new WeaponData();
        _database.weapons.Add(emptyHand);
        
        // 添加单手斧
        WeaponData axe = new WeaponData(1, "单手斧", "Weapons/Axe1H_Epic");
        _database.weapons.Add(axe);
        
        // 添加单手狼牙棒
        WeaponData mace = new WeaponData(2, "单手狼牙棒", "Weapons/Mace1H_Epic");
        _database.weapons.Add(mace);
        
        // 添加单手矛
        WeaponData spear = new WeaponData(3, "单手矛", "Weapons/Spear1H_Epic");
        _database.weapons.Add(spear);
        
        SaveDatabase();
    }

    /// <summary>
    /// 加载武器数据库
    /// </summary>
    public static void LoadDatabase()
    {
        if (_database == null)
        {
            _database = new SerializableWeaponDatabase();
        }
        
        if (File.Exists(_filePath))
        {
            string json = File.ReadAllText(_filePath);
            _database = JsonUtility.FromJson<SerializableWeaponDatabase>(json);
            Debug.Log("武器数据库已加载");
        }
        else
        {
            Debug.Log("未找到武器数据库，将创建新的数据库");
            _database = new SerializableWeaponDatabase();
        }
    }

    /// <summary>
    /// 保存武器数据库
    /// </summary>
    public static void SaveDatabase()
    {
        string json = JsonUtility.ToJson(_database, true);
        File.WriteAllText(_filePath, json);
        Debug.Log("武器数据库已保存到: " + _filePath);
    }

    /// <summary>
    /// 更新武器数据
    /// </summary>
    public static void UpdateWeaponData(WeaponData weapon)
    {
        for (int i = 0; i < _database.weapons.Count; i++)
        {
            if (_database.weapons[i].id == weapon.id)
            {
                _database.weapons[i] = weapon;
                SaveDatabase();
                return;
            }
        }
        
        // 如果找不到武器，则添加新的
        _database.weapons.Add(weapon);
        SaveDatabase();
    }

    /// <summary>
    /// 获取武器数据
    /// </summary>
    public static WeaponData GetWeaponData(int id)
    {
        foreach (var weapon in _database.weapons)
        {
            if (weapon.id == id)
            {
                return weapon;
            }
        }
        
        Debug.LogWarning("找不到ID为 " + id + " 的武器数据");
        return null;
    }

    /// <summary>
    /// 获取所有武器数据
    /// </summary>
    public static List<WeaponData> GetAllWeapons()
    {
        return _database.weapons;
    }
} 