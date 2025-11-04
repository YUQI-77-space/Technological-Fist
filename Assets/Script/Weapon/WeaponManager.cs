using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// 武器管理器，用于控制武器的装备和切换
/// </summary>
public class WeaponManager : MonoBehaviour
{
    [Header("武器持有者")]
    public Transform weaponHolder; // 武器挂载点

    [Header("武器设置")]
    public int currentWeaponId = 0; // 当前装备的武器ID
    public float switchSpeed = 0.1f; // 切换武器的速度（仅用于防止快速连续切换）

    [Header("武器配置工具")]
    public GameObject weaponPrefab; // 当前用于配置的武器预制体

    private GameObject _currentWeaponObject; // 当前实例化的武器对象
    private bool _isSwitching = false; // 是否正在切换武器
    private Dictionary<int, GameObject> _weaponObjects = new Dictionary<int, GameObject>(); // 缓存武器对象
    private PlayerController _playerController; // 玩家控制器引用

    private void Awake()
    {
        // 初始化武器数据库
        WeaponDatabase.Initialize();
        
        // 获取PlayerController引用
        _playerController = GetComponent<PlayerController>();
    }
    
    private void Start()
    {
        // 初始化武器持有者
        if (weaponHolder == null)
        {
            weaponHolder = transform.Find("WeaponHolder");
            if (weaponHolder == null)
            {
                GameObject holder = new GameObject("WeaponHolder");
                holder.transform.parent = transform;
                holder.transform.localPosition = new Vector3(0, 0, 0);
                holder.transform.localRotation = Quaternion.identity;
                weaponHolder = holder.transform;
            }
        }

        // 初始装备空手
        EquipWeapon(currentWeaponId);
    }
    
    private void Update()
    {
        // 开发模式下的武器配置保存
        if (weaponPrefab != null && Input.GetKeyDown(KeyCode.S))
        {
            SaveWeaponConfiguration();
        }
        
        // 注意：武器切换输入检测现在由PlayerController处理
    }
    
    /// <summary>
    /// 切换到指定ID的武器（供PlayerController调用）
    /// </summary>
    /// <param name="weaponId">要切换到的武器ID</param>
    public void SwitchWeapon(int weaponId)
    {
        // 确保武器ID在有效范围内(0-3)
        if (weaponId < 0 || weaponId > 3)
        {
            Debug.LogWarning("尝试切换到无效的武器ID: " + weaponId);
            return;
        }
        
        // 如果目标与当前相同，不进行切换
        if (weaponId == currentWeaponId)
        {
            return;
        }
        
        // 如果已经在切换中且超过3秒，则强制重置状态
        if (_isSwitching)
        {
            StopAllCoroutines(); // 停止所有协程
        }
        
        _isSwitching = true;
        
        // 装备新武器
        EquipWeapon(weaponId);
        
        // 短暂延迟后重置切换状态，并添加超时保护
        StartCoroutine(ResetSwitchingStateWithTimeout());
    }
    
    /// <summary>
    /// 带超时保护的重置武器切换状态协程
    /// </summary>
    private IEnumerator ResetSwitchingStateWithTimeout()
    {
        // 正常延迟
        yield return new WaitForSeconds(switchSpeed);
        _isSwitching = false;
        
        // 添加超时保护，确保状态不会永久锁死
        if (_isSwitching)
        {
            yield return new WaitForSeconds(2.0f);
            if (_isSwitching)
            {
                _isSwitching = false;
                Debug.LogWarning("切换状态超时，强制重置");
            }
        }
    }
    
    /// <summary>
    /// 强制重置武器切换状态（供PlayerController调用）
    /// </summary>
    public void ForceResetSwitchingState()
    {
        _isSwitching = false;
    }
    
    /// <summary>
    /// 检查是否装备了武器（非空手状态）
    /// </summary>
    /// <returns>如果装备了武器返回true，空手状态返回false</returns>
    public bool HasWeaponEquipped()
    {
        // 武器ID为0表示空手状态
        return currentWeaponId != 0 && _currentWeaponObject != null && _currentWeaponObject.activeSelf;
    }
    
    /// <summary>
    /// 装备指定ID的武器
    /// </summary>
    private void EquipWeapon(int weaponId)
    {
        // 卸下当前武器
        if (_currentWeaponObject != null)
        {
            _currentWeaponObject.SetActive(false);
        }
        
        currentWeaponId = weaponId;
        
        // 如果是空手状态，只需要确保武器对象为空并正确设置状态
        if (weaponId == 0)
        {
            _currentWeaponObject = null; // 确保当前武器对象为空
            return;
        }
        
        // 获取武器数据
        WeaponData weaponData = WeaponDatabase.GetWeaponData(weaponId);
        if (weaponData == null)
        {
            Debug.LogError("找不到ID为 " + weaponId + " 的武器数据");
            return;
        }
        
        // 检查是否已缓存该武器对象
        if (_weaponObjects.TryGetValue(weaponId, out GameObject weaponObject))
        {
            _currentWeaponObject = weaponObject;
            _currentWeaponObject.SetActive(true);
            return;
        }
        
        // 加载并实例化武器预制体
        GameObject weaponPrefab = Resources.Load<GameObject>(weaponData.prefabPath);
        if (weaponPrefab == null)
        {
            Debug.LogError("找不到武器预制体: " + weaponData.prefabPath);
            return;
        }
        
        // 实例化武器并应用位置和旋转偏移
        GameObject weapon = Instantiate(weaponPrefab, weaponHolder);
        weapon.transform.localPosition = weaponData.positionOffset;
        weapon.transform.localEulerAngles = weaponData.rotationOffset;
        
        // 缓存武器对象
        _weaponObjects[weaponId] = weapon;
        _currentWeaponObject = weapon;
    }
    
    /// <summary>
    /// 动画事件接收器 - 处理拔出武器的动画事件
    /// </summary>
    public void AnimEvent_DrawWeapon()
    {
        // 确保当前武器已经正确装备
        if (currentWeaponId > 0 && (_currentWeaponObject == null || !_currentWeaponObject.activeSelf))
        {
            EquipWeapon(currentWeaponId);
        }
    }
    
    /// <summary>
    /// 保存当前武器的配置信息
    /// </summary>
    public void SaveWeaponConfiguration()
    {
        if (weaponPrefab == null) return;
        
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
        WeaponData weaponData = WeaponDatabase.GetWeaponData(weaponId);
        if (weaponData == null)
        {
            weaponData = new WeaponData(weaponId, prefabName, "Weapons/" + prefabName);
        }
        
        // 更新位置和旋转信息
        weaponData.positionOffset = weaponPrefab.transform.localPosition;
        weaponData.rotationOffset = weaponPrefab.transform.localEulerAngles;
        
        // 保存到数据库
        WeaponDatabase.UpdateWeaponData(weaponData);
        
        Debug.Log("武器 " + prefabName + " 的配置已保存");
    }

    /// <summary>
    /// 动画事件接收器 - 处理收起武器的动画事件
    /// </summary>
    public void AnimEvent_SheathWeapon()
    {
        // 确保已切换到空手状态
        if (currentWeaponId != 0)
        {
            currentWeaponId = 0;
            _currentWeaponObject = null;
        }
        
        // 重置切换状态，确保下次可以正常切换
        _isSwitching = false;
    }
}