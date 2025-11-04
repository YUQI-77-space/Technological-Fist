using UnityEngine;

/// <summary>
/// 武器攻击管理器，负责处理武器攻击的输入检测和动画控制
/// </summary>
public class WeaponAttackManager : MonoBehaviour
{
    [Header("攻击设置")]
    public float attackCooldown = 0.5f; // 攻击冷却时间
    public bool showDebugLogs = true;   // 是否显示调试日志

    [Header("特殊攻击移动设置")]
    public float specialAttackMoveSpeed = 3.0f; // 特殊攻击时的移动速度
    public bool allowSpecialAttackMovement = true; // 是否允许特殊攻击时移动
    private bool isSpecialAttacking = false; // 是否正在执行特殊攻击
    private float specialAttackStartTime = 0f; // 特殊攻击开始时间
    public float specialAttackMoveDuration = 0.8f; // 特殊攻击移动持续时间

    [Header("重击移动设置")]
    public float heavyAttackMoveSpeed = 2.0f; // 重击时的移动速度
    public bool allowHeavyAttackMovement = true; // 是否允许重击时移动
    private bool isHeavyAttacking = false; // 是否正在执行重击
    private float heavyAttackStartTime = 0f; // 重击开始时间
    public float heavyAttackMoveDuration = 0.6f; // 重击移动持续时间

    [Header("引用")]
    public PlayerController playerController; // 玩家控制器引用
    public WeaponManager weaponManager;       // 武器管理器引用
    
    [Header("输入系统")]
    private InputManager inputManager; // 输入管理器引用
    private bool useNewInputSystem = true; // 是否使用新输入系统

    // 攻击状态
    public enum AttackType
    {
        None,
        Light,   // 轻击 - 鼠标左键
        Heavy,   // 重击 - 鼠标右键
        Special  // 特殊攻击 - V键
    }

    // 私有变量
    private AttackType currentAttackType = AttackType.None;
    private bool isAttacking = false;
    private float lastAttackTime = 0f;
    private Animator animator;
    private Rigidbody rb;

    // 动画参数哈希值
    private int attackLightTriggerHash;
    private int attackHeavyTriggerHash;
    private int attackSpecialTriggerHash;
    private int isAttackingHash;
    private int attackTypeHash;

    private void Start()
    {
        // 获取组件引用
        if (playerController == null)
            playerController = GetComponent<PlayerController>();

        if (weaponManager == null)
            weaponManager = GetComponent<WeaponManager>();

        animator = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody>();

        if (animator == null)
        {
            Debug.LogError("找不到Animator组件！");
            enabled = false;
            return;
        }

        // 缓存动画参数哈希值
        attackLightTriggerHash = Animator.StringToHash("AttackLight");
        attackHeavyTriggerHash = Animator.StringToHash("AttackHeavy");
        attackSpecialTriggerHash = Animator.StringToHash("AttackSpecial");
        isAttackingHash = Animator.StringToHash("IsAttacking");
        attackTypeHash = Animator.StringToHash("AttackType");

        // 获取或创建输入管理器
        inputManager = InputManager.Instance;
        
        // 订阅输入事件
        if (useNewInputSystem && inputManager != null)
        {
            inputManager.OnLightAttack += HandleLightAttackInput;
            inputManager.OnHeavyAttack += HandleHeavyAttackInput;
            inputManager.OnSpecialAttack += HandleSpecialAttackInput;
            DebugLog("已订阅输入管理器事件");
        }

        DebugLog("武器攻击管理器已初始化");
    }
    
    private void OnDestroy()
    {
        // 取消订阅输入事件
        if (inputManager != null)
        {
            inputManager.OnLightAttack -= HandleLightAttackInput;
            inputManager.OnHeavyAttack -= HandleHeavyAttackInput;
            inputManager.OnSpecialAttack -= HandleSpecialAttackInput;
        }
    }

    private void Update()
    {
        // 如果正在攻击或者没有装备武器，不处理新的攻击输入
        if (isAttacking || !CanAttack())
            return;

        // 检测攻击输入（仅在不使用新输入系统时）
        if (!useNewInputSystem)
        {
            if (Input.GetMouseButtonDown(0)) // 左键 - 轻击
            {
                TriggerAttack(AttackType.Light);
            }
            else if (Input.GetMouseButtonDown(1)) // 右键 - 重击
            {
                TriggerAttack(AttackType.Heavy);
            }
            else if (Input.GetKeyDown(KeyCode.V)) // V键 - 特殊攻击
            {
                TriggerAttack(AttackType.Special);
            }
        }
    }

    private void FixedUpdate()
    {
        // 处理特殊攻击时的向前移动
        if (isSpecialAttacking && allowSpecialAttackMovement)
        {
            // 计算特殊攻击已经进行的时间
            float elapsedTime = Time.time - specialAttackStartTime;
            
            // 如果在移动持续时间内，应用向前移动
            if (elapsedTime <= specialAttackMoveDuration)
            {
                // 获取角色前方向量
                Vector3 forwardDirection = transform.forward;
                
                // 应用向前移动
                if (rb != null)
                {
                    // 保留垂直速度，只修改水平速度
                    Vector3 currentVelocity = rb.velocity;
                    Vector3 newVelocity = forwardDirection * specialAttackMoveSpeed;
                    newVelocity.y = currentVelocity.y; // 保持原有的垂直速度
                    
                    rb.velocity = newVelocity;
                    DebugLog($"特殊攻击移动: 速度={newVelocity.magnitude:F2}");
                }
            }
        }
        
        // 处理重击时的向前移动
        if (isHeavyAttacking && allowHeavyAttackMovement)
        {
            // 计算重击已经进行的时间
            float elapsedTime = Time.time - heavyAttackStartTime;
            
            // 如果在移动持续时间内，应用向前移动
            if (elapsedTime <= heavyAttackMoveDuration)
            {
                // 获取角色前方向量
                Vector3 forwardDirection = transform.forward;
                
                // 应用向前移动
                if (rb != null)
                {
                    // 保留垂直速度，只修改水平速度
                    Vector3 currentVelocity = rb.velocity;
                    Vector3 newVelocity = forwardDirection * heavyAttackMoveSpeed;
                    newVelocity.y = currentVelocity.y; // 保持原有的垂直速度
                    
                    rb.velocity = newVelocity;
                    DebugLog($"重击移动: 速度={newVelocity.magnitude:F2}");
                }
            }
        }
    }

    #region 输入事件处理
    /// <summary>
    /// 处理轻击输入事件
    /// </summary>
    private void HandleLightAttackInput()
    {
        if (!isAttacking && CanAttack())
        {
            TriggerAttack(AttackType.Light);
        }
    }

    /// <summary>
    /// 处理重击输入事件
    /// </summary>
    private void HandleHeavyAttackInput()
    {
        if (!isAttacking && CanAttack())
        {
            TriggerAttack(AttackType.Heavy);
        }
    }

    /// <summary>
    /// 处理特殊攻击输入事件
    /// </summary>
    private void HandleSpecialAttackInput()
    {
        if (!isAttacking && CanAttack())
        {
            TriggerAttack(AttackType.Special);
        }
    }
    #endregion

    /// <summary>
    /// 触发攻击动作
    /// </summary>
    public void TriggerAttack(AttackType attackType)
    {
        // 检查冷却时间
        if (Time.time - lastAttackTime < attackCooldown)
            return;

        // 检查是否可以攻击（有武器且在合适的状态）
        if (!CanAttack())
            return;

        // 设置当前攻击类型
        currentAttackType = attackType;
        isAttacking = true;
        lastAttackTime = Time.time;

        // 设置动画参数
        animator.SetBool(isAttackingHash, true);
        animator.SetInteger(attackTypeHash, (int)attackType);

        // 如果是特殊攻击，设置特殊攻击状态
        if (attackType == AttackType.Special)
        {
            isSpecialAttacking = true;
            specialAttackStartTime = Time.time;
            DebugLog("开始特殊攻击移动");
        }
        // 如果是重击，设置重击状态
        else if (attackType == AttackType.Heavy)
        {
            isHeavyAttacking = true;
            heavyAttackStartTime = Time.time;
            DebugLog("开始重击移动");
        }

        // 根据攻击类型触发对应的动画
        switch (attackType)
        {
            case AttackType.Light:
                animator.SetTrigger(attackLightTriggerHash);
                DebugLog("触发轻击攻击");
                break;
            case AttackType.Heavy:
                animator.SetTrigger(attackHeavyTriggerHash);
                DebugLog("触发重击攻击");
                break;
            case AttackType.Special:
                animator.SetTrigger(attackSpecialTriggerHash);
                DebugLog("触发特殊攻击");
                break;
        }

        // 通知PlayerController进入攻击状态
        if (playerController != null)
        {
            playerController.EnterAttackState();
        }
    }

    /// <summary>
    /// 检查是否可以发起攻击
    /// </summary>
    private bool CanAttack()
    {
        // 必须有武器装备（非空手状态）
        if (weaponManager == null || !weaponManager.HasWeaponEquipped())
        {
            return false;
        }

        // 必须在空闲或行走状态
        if (playerController == null)
            return false;

        return playerController.CanEnterAttackState();
    }

    /// <summary>
    /// 攻击动画开始事件（通过动画事件调用）
    /// </summary>
    public void OnAttackStart()
    {
        DebugLog("攻击开始");
        // 这里可以添加攻击开始时的逻辑，如音效等
    }

    /// <summary>
    /// 攻击判定时间点事件（通过动画事件调用）
    /// </summary>
    public void OnAttackImpact()
    {
        DebugLog("攻击判定点");
        // 这里可以添加攻击判定逻辑，如伤害计算等（预留）
    }

    /// <summary>
    /// 攻击动画结束事件（通过动画事件调用）
    /// </summary>
    public void OnAttackEnd()
    {
        DebugLog("攻击结束");
        isAttacking = false;
        isSpecialAttacking = false; // 重置特殊攻击状态
        isHeavyAttacking = false; // 重置重击状态
        currentAttackType = AttackType.None;
        animator.SetBool(isAttackingHash, false);
        animator.SetInteger(attackTypeHash, 0);

        // 通知PlayerController恢复到空闲状态
        if (playerController != null)
        {
            playerController.ExitAttackState();
        }
    }

    /// <summary>
    /// 获取当前攻击类型
    /// </summary>
    public AttackType GetCurrentAttackType()
    {
        return currentAttackType;
    }

    /// <summary>
    /// 是否正在攻击
    /// </summary>
    public bool IsAttacking()
    {
        return isAttacking;
    }

    /// <summary>
    /// 调试日志
    /// </summary>
    private void DebugLog(string message)
    {
        if (showDebugLogs)
        {
            Debug.Log($"[WeaponAttackManager] {message}");
        }
    }
}