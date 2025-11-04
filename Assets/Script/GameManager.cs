using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 游戏管理器，负责初始化游戏系统
/// </summary>
public class GameManager : MonoBehaviour
{
    private static GameManager _instance;
    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject go = new GameObject("GameManager");
                _instance = go.AddComponent<GameManager>();
                DontDestroyOnLoad(go);
            }
            return _instance;
        }
    }

    [Header("系统设置")]
    public bool useNewInputSystem = true;

    private InputManager _inputManager;

    private void Awake()
    {
        // 单例检查
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);

        // 初始化输入系统
        _inputManager = InputManager.Instance;
        Debug.Log("游戏管理器初始化完成");
    }

    private void Start()
    {
        // 添加场景加载事件监听
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        // 移除场景加载事件监听
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log($"场景 {scene.name} 已加载，初始化系统...");
        
        // 确保输入管理器已初始化
        if (_inputManager == null)
        {
            _inputManager = InputManager.Instance;
        }
    }
} 