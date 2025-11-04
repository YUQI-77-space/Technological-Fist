using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("跟随设置")]
    public Transform target;            // 跟随的目标（玩家）
    public float followDistance = 5.0f; // 相机距离目标的距离
    public float followHeight = 2.0f;   // 相机高于目标的高度
    public float followSpeed = 5.0f;    // 相机跟随速度
    
    [Header("视角控制")]
    public float rotationSpeed = 3.0f;  // 视角旋转速度
    public float minVerticalAngle = -30.0f; // 最小垂直角度
    public float maxVerticalAngle = 60.0f;  // 最大垂直角度
    public float gamepadRotationSpeed = 150.0f; // 手柄旋转速度
    public float mouseSensitivity = 0.5f; // 鼠标灵敏度系数
    
    [Header("碰撞检测")]
    public float collisionOffset = 0.3f;  // 碰撞检测偏移量
    public LayerMask collisionLayers;     // 碰撞检测层
    
    [Header("平滑设置")]
    public float positionSmoothDamp = 0.1f; // 位置平滑时间
    public float rotationSmoothDamp = 0.05f; // 旋转平滑时间
    public bool useFixedUpdate = false;    // 是否在FixedUpdate中更新（可以减少某些情况下的抖动）
    
    [Header("奔跑FOV效果")]
    public bool enableFOVEffect = true;     // 是否启用FOV效果
    public float normalFOV = 60f;           // 正常FOV值
    public float runningFOV = 75f;          // 奔跑时的FOV值
    public float fovTransitionSpeed = 5.0f; // FOV过渡速度
    public float minSpeedForFOVEffect = 4.0f; // 触发FOV效果的最小速度
    
    [Header("输入设置")]
    public bool useNewInputSystem = true;   // 是否使用新输入系统
    
    // 私有变量
    private float currentYaw = 0.0f;    // 当前水平旋转角度
    private float currentPitch = 20.0f; // 当前垂直旋转角度
    private Vector3 desiredPosition;    // 期望位置
    private Quaternion desiredRotation; // 期望旋转
    private Vector3 positionVelocity;   // 位置平滑速度参考
    private Vector3 targetPositionCache; // 缓存的目标位置
    private float rotationVelocity;     // 旋转平滑速度参考
    private PlayerController playerController; // 玩家控制器引用
    private Camera mainCamera;          // 相机组件引用
    private float fovVelocity;          // FOV平滑过渡速度参考
    private InputManager inputManager;  // 输入管理器引用
    
    // 初始化
    void Start()
    {
        if (target == null)
        {
            // 如果没有指定目标，尝试查找玩家对象
            playerController = FindObjectOfType<PlayerController>();
            if (playerController != null)
            {
                target = playerController.transform;
                Debug.Log("相机自动找到玩家目标");
            }
            else
            {
                Debug.LogWarning("未指定跟随目标！请设置要跟随的目标。");
            }
        }
        else
        {
            // 尝试获取玩家控制器
            playerController = target.GetComponent<PlayerController>();
        }
        
        // 获取相机组件
        mainCamera = GetComponent<Camera>();
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
            Debug.LogWarning("ThirdPersonCamera未附加到Camera组件上，尝试使用Camera.main");
        }
        
        // 设置初始FOV
        if (mainCamera != null)
        {
            mainCamera.fieldOfView = normalFOV;
        }
        
        // 初始化目标位置缓存
        if (target != null)
        {
            targetPositionCache = target.position;
        }
        
        // 隐藏并锁定鼠标
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        // 获取输入管理器
        if (useNewInputSystem)
        {
            inputManager = InputManager.Instance;
            if (inputManager == null)
            {
                Debug.LogWarning("未找到InputManager实例，将使用传统输入系统");
                useNewInputSystem = false;
            }
            else
            {
                Debug.Log("相机已连接到InputManager");
            }
        }
        
        // 确保手柄旋转速度足够高
        if (gamepadRotationSpeed < 100f)
        {
            gamepadRotationSpeed = 150f;
            Debug.Log($"已将手柄旋转速度设置为 {gamepadRotationSpeed}");
        }
        
        // 确保鼠标灵敏度合适
        if (mouseSensitivity <= 0f || mouseSensitivity > 2f)
        {
            mouseSensitivity = 0.5f;
            Debug.Log($"已将鼠标灵敏度设置为 {mouseSensitivity}");
        }
    }
    
    void Update()
    {
        if (target == null) return;
        
        // 只在Update中处理输入，不处理位置更新
        HandleInput();
        
        // 更新FOV效果
        UpdateFOVEffect();
        
        // 如果不使用FixedUpdate，则在这里更新相机位置
        if (!useFixedUpdate)
        {
            UpdateCameraPosition();
        }
    }
    
    void FixedUpdate()
    {
        // 只有在useFixedUpdate为true时才在FixedUpdate中更新相机位置
        if (useFixedUpdate && target != null)
        {
            UpdateCameraPosition();
        }
    }
    
    void LateUpdate()
    {
        // LateUpdate中应用最终的相机旋转，确保在所有其他更新之后
        if (target != null)
        {
            // 应用相机旋转
            ApplyCameraRotation();
        }
    }
    
    void HandleInput()
    {
        float mouseX = 0f;
        float mouseY = 0f;
        
        if (useNewInputSystem && inputManager != null)
        {
            // 从InputManager获取视角输入
            Vector2 lookInput = inputManager.LookInput;
            
            // 检测是否为手柄输入
            bool isGamepadInput = IsGamepadLookInput(lookInput);
            
            if (isGamepadInput)
            {
                // 手柄输入 - 应用手柄旋转速度
                // 注意：手柄输入需要更高的灵敏度，因为它是持续的小值
                mouseX = lookInput.x * gamepadRotationSpeed * Time.deltaTime;
                mouseY = lookInput.y * gamepadRotationSpeed * Time.deltaTime;
                
                // 应用死区，防止摇杆漂移导致相机轻微移动
                if (Mathf.Abs(mouseX) < 0.01f) mouseX = 0;
                if (Mathf.Abs(mouseY) < 0.01f) mouseY = 0;
                
                // 调试输出
                if (Mathf.Abs(lookInput.x) > 0.1f || Mathf.Abs(lookInput.y) > 0.1f)
                {
                    Debug.Log($"手柄视角输入: {lookInput}, 旋转: X={mouseX}, Y={mouseY}");
                }
            }
            else
            {
                // 鼠标输入 - 应用鼠标灵敏度系数
                mouseX = lookInput.x * mouseSensitivity;
                mouseY = lookInput.y * mouseSensitivity;
            }
        }
        else
        {
            // 使用传统输入系统
            mouseX = Input.GetAxis("Mouse X") * rotationSpeed;
            mouseY = Input.GetAxis("Mouse Y") * rotationSpeed;
        }
        
        // 更新相机旋转角度
        currentYaw += mouseX;
        currentPitch -= mouseY; // 注意这里是减法，因为鼠标向上意味着相机向下看
        
        // 限制垂直角度
        currentPitch = Mathf.Clamp(currentPitch, minVerticalAngle, maxVerticalAngle);
        
        // 如果有玩家控制器，将当前水平旋转传递给玩家
        if (playerController != null)
        {
            // 这里假设PlayerController有一个接收相机旋转的方法
            // 如果没有，需要在PlayerController中添加
            // playerController.SetCameraRotation(currentYaw);
        }
    }
    
    // 检测是否为手柄视角输入
    private bool IsGamepadLookInput(Vector2 lookInput)
    {
        // 首选使用InputManager的IsUsingGamepad方法判断
        if (inputManager != null && inputManager.IsUsingGamepad())
        {
            return true;
        }
        
        // 备用判断方法：检查鼠标是否被更新
        if (Mouse.current != null && Mouse.current.wasUpdatedThisFrame)
        {
            return false; // 如果鼠标被更新，则不是手柄输入
        }
        
        // 如果无法确定，则根据输入值特征判断
        // 手柄右摇杆输入通常是连续的小值
        // 而鼠标输入通常是离散的大值
        return lookInput.sqrMagnitude > 0.0001f && lookInput.sqrMagnitude < 10f;
    }
    
    void UpdateFOVEffect()
    {
        if (!enableFOVEffect || mainCamera == null || playerController == null) return;
        
        // 获取当前移动速度和状态
        float currentSpeed = playerController.GetCurrentSpeed();
        bool isRunning = playerController.IsRunning();
        
        // 目标FOV值
        float targetFOV;
        
        // 如果速度超过阈值且在奔跑，应用FOV效果
        if (currentSpeed >= minSpeedForFOVEffect && isRunning)
        {
            targetFOV = runningFOV;
        }
        else
        {
            targetFOV = normalFOV;
        }
        
        // 平滑过渡到目标FOV
        mainCamera.fieldOfView = Mathf.SmoothDamp(
            mainCamera.fieldOfView, 
            targetFOV, 
            ref fovVelocity, 
            1.0f / fovTransitionSpeed
        );
    }
    
    void UpdateCameraPosition()
    {
        // 计算期望位置
        CalculateDesiredPosition();
        
        // 检查碰撞
        CheckCollision();
        
        // 平滑过渡到期望位置
        transform.position = Vector3.SmoothDamp(
            transform.position, 
            desiredPosition, 
            ref positionVelocity, 
            positionSmoothDamp
        );
        
        // 缓存目标位置，用于下一帧的比较
        targetPositionCache = target.position;
    }
    
    void ApplyCameraRotation()
    {
        // 计算期望旋转
        desiredRotation = Quaternion.Euler(currentPitch, currentYaw, 0);
        
        // 平滑应用旋转
        transform.rotation = desiredRotation;
        
        // 始终看向目标点（目标位置+高度偏移）
        Vector3 targetPoint = target.position + Vector3.up * followHeight * 0.8f;
        
        // 使用LookAt而不是直接设置旋转，这样可以确保相机始终看向目标
        // transform.LookAt(targetPoint);
        
        // 注意：如果同时使用LookAt和自定义旋转，可能会导致冲突
        // 这里我们选择使用自定义旋转，不使用LookAt
    }
    
    void CalculateDesiredPosition()
    {
        // 基于旋转计算期望位置
        Vector3 direction = Quaternion.Euler(currentPitch, currentYaw, 0) * -Vector3.forward;
        desiredPosition = target.position + Vector3.up * followHeight + direction * followDistance;
    }
    
    void CheckCollision()
    {
        // 射线从目标到相机期望位置，检查是否有障碍物
        Vector3 targetPosition = target.position + Vector3.up * followHeight;
        Vector3 targetToCamera = desiredPosition - targetPosition;
        float distance = targetToCamera.magnitude;
        
        RaycastHit hit;
        if (Physics.SphereCast(targetPosition, collisionOffset, 
                              targetToCamera.normalized, out hit, distance, collisionLayers))
        {
            // 如果检测到碰撞，调整相机位置
            desiredPosition = hit.point + hit.normal * collisionOffset;
        }
    }
    
    // 辅助方法：在Scene视图中可视化相机跟随路径
    void OnDrawGizmosSelected()
    {
        if (target == null) return;
        
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(target.position + Vector3.up * followHeight, 0.2f);
        
        Gizmos.color = Color.blue;
        Vector3 cameraTarget = target.position + Vector3.up * followHeight;
        Gizmos.DrawLine(cameraTarget, transform.position);
    }
}