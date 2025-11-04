using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("移动设置")]
    public float walkSpeed = 2.0f;
    public float runSpeed = 6.0f;
    public float jumpForce = 5.0f;
    public float turnSmoothTime = 0.1f;
    public float speedSmoothTime = 0.1f;
    public float gravity = 20.0f;
    
    [Header("加速与减速参数")]
    public float accelerationFactor = 2.0f;  // 加速系数(值越大，加速越快)
    public float decelerationFactor = 3.0f;  // 减速系数(值越大，减速越快)
    public bool useExponentialCurve = true;  // 是否使用指数曲线


    [Header("动画状态阈值")]
    public float idleThreshold = 0.1f;  // 空闲状态阈值
    public float walkThreshold = 0.6f;   // 走路状态阈值，超过此值为跑步

    [Header("地面检测")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("角色预制体")]
    public GameObject characterPrefab;   // Kevin Iglesias预制体引用
    
    [Header("相机参照")]
    public Transform cameraTransform;    // 相机Transform，用于确定移动方向
    
    [Header("调试")]
    public bool showDebugLogs = true;
    public bool drawGroundCheck = true;

    [Header("武器系统")]
    public WeaponManager weaponManager; // 武器管理器引用
    public bool allowWeaponSwitch = true; // 是否允许切换武器

    [Header("攻击系统")]
    public WeaponAttackManager attackManager; // 攻击管理器引用
    public bool allowAttack = true; // 是否允许攻击

    [Header("输入系统")]
    private InputManager inputManager; // 输入管理器引用
    private bool useNewInputSystem = true; // 是否使用新输入系统

    // 运动状态枚举
    public enum MovementState {
        Idle,
        Walking,
        Running,
        Jumping,
        Falling,
        WeaponDrawing, // 添加拔出武器状态
        WeaponSheathing, // 添加收起武器状态
        Attacking // 添加攻击状态
    }

    // 当前状态
    [SerializeField] private MovementState currentState = MovementState.Idle;
    
    // 私有变量
    private Animator animator;
    private Rigidbody rb;
    private CapsuleCollider capsuleCollider;
    private Vector3 moveDirection;
    private float currentSpeed;
    private float targetSpeed;
    private float speedSmoothVelocity;
    private float turnSmoothVelocity;
    private bool isGrounded;
    private bool isJumping;
    private float verticalVelocity;
    private Vector3 lastPosition;
    private float normalizedSpeed; // 归一化的速度值(0-1)，用于动画控制器
    private bool isIdle = false;
    private bool wasMoving = false; // 记录上一帧是否在移动
    private float lastInputMagnitude = 0; // 上一帧的输入大小

    // 是否正在跳舞的标志
    private bool isDancing = false;
    private int danceTriggerHash;
    
    // 公共属性，供其他脚本检查舞蹈状态
    public bool IsDancing { get { return isDancing; } }
    
    // 动画参数ID
    private int movementXHash;
    private int movementZHash;
    private int movementSpeedHash;
    private int isJumpingHash;
    private int isGroundedHash;
    private int jumpTriggerHash;
    private int weaponDrawTriggerHash; // 拔出武器触发器
    private int weaponSheathTriggerHash; // 收起武器触发器
    private int currentWeaponIdHash; // 当前武器ID参数
    private int isAttackingHash; // 是否正在攻击

    void Start()
    {
        // 如果没有指定预制体，尝试使用当前对象的Animator
        if (characterPrefab == null) {
            DebugLog("未指定角色预制体，使用当前对象的Animator");
        } else {
            // 检查当前对象是否已经有了预制体的实例
            if (GetComponentInChildren<Animator>() == null) {
                // 实例化预制体作为子对象
                GameObject character = Instantiate(characterPrefab, transform);
                character.transform.localPosition = Vector3.zero;
                character.transform.localRotation = Quaternion.identity;
                DebugLog("已实例化角色预制体");
            }
        }
        
        // 获取组件引用
        animator = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody>();
        if (rb == null) {
            rb = gameObject.AddComponent<Rigidbody>();
            rb.constraints = RigidbodyConstraints.FreezeRotation;
            DebugLog("已添加刚体组件");
        }
        
        capsuleCollider = GetComponent<CapsuleCollider>();
        if (capsuleCollider == null) {
            capsuleCollider = gameObject.AddComponent<CapsuleCollider>();
            capsuleCollider.height = 1.8f;
            capsuleCollider.center = new Vector3(0, 0.9f, 0);
            capsuleCollider.radius = 0.3f;
            DebugLog("已添加胶囊碰撞器");
        }
        
        // 尝试找到相机
        if (cameraTransform == null) {
            Camera mainCamera = Camera.main;
            if (mainCamera != null) {
                cameraTransform = mainCamera.transform;
                DebugLog("已自动找到主相机");
            }
        }
        
        // 检查必要组件
        CheckRequiredComponents();
        
        // 缓存动画参数哈希值
        movementXHash = Animator.StringToHash("MovementX");
        movementZHash = Animator.StringToHash("MovementZ");
        movementSpeedHash = Animator.StringToHash("MovementSpeed");
        isJumpingHash = Animator.StringToHash("IsJumping");
        isGroundedHash = Animator.StringToHash("IsGrounded");
        jumpTriggerHash = Animator.StringToHash("Jump");
        danceTriggerHash = Animator.StringToHash("Dance");
        weaponDrawTriggerHash = Animator.StringToHash("WeaponDraw"); // 添加武器拔出触发器
        weaponSheathTriggerHash = Animator.StringToHash("WeaponSheath"); // 添加武器收起触发器
        currentWeaponIdHash = Animator.StringToHash("CurrentWeaponID"); // 添加当前武器ID参数
        isAttackingHash = Animator.StringToHash("IsAttacking"); // 添加是否攻击参数
        
        // 如果没有groundCheck，在脚部位置创建一个
        if (groundCheck == null)
        {
            groundCheck = new GameObject("GroundCheck").transform;
            groundCheck.SetParent(transform);
            groundCheck.localPosition = new Vector3(0, 0.1f, 0);
            DebugLog("创建了GroundCheck，因为没有找到现有的");
        }
        
        // 设置刚体属性
        rb.constraints = RigidbodyConstraints.FreezeRotation; // 防止角色自行旋转
        rb.useGravity = true; // 使用Unity内置重力
        DebugLog("已设置刚体约束，防止自行旋转");
        
        // 记录初始位置用于调试
        lastPosition = transform.position;

        // 初始化武器管理器
        if (weaponManager == null)
        {
            weaponManager = GetComponent<WeaponManager>();
            if (weaponManager == null)
            {
                weaponManager = gameObject.AddComponent<WeaponManager>();
            }
        }

        // 初始化攻击管理器
        if (attackManager == null)
        {
            attackManager = GetComponent<WeaponAttackManager>();
            if (attackManager == null)
            {
                attackManager = gameObject.AddComponent<WeaponAttackManager>();
                attackManager.playerController = this;
                attackManager.weaponManager = weaponManager;
            }
        }

        // 获取或创建输入管理器
        inputManager = InputManager.Instance;
        
        // 订阅输入事件
        if (useNewInputSystem && inputManager != null)
        {
            inputManager.OnJump += HandleJumpInput;
            inputManager.OnDance += HandleDanceInput;
            inputManager.OnSwitchWeapon += HandleSwitchWeaponInput;
            DebugLog("已订阅输入管理器事件");
        }
    }

    private void OnDestroy()
    {
        // 取消订阅输入事件
        if (inputManager != null)
        {
            inputManager.OnJump -= HandleJumpInput;
            inputManager.OnDance -= HandleDanceInput;
            inputManager.OnSwitchWeapon -= HandleSwitchWeaponInput;
        }
    }

    void CheckRequiredComponents()
    {
        // 检查Animator组件
        if (animator == null)
        {
            Debug.LogError("错误: 找不到Animator组件！请确保角色有Animator组件。");
            enabled = false;
            return;
        }
        
        // 检查Animator Controller是否设置
        if (animator.runtimeAnimatorController == null)
        {
            Debug.LogError("错误: Animator Controller未设置！请为Animator组件设置控制器。");
            enabled = false;
        }
        
        // 检查groundLayer是否设置
        if (groundLayer.value == 0)
        {
            Debug.LogWarning("警告: groundLayer未设置！请设置地面层。");
        }
    }

    void Update()
    {
        // 检查是否在地面上
        CheckGrounding();
        
        // 处理输入
        HandleInput();
        
        // 更新状态机
        UpdateMovementState();
        
        // 更新动画参数
        UpdateAnimator();
        
        // 调试位移
        if (showDebugLogs && Time.frameCount % 30 == 0) // 每30帧记录一次，避免日志过多
        {
            Vector3 displacement = transform.position - lastPosition;
            DebugLog($"30帧位移: {displacement.magnitude:F2}m, 状态: {currentState}, 速度: {normalizedSpeed:F2}");
            lastPosition = transform.position;
        }

        // 检测是否处于待机状态
        float speed;
        if (useNewInputSystem && inputManager != null)
        {
            speed = inputManager.MovementInput.magnitude;
        }
        else
        {
            speed = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).magnitude;
        }
        isIdle = speed < 0.1f && isGrounded;
        
        // 跳舞控制 - 轻击B键触发
        if ((!useNewInputSystem && Input.GetKeyDown(KeyCode.B)) && isIdle && !isDancing)
        {
            StartDancing();
        }
        
        // 移动或其他动作会自动打断跳舞
        if (isDancing && (speed > 0.1f || 
                          (!useNewInputSystem && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Q)))))
        {
            StopDancing();
            if (!useNewInputSystem && Input.GetKeyDown(KeyCode.Q) && weaponManager != null)
            {
                DebugLog("跳舞被武器切换打断");
            }
        }
        
        // 跳跃控制
        if (!useNewInputSystem && Input.GetKeyDown(KeyCode.Space) && isGrounded && !isDancing)
        {
            animator.SetTrigger(jumpTriggerHash);
            DebugLog("跳跃触发");
        }
        
        // 武器切换控制 - 按Q键触发
        if (!useNewInputSystem && Input.GetKeyDown(KeyCode.Q))
        {
            TryHandleWeaponSwitch();
        }
    }

    // 添加停止跳舞的方法，便于在多处调用
    private void StopDancing()
    {
        if (!isDancing) return;
        
        // 重置跳舞状态
        animator.ResetTrigger(danceTriggerHash);
        animator.SetBool("IsDancing", false);
        isDancing = false;
        
        // 恢复刚体的物理移动
        if (rb != null)
        {
            rb.constraints = RigidbodyConstraints.FreezeRotation; // 只锁定旋转，恢复所有方向的移动
        }
        
        DebugLog("跳舞结束，已恢复物理移动");
    }

    // 添加开始跳舞的方法
    private void StartDancing()
    {
        animator.SetTrigger(danceTriggerHash);
        animator.SetBool("IsDancing", true);
        isDancing = true;
        
        // 在跳舞时禁用刚体的移动，但保持重力影响
        if (rb != null)
        {
            rb.velocity = new Vector3(0, rb.velocity.y, 0); // 只保留垂直方向的速度
            rb.constraints = RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;
        }
        
        DebugLog("开始跳舞，已锁定水平移动但保持重力");
    }

    void FixedUpdate()
    {
        // 应用移动
        ApplyMovement();
    }

    void CheckGrounding()
    {
        // 之前的状态
        bool wasGrounded = isGrounded;
        
        // 使用Physics.CheckSphere检测是否接触地面
        isGrounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundLayer);
        
        // 如果刚刚着陆（之前在空中，现在在地上）
        if (!wasGrounded && isGrounded)
        {
            DebugLog("已着陆");
            // 根据落地时的速度决定衔接动画
            // 无需额外代码，因为UpdateMovementState会处理这个逻辑
        }
        
        // 如果已经在地面上，重置跳跃状态
        if (isGrounded && isJumping && verticalVelocity <= 0)
        {
            isJumping = false;
        }
    }

    void HandleInput()
    {
        float horizontal, vertical;
        
        // 根据输入系统选择获取输入的方式
        if (useNewInputSystem && inputManager != null)
        {
            horizontal = inputManager.GetAxisRaw("Horizontal");
            vertical = inputManager.GetAxisRaw("Vertical");
        }
        else
        {
            // 获取水平和垂直输入
            horizontal = Input.GetAxisRaw("Horizontal");
            vertical = Input.GetAxisRaw("Vertical");
        }
        
        // 创建输入方向向量
        Vector3 inputDirection = new Vector3(horizontal, 0, vertical);
        
        // 如果有移动输入，尝试停止跳舞
        if (inputDirection.magnitude > 0.1f && isDancing)
        {
            StopDancing();
        }
        
        // 处理移动方向（基于相机）
        HandleMovementDirection(inputDirection);
        
        // 处理角色移动速度
        HandleMovementSpeed(inputDirection.magnitude);
        
        // 处理跳跃
        HandleJumping();
        
        // 应用重力
        ApplyGravity();
    }

    void HandleMovementDirection(Vector3 inputDirection)
    {
        // 只有当有相机引用时才处理
        if (cameraTransform != null)
        {
            // 获取相机的前向和右向量，但忽略Y轴分量
            Vector3 cameraForward = cameraTransform.forward;
            Vector3 cameraRight = cameraTransform.right;
            
            cameraForward.y = 0;
            cameraRight.y = 0;
            cameraForward.Normalize();
            cameraRight.Normalize();
            
            // 首先，让角色始终朝向摄像机前方，无论是否有输入
            float targetRotation = Mathf.Atan2(cameraForward.x, cameraForward.z) * Mathf.Rad2Deg;
            float currentRotation = transform.eulerAngles.y;
            float newRotation = Mathf.SmoothDampAngle(
            currentRotation, targetRotation, ref turnSmoothVelocity, turnSmoothTime);
            transform.eulerAngles = Vector3.up * newRotation;
            
            // 如果有输入，计算移动方向（相对于摄像机）
            if (inputDirection.magnitude > 0.1f)
            {
                // 检测是否为手柄输入
                bool isGamepadInput = false;
                Vector2 rawInput = Vector2.zero;
                
                if (useNewInputSystem && inputManager != null)
                {
                    rawInput = inputManager.MovementInput;
                    
                    // 如果输入值不是接近0、1或-1，则很可能是手柄输入
                    if ((Mathf.Abs(rawInput.x) > 0.1f && Mathf.Abs(rawInput.x) < 0.9f) ||
                        (Mathf.Abs(rawInput.y) > 0.1f && Mathf.Abs(rawInput.y) < 0.9f))
                    {
                        isGamepadInput = true;
                    }
                }
                
                // 计算基于相机方向的移动向量
                moveDirection = cameraForward * inputDirection.z + cameraRight * inputDirection.x;
                moveDirection.Normalize();
                
                // 如果是手柄输入，根据摇杆的实际方向和力度调整移动方向
                if (isGamepadInput && rawInput.magnitude > 0.1f)
                {
                    // 使用原始摇杆输入的大小作为速度调整因子
                    float inputMagnitude = rawInput.magnitude;
                    
                    // 限制在0-1范围内，防止过度输入
                    inputMagnitude = Mathf.Clamp01(inputMagnitude);
                    
                    // 调整移动方向的大小，保留方向但应用摇杆的力度
                    moveDirection *= inputMagnitude;
                    
                    if (showDebugLogs && Time.frameCount % 60 == 0)
                    {
                        DebugLog($"手柄移动：原始输入={rawInput}，力度={inputMagnitude:F2}，方向={moveDirection}");
                    }
                }
            }
            else
            {
                // 没有输入时，保持moveDirection为零向量
                moveDirection = Vector3.zero;
            }
        }
        else
        {
            // 没有相机引用时，保持moveDirection为零向量
            moveDirection = Vector3.zero;
        }
    }

    void HandleMovementSpeed(float inputMagnitude)
    {
        // 确定基本速度（走/跑）- 基于左Shift键
        bool isRunKeyPressed;
        if (useNewInputSystem && inputManager != null)
        {
            isRunKeyPressed = inputManager.SprintInput;
        }
        else
        {
            isRunKeyPressed = Input.GetKey(KeyCode.LeftShift);
        }
        bool wasRunning = currentSpeed > walkSpeed;
        
        // 根据输入强度和运行键确定目标速度
        if (inputMagnitude > 0.1f)
        {
            targetSpeed = isRunKeyPressed ? runSpeed : walkSpeed;
        }
        else
        {
            targetSpeed = 0;
        }
        
        // 检测输入变化：是从静止开始移动，还是从移动到停止
        bool isStartingToMove = inputMagnitude > 0.1f && lastInputMagnitude < 0.1f;
        bool isStoppingMovement = inputMagnitude < 0.1f && lastInputMagnitude > 0.1f;
        
        // 新增：检测是否从跑步切换到走路（松开Shift键）
        bool isRunToWalk = wasRunning && inputMagnitude > 0.1f && !isRunKeyPressed;
        
        // 保存当前输入幅度，用于下一帧的比较
        lastInputMagnitude = inputMagnitude;
        
        // 如果使用指数曲线，则应用不同的加速度参数
        if (useExponentialCurve)
        {
            if (inputMagnitude > 0.1f) // 正在移动
            {
                // 新增：走路状态初始响应加速处理
                if (isStartingToMove || currentSpeed < 0.5f) // 刚开始走或速度很低时
                {
                    // 走路时给予更快的初始速度提升，防止连点W没反应的问题
                    float initialSpeedBoost = walkSpeed * 0.5f; // 初始速度提升到最大步行速度的50%
                    currentSpeed = Mathf.Max(currentSpeed, initialSpeedBoost);
                }
                
                // 特殊处理：从跑步切换到走路时立即降低速度
                if (isRunToWalk)
                {
                    // 松开Shift键时立即将速度设为走路速度，不进行平滑过渡
                    currentSpeed = walkSpeed;
                    DebugLog("从跑步切换到走路：立即降速");
                }
                else if (targetSpeed > currentSpeed) // 加速
                {
                    // 使用指数曲线加速(1-e^(-at))
                    float acceleration = 1.0f - Mathf.Exp(-accelerationFactor * Time.deltaTime);
                    
                    // 走路状态使用更快的加速度
                    if (!isRunKeyPressed && targetSpeed == walkSpeed)
                    {
                        // 走路加速更快，使角色更快达到步行速度
                        acceleration = 1.0f - Mathf.Exp(-(accelerationFactor * 2.0f) * Time.deltaTime);
                    }
                    
                    currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed * inputMagnitude, acceleration);
                }
                else // 减速（例如从跑步到走路 - 现在这个分支不会处理从跑步到走路的情况了）
                {
                    // 使用指数曲线减速(1-e^(-bt))
                    float deceleration = 1.0f - Mathf.Exp(-decelerationFactor * Time.deltaTime);
                    currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed * inputMagnitude, deceleration);
                }
            }
            else // 停止移动 - 根据用户要求移除刹停阶段的平滑处理
            {
                // 直接设置为0，不使用平滑过渡
                currentSpeed = 0;
            }
        }
        else
        {
            // 原始的平滑速度变化方法
            currentSpeed = Mathf.SmoothDamp(currentSpeed, targetSpeed * inputMagnitude, 
                                         ref speedSmoothVelocity, speedSmoothTime);
        }
        
        // 计算归一化速度值（0-1范围），用于动画控制器
        
        // 特殊处理：仅在跑步状态时立即执行跑步动画
        if (isRunKeyPressed && inputMagnitude > 0.1f && targetSpeed == runSpeed)
        {
            // 当按下Shift键且有输入时，如果目标是跑步速度，动画立即显示为跑步状态
            // 计算当前归一化速度
            float currentNormalizedSpeed = Mathf.Clamp01(currentSpeed / runSpeed);
            
            // 如果当前速度低于走跑阈值，则立即提高到走跑阈值以上
            if (currentNormalizedSpeed < walkThreshold)
            {
                normalizedSpeed = walkThreshold + 0.1f;
            }
            else
            {
                // 已经达到或超过阈值，使用实际速度
                normalizedSpeed = currentNormalizedSpeed;
            }
        }
        else if (inputMagnitude > 0.1f && !isRunKeyPressed) // 走路状态动画处理
        {
            if (isRunToWalk)
            {
                // 从跑步切换到走路时，立即将动画速度设置为走路状态的合适值
                normalizedSpeed = walkThreshold - 0.1f; // 略低于走跑阈值
                DebugLog("从跑步切换到走路：动画立即调整");
            }
            else
            {
                // 走路时也给予动画一定的初始提升，保证连点W时有明显反应
                float currentNormalizedSpeed = Mathf.Clamp01(currentSpeed / runSpeed);
                
                // 刚开始走时，保证动画速度达到能看到走路动作的最小阈值
                float minWalkAnimSpeed = idleThreshold + 0.1f; // 略高于idle阈值
                normalizedSpeed = Mathf.Max(currentNormalizedSpeed, minWalkAnimSpeed);
            }
        }
        else
        {
            // 其他状态保持正常的速度到动画映射
            normalizedSpeed = Mathf.Clamp01(currentSpeed / runSpeed);
        }
        
        // 调试输出，帮助排查问题
        if (showDebugLogs && Time.frameCount % 15 == 0 && inputMagnitude > 0.1f) 
        {
            DebugLog($"输入: {inputMagnitude:F2}, 目标速度: {targetSpeed:F2}, 当前速度: {currentSpeed:F2}, 动画速度: {normalizedSpeed:F2}");
        }
    }

    void HandleJumping()
    {
        // 跳跃逻辑 - 轻击空格键
        bool jumpButtonDown;
        if (useNewInputSystem && inputManager != null)
        {
            jumpButtonDown = inputManager.GetButtonDown("Jump");
        }
        else
        {
            jumpButtonDown = Input.GetButtonDown("Jump");
        }
        
        if (isGrounded && jumpButtonDown && !isDancing)
        {
            verticalVelocity = jumpForce;
            isJumping = true;
            animator.SetTrigger(jumpTriggerHash);
            DebugLog("跳跃开始");
        }
        // 如果正在跳舞状态，跳跃键也可以打断
        else if (isGrounded && jumpButtonDown && isDancing)
        {
            StopDancing();
            // 立即执行跳跃
            verticalVelocity = jumpForce;
            isJumping = true;
            animator.SetTrigger(jumpTriggerHash);
            DebugLog("跳舞被跳跃打断");
        }
    }
    
    void ApplyGravity()
    {
        // 应用重力
        if (!isGrounded)
        {
            verticalVelocity -= gravity * Time.deltaTime;
        }
        else if (verticalVelocity < 0)
        {
            // 在地面上时，保持一个小的负值以保持和地面接触
            verticalVelocity = -0.5f;
        }
    }

    void UpdateMovementState()
    {
        // 如果正在攻击，保持攻击状态
        if (currentState == MovementState.Attacking)
        {
            return;
        }

        // 根据当前条件和动画控制器的逻辑更新移动状态
        if (isJumping)
        {
            if (verticalVelocity > 0)
            {
                currentState = MovementState.Jumping;
            }
            else
            {
                currentState = MovementState.Falling;
            }
        }
        else if (isGrounded)
        {
            // 按照动画控制器的设计更新状态：
            // - 0.1以下是空闲(Idle)
            // - 0.1到0.6是走路(Walk)
            // - 0.6以上是跑步(Run)
            if (normalizedSpeed < idleThreshold)
            {
                currentState = MovementState.Idle;
            }
            else if (normalizedSpeed < walkThreshold)
            {
                currentState = MovementState.Walking;
            }
            else
            {
                currentState = MovementState.Running;
            }
        }
        else
        {
            currentState = MovementState.Falling;
        }
    }

    void ApplyMovement()
    {
        // 如果正在跳舞，不应用水平移动但保持垂直方向的重力
        if (isDancing)
        {
            // 只应用垂直方向的重力
            rb.velocity = new Vector3(0, verticalVelocity, 0);
            return;
        }
        
        // 如果正在攻击，但不是特殊攻击或重击，则不应用水平移动
        // 特殊攻击和重击的移动由WeaponAttackManager控制
        if (currentState == MovementState.Attacking)
        {
            // 检查是否是特殊攻击或重击
            if (attackManager != null && 
                (attackManager.GetCurrentAttackType() == WeaponAttackManager.AttackType.Special ||
                 attackManager.GetCurrentAttackType() == WeaponAttackManager.AttackType.Heavy))
            {
                // 特殊攻击或重击由WeaponAttackManager处理移动，这里只应用垂直方向的重力
                Vector3 currentVelocity = rb.velocity;
                rb.velocity = new Vector3(currentVelocity.x, verticalVelocity, currentVelocity.z);
            }
            else
            {
                // 其他攻击类型，停止水平移动
                rb.velocity = new Vector3(0, verticalVelocity, 0);
            }
            return;
        }
        
        // 计算移动向量（基于当前速度和方向）
        Vector3 horizontalMovement = moveDirection * currentSpeed;
        
        // 应用到刚体
        Vector3 targetVelocity = new Vector3(horizontalMovement.x, verticalVelocity, horizontalMovement.z);
        
        // 平滑过渡到目标速度
        rb.velocity = Vector3.Lerp(rb.velocity, targetVelocity, 0.25f);
        
        // 确保垂直速度正确应用
        rb.velocity = new Vector3(rb.velocity.x, verticalVelocity, rb.velocity.z);
    }

    void UpdateAnimator()
    {
        if (animator == null) return;
        
        try
        {
            // 获取原始输入值
            float verticalInput, horizontalInput;
            if (useNewInputSystem && inputManager != null)
            {
                horizontalInput = inputManager.GetAxisRaw("Horizontal");
                verticalInput = inputManager.GetAxisRaw("Vertical");
                
                // 检测是否为手柄输入（通过判断输入值是否为连续值而非离散值）
                Vector2 rawMovementInput = inputManager.MovementInput;
                bool isGamepadInput = false;
                
                // 如果输入值不是接近0、1或-1，则很可能是手柄输入
                if ((Mathf.Abs(rawMovementInput.x) > 0.1f && 
                     Mathf.Abs(rawMovementInput.x) < 0.9f) ||
                    (Mathf.Abs(rawMovementInput.y) > 0.1f && 
                     Mathf.Abs(rawMovementInput.y) < 0.9f))
                {
                    isGamepadInput = true;
                }
                
                // 手柄输入特殊处理：将连续的360度方向映射到8个离散方向
                if (isGamepadInput && rawMovementInput.magnitude > 0.1f)
                {
                    // 计算输入方向的角度（弧度）
                    float angle = Mathf.Atan2(rawMovementInput.x, rawMovementInput.y);
                    
                    // 将角度转换为0-360度范围
                    float angleDegrees = angle * Mathf.Rad2Deg;
                    if (angleDegrees < 0) angleDegrees += 360f;
                    
                    // 将360度划分为8个区域，每个区域45度
                    // 0度是正前方，顺时针旋转
                    int direction = Mathf.RoundToInt(angleDegrees / 45f) % 8;
                    
                    // 根据区域设置水平和垂直输入值
                    switch (direction)
                    {
                        case 0: // 正前方 (337.5-22.5)
                            horizontalInput = 0;
                            verticalInput = 1;
                            break;
                        case 1: // 右前方 (22.5-67.5)
                            horizontalInput = 1;
                            verticalInput = 1;
                            break;
                        case 2: // 正右方 (67.5-112.5)
                            horizontalInput = 1;
                            verticalInput = 0;
                            break;
                        case 3: // 右后方 (112.5-157.5)
                            horizontalInput = 1;
                            verticalInput = -1;
                            break;
                        case 4: // 正后方 (157.5-202.5)
                            horizontalInput = 0;
                            verticalInput = -1;
                            break;
                        case 5: // 左后方 (202.5-247.5)
                            horizontalInput = -1;
                            verticalInput = -1;
                            break;
                        case 6: // 正左方 (247.5-292.5)
                            horizontalInput = -1;
                            verticalInput = 0;
                            break;
                        case 7: // 左前方 (292.5-337.5)
                            horizontalInput = -1;
                            verticalInput = 1;
                            break;
                    }
                    
                    if (showDebugLogs && Time.frameCount % 60 == 0)
                    {
                        DebugLog($"手柄输入：角度={angleDegrees:F1}°，方向={direction}，映射值：H={horizontalInput}, V={verticalInput}");
                    }
                }
            }
            else
            {
                verticalInput = Input.GetAxisRaw("Vertical");
                horizontalInput = Input.GetAxisRaw("Horizontal");
            }
            
            // 更新动画参数
            animator.SetFloat(movementXHash, horizontalInput, 0.05f, Time.deltaTime);
            animator.SetFloat(movementZHash, verticalInput, 0.05f, Time.deltaTime);
            animator.SetFloat(movementSpeedHash, normalizedSpeed, 0.05f, Time.deltaTime);
            animator.SetBool(isJumpingHash, isJumping);
            animator.SetBool(isGroundedHash, isGrounded);
            
            // 可选：记录当前动画状态
            if (showDebugLogs && Time.frameCount % 60 == 0)
            {
                AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
                DebugLog($"动画状态: {stateInfo.shortNameHash}, 状态标准化时间: {stateInfo.normalizedTime:F2}, 输入: V={verticalInput:F2}, H={horizontalInput:F2}");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"更新动画参数时出错: {e.Message}");
        }
    }

    void OnDrawGizmos()
    {
        if (!Application.isPlaying || !drawGroundCheck) return;
        
        // 可视化地面检测范围
        if (groundCheck != null)
        {
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
        
        // 可视化移动方向
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(transform.position, moveDirection * currentSpeed);
        
        // 可视化前向方向
        Gizmos.color = Color.green;
        Gizmos.DrawRay(transform.position, transform.forward * 1.5f);
        
        // 可视化当前速度
        if (rb != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawRay(transform.position, rb.velocity * 0.2f);
        }
    }

    void DebugLog(string message)
    {
        if (showDebugLogs)
        {
            // 过滤掉位移和状态的频繁日志，避免控制台刷屏
            if (message.Contains("位移") || message.Contains("动画状态"))
                return;
                
            Debug.Log($"[PlayerController] {message}");
        }
    }

    /// <summary>
    /// 检查是否可以切换武器
    /// </summary>
    private bool CanSwitchWeapon()
    {
        // 只有在待机、走路或跑步状态下才能切换武器
        bool validState = currentState == MovementState.Idle || 
                         currentState == MovementState.Walking || 
                         currentState == MovementState.Running;
                         
        // 确保不在跳舞、武器切换动画中，且允许切换武器
        return validState && !isDancing && allowWeaponSwitch && 
               currentState != MovementState.WeaponDrawing && 
               currentState != MovementState.WeaponSheathing &&
               currentState != MovementState.Attacking; // 攻击时不能切换武器
    }

    /// <summary>
    /// 处理武器切换逻辑
    /// </summary>
    private void HandleWeaponSwitch()
    {
        if (weaponManager == null) return;
        
        // 获取当前武器ID
        int currentWeaponId = weaponManager.currentWeaponId;
        
        // 计算下一个武器ID (0-3之间循环)
        int nextWeaponId = (currentWeaponId + 1) % 4;
        
        // 暂时禁止再次切换武器，直到动画完成
        allowWeaponSwitch = false;
        
        // 根据切换类型选择动画
        if (nextWeaponId == 0) // 切换到空手
        {
            // 播放收起武器动画
            animator.SetTrigger(weaponSheathTriggerHash);
            currentState = MovementState.WeaponSheathing;
        }
        else // 切换到武器
        {
            // 播放拔出武器动画
            animator.SetTrigger(weaponDrawTriggerHash);
            currentState = MovementState.WeaponDrawing;
        }
        
        // 更新动画器中的武器ID参数
        animator.SetInteger(currentWeaponIdHash, nextWeaponId);
    }

    /// <summary>
    /// 武器拔出动画开始时调用（通过动画事件）
    /// </summary>
    public void OnWeaponDrawStart()
    {
        if (weaponManager == null) return;
        
        // 从动画器获取目标武器ID
        int targetWeaponId = animator.GetInteger(currentWeaponIdHash);
        
        // 确保目标武器ID有效（非零）
        if (targetWeaponId <= 0 || targetWeaponId > 3)
        {
            // 如果ID无效（比如从空手状态），则默认切换到第一个武器
            targetWeaponId = 1;
        }
        
        // 在动画开始时立即切换武器
        weaponManager.SwitchWeapon(targetWeaponId);
    }

    /// <summary>
    /// 武器拔出动画结束时调用（通过动画事件）
    /// </summary>
    public void OnWeaponDrawEnd()
    {
        // 恢复正常状态
        currentState = MovementState.Idle;
        allowWeaponSwitch = true;
    }

    /// <summary>
    /// 武器收起动画开始时调用（通过动画事件）
    /// </summary>
    public void OnWeaponSheathStart()
    {
        // 武器在动画后期才会被销毁，所以这里不需要立即操作
    }

    /// <summary>
    /// 武器收起动画中期调用（通过动画事件）
    /// </summary>
    public void OnWeaponSheathMid()
    {
        if (weaponManager == null) return;
        
        // 在动画中期直接切换到空手状态
        weaponManager.SwitchWeapon(0);
        
        // 在此处预先重置状态，防止动画事件OnWeaponSheathEnd未被调用的情况
        currentState = MovementState.Idle;
        allowWeaponSwitch = true;
        
        // 确保动画器中的武器ID参数正确设置为0
        animator.SetInteger(currentWeaponIdHash, 0);
        
        // 强制重置武器管理器的切换状态
        weaponManager.ForceResetSwitchingState();
    }

    /// <summary>
    /// 武器收起动画结束时调用（通过动画事件）
    /// </summary>
    public void OnWeaponSheathEnd()
    {
        // 恢复正常状态
        currentState = MovementState.Idle;
        allowWeaponSwitch = true;
        
        // 确保动画器中的武器ID参数正确设置为0
        animator.SetInteger(currentWeaponIdHash, 0);
        
        // 确保武器管理器状态被正确重置
        if (weaponManager != null)
        {
            // 确保ID为0
            if (weaponManager.currentWeaponId != 0)
            {
                weaponManager.SwitchWeapon(0);
            }
            
            // 重置切换状态，确保下次可以正常切换
            weaponManager.ForceResetSwitchingState();
        }
    }

    /// <summary>
    /// 检查是否可以进入攻击状态
    /// </summary>
    public bool CanEnterAttackState()
    {
        // 只有在待机或走路状态下才能攻击
        bool validState = currentState == MovementState.Idle || 
                         currentState == MovementState.Walking;
                         
        // 确保不在跳舞、武器切换动画中，且允许攻击
        return validState && !isDancing && allowAttack && 
               currentState != MovementState.WeaponDrawing && 
               currentState != MovementState.WeaponSheathing;
    }

    /// <summary>
    /// 进入攻击状态
    /// </summary>
    public void EnterAttackState()
    {
        if (currentState != MovementState.Attacking)
        {
            currentState = MovementState.Attacking;
            
            // 停止移动
            moveDirection = Vector3.zero;
            currentSpeed = 0;
            
            DebugLog("进入攻击状态");
        }
    }

    /// <summary>
    /// 退出攻击状态
    /// </summary>
    public void ExitAttackState()
    {
        if (currentState == MovementState.Attacking)
        {
            // 恢复到空闲状态
            currentState = MovementState.Idle;
            DebugLog("退出攻击状态");
        }
    }

    /// <summary>
    /// 是否处于攻击状态
    /// </summary>
    public bool IsAttacking()
    {
        return currentState == MovementState.Attacking;
    }

    /// <summary>
    /// 获取当前移动速度
    /// </summary>
    public float GetCurrentSpeed()
    {
        return currentSpeed;
    }

    /// <summary>
    /// 获取当前移动状态
    /// </summary>
    public MovementState GetCurrentState()
    {
        return currentState;
    }

    /// <summary>
    /// 判断是否正在奔跑
    /// </summary>
    public bool IsRunning()
    {
        return currentState == MovementState.Running;
    }

    #region 输入事件处理
    /// <summary>
    /// 处理跳跃输入事件
    /// </summary>
    private void HandleJumpInput()
    {
        if (isGrounded && !isDancing)
        {
            verticalVelocity = jumpForce;
            isJumping = true;
            animator.SetTrigger(jumpTriggerHash);
            DebugLog("跳跃开始(事件)");
        }
        else if (isGrounded && isDancing)
        {
            StopDancing();
            // 立即执行跳跃
            verticalVelocity = jumpForce;
            isJumping = true;
            animator.SetTrigger(jumpTriggerHash);
            DebugLog("跳舞被跳跃打断(事件)");
        }
    }

    /// <summary>
    /// 处理舞蹈输入事件
    /// </summary>
    private void HandleDanceInput()
    {
        if (isIdle && !isDancing)
        {
            StartDancing();
        }
    }

    /// <summary>
    /// 处理武器切换输入事件
    /// </summary>
    private void HandleSwitchWeaponInput()
    {
        TryHandleWeaponSwitch();
    }
    #endregion

    /// <summary>
    /// 尝试处理武器切换逻辑
    /// </summary>
    private void TryHandleWeaponSwitch()
    {
        if (CanSwitchWeapon())
        {
            HandleWeaponSwitch();
        }
        else if (!isDancing && currentState != MovementState.WeaponDrawing && currentState != MovementState.WeaponSheathing)
        {
            // 如果可能被卡住，尝试强制重置状态
            allowWeaponSwitch = true;
            currentState = MovementState.Idle;
            if (weaponManager != null)
            {
                weaponManager.ForceResetSwitchingState();
            }
        }
    }
} 