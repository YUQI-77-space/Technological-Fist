using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 屏幕交互管理器
/// 用于管理屏幕空间的交互UI和交互逻辑
/// </summary>
public class ScreenInteractionManager : MonoBehaviour
{
    [Header("交互设置")]
    public KeyCode interactionKey = KeyCode.E;  // 交互按键
    public float detectionRadius = 5f;  // 检测半径
    public float maxDetectionDistance = 10f;  // 最大检测距离
    public float detectionConeAngle = 30f;  // 检测锥角度
    public LayerMask interactableLayers;  // 可交互层
    public LayerMask obstacleLayers;  // 障碍物层
    public float detectionInterval = 0.1f;  // 检测间隔（秒）
    
    [Header("UI设置")]
    public ScreenSpaceInteractionUI interactionUI;  // 交互UI
    public Sprite keyIconSprite;  // 按键图标
    public string keyText = "E";  // 按键文本
    
    [Header("调试设置")]
    public bool debugMode = false;  // 调试模式
    
    [Header("输入系统")]
    private InputManager inputManager; // 输入管理器引用
    private bool useNewInputSystem = true; // 是否使用新输入系统
    
    private Camera _mainCamera;  // 主相机
    private InteractableObject _currentTarget;  // 当前目标
    private float _detectionTimer;  // 检测计时器
    
    // 缓存变量，减少GC压力
    private Collider[] _colliderResults = new Collider[10];  // 预分配碰撞体数组
    private int _colliderCount;  // 实际碰撞体数量
    
    private void Start()
    {
        // 获取主相机
        _mainCamera = Camera.main;
        if (_mainCamera == null)
        {
            Debug.LogError("未找到主相机！");
            enabled = false;
            return;
        }
        
        // 检查交互UI
        if (interactionUI == null)
        {
            Debug.LogError("未设置交互UI！请在Inspector中设置。");
            enabled = false;
            return;
        }
        
        // 设置按键图标和文本
        interactionUI.SetKeyIcon(keyIconSprite);
        interactionUI.SetKeyText(keyText);
        
        // 初始状态隐藏UI
        interactionUI.HideImmediately();
        
        // 初始化检测计时器
        _detectionTimer = 0f;
        
        // 获取或创建输入管理器
        inputManager = InputManager.Instance;
        
        // 订阅输入事件
        if (useNewInputSystem && inputManager != null)
        {
            inputManager.OnInteract += HandleInteractInput;
            if (debugMode) Debug.Log("已订阅输入管理器交互事件");
        }
    }
    
    private void OnDestroy()
    {
        // 取消订阅输入事件
        if (inputManager != null)
        {
            inputManager.OnInteract -= HandleInteractInput;
        }
    }
    
    private void Update()
    {
        // 按固定间隔检测可交互物体
        _detectionTimer -= Time.deltaTime;
        if (_detectionTimer <= 0f)
        {
            DetectInteractables();
            _detectionTimer = detectionInterval;
        }
        
        // 处理交互输入（仅在不使用新输入系统时）
        if (!useNewInputSystem && Input.GetKeyDown(interactionKey) && _currentTarget != null)
        {
            PerformInteraction();
        }
    }
    
    /// <summary>
    /// 执行交互操作（由InputManager调用）
    /// </summary>
    public void PerformInteraction()
    {
        if (_currentTarget != null)
        {
            float distance = Vector3.Distance(transform.position, _currentTarget.transform.position);
            if (distance <= _currentTarget.GetInteractionDistance())
            {
                _currentTarget.Interact();
                if (debugMode) Debug.Log($"与 {_currentTarget.name} 交互");
            }
        }
    }
    
    /// <summary>
    /// 处理交互输入事件
    /// </summary>
    private void HandleInteractInput()
    {
        PerformInteraction();
    }
    
    /// <summary>
    /// 检测可交互物体
    /// </summary>
    private void DetectInteractables()
    {
        InteractableObject bestTarget = null;
        float bestScore = float.MinValue;
        
        // 使用非分配方式的球形检测查找附近物体
        _colliderCount = Physics.OverlapSphereNonAlloc(transform.position, detectionRadius, _colliderResults, interactableLayers);
        
        for (int i = 0; i < _colliderCount; i++)
        {
            Collider collider = _colliderResults[i];
            InteractableObject interactable = collider.GetComponent<InteractableObject>();
            if (interactable != null && interactable.isInteractable)
            {
                // 计算到目标的方向和距离
                Vector3 directionToTarget = interactable.transform.position - transform.position;
                float distanceToTarget = directionToTarget.magnitude;
                
                // 如果超出最大检测距离，跳过
                if (distanceToTarget > maxDetectionDistance)
                {
                    continue;
                }
                
                // 计算视线夹角
                float angle = Vector3.Angle(_mainCamera.transform.forward, directionToTarget);
                
                // 如果在检测锥内
                if (angle <= detectionConeAngle)
                {
                    // 检查视线
                    bool inSight = true;
                    RaycastHit hit;
                    if (Physics.Raycast(_mainCamera.transform.position, directionToTarget.normalized, 
                        out hit, distanceToTarget, obstacleLayers))
                    {
                        // 如果射线击中的不是目标，则目标被遮挡
                        if (hit.transform != interactable.transform)
                        {
                            inSight = false;
                        }
                    }
                    
                    // 如果在视线内
                    if (inSight)
                    {
                        // 计算得分 (距离越近、角度越小得分越高)
                        float distanceScore = 1.0f - (distanceToTarget / maxDetectionDistance);
                        float angleScore = 1.0f - (angle / detectionConeAngle);
                        
                        float totalScore = distanceScore * 0.5f + angleScore * 0.5f;
                        
                        // 更新最佳目标
                        if (totalScore > bestScore)
                        {
                            bestScore = totalScore;
                            bestTarget = interactable;
                        }
                    }
                    
                    // 调试绘制
                    if (debugMode)
                    {
                        Debug.DrawLine(transform.position, interactable.transform.position, 
                            inSight ? Color.green : Color.red, detectionInterval);
                    }
                }
            }
        }
        
        // 更新当前目标和UI
        if (bestTarget != _currentTarget)
        {
            _currentTarget = bestTarget;
            
            if (_currentTarget != null)
            {
                // 显示交互UI
                interactionUI.ShowPrompt(true, _currentTarget.GetPromptText());
            }
            else
            {
                // 隐藏交互UI
                interactionUI.ShowPrompt(false);
            }
        }
    }
    
    private void OnDrawGizmos()
    {
        if (!debugMode) return;
        
        // 绘制检测范围
        Gizmos.color = new Color(0, 1, 1, 0.2f);
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
        
        // 绘制检测锥
        if (_mainCamera != null)
        {
            Vector3 forward = _mainCamera.transform.forward;
            Quaternion leftRayRotation = Quaternion.AngleAxis(-detectionConeAngle, Vector3.up);
            Quaternion rightRayRotation = Quaternion.AngleAxis(detectionConeAngle, Vector3.up);
            Vector3 leftRayDirection = leftRayRotation * forward;
            Vector3 rightRayDirection = rightRayRotation * forward;
            
            Gizmos.color = new Color(1, 1, 0, 0.5f);
            Gizmos.DrawRay(transform.position, leftRayDirection * maxDetectionDistance);
            Gizmos.DrawRay(transform.position, rightRayDirection * maxDetectionDistance);
            Gizmos.DrawRay(transform.position, forward * maxDetectionDistance);
        }
    }
} 