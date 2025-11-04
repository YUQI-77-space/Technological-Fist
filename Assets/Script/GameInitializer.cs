using UnityEngine;

/// <summary>
/// 游戏初始化器，放置在场景中用于初始化游戏系统
/// </summary>
public class GameInitializer : MonoBehaviour
{
    [Header("系统设置")]
    public bool useNewInputSystem = true;
    public bool showDebugLogs = true;

    private void Awake()
    {
        // 初始化游戏管理器
        GameManager gameManager = GameManager.Instance;
        
        // 初始化输入管理器
        InputManager inputManager = InputManager.Instance;
        
        if (showDebugLogs)
        {
            Debug.Log("游戏系统初始化完成");
            Debug.Log($"使用新输入系统: {useNewInputSystem}");
        }
    }
} 