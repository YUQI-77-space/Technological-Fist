using UnityEngine;
using UnityEngine.InputSystem;
using System;

/// <summary>
/// 输入管理器，统一管理所有输入，支持键鼠和手柄
/// </summary>
public class InputManager : MonoBehaviour
{
    #region 单例实现
    private static InputManager _instance;
    public static InputManager Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject go = new GameObject("InputManager");
                _instance = go.AddComponent<InputManager>();
                DontDestroyOnLoad(go);
            }
            return _instance;
        }
    }
    #endregion

    #region 输入系统
    private GameplayInputActions _inputActions;
    #endregion

    #region 输入数据
    // 移动输入
    public Vector2 MovementInput { get; private set; }
    public bool SprintInput { get; private set; }
    
    // 视角输入
    public Vector2 LookInput { get; private set; }
    
    // 跳跃输入
    public bool JumpInput { get; private set; }
    public bool JumpInputDown { get; private set; }
    
    // 舞蹈输入
    public bool DanceInputDown { get; private set; }
    
    // 交互输入
    public bool InteractInputDown { get; private set; }
    
    // 武器切换输入
    public bool SwitchWeaponInputDown { get; private set; }
    
    // 攻击输入
    public bool LightAttackInputDown { get; private set; }
    public bool HeavyAttackInputDown { get; private set; }
    public bool SpecialAttackInputDown { get; private set; }
    #endregion

    #region 事件
    // 移动事件
    public event Action<Vector2> OnMovement;
    public event Action<bool> OnSprint;
    
    // 视角事件
    public event Action<Vector2> OnLook;
    
    // 跳跃事件
    public event Action OnJump;
    
    // 舞蹈事件
    public event Action OnDance;
    
    // 交互事件
    public event Action OnInteract;
    
    // 武器切换事件
    public event Action OnSwitchWeapon;
    
    // 攻击事件
    public event Action OnLightAttack;
    public event Action OnHeavyAttack;
    public event Action OnSpecialAttack;
    #endregion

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
        _inputActions = new GameplayInputActions();

        // 注册Player输入事件
        _inputActions.Player.Movement.performed += ctx => OnMovementPerformed(ctx.ReadValue<Vector2>());
        _inputActions.Player.Movement.canceled += ctx => OnMovementPerformed(Vector2.zero);
        
        _inputActions.Player.Look.performed += ctx => OnLookPerformed(ctx.ReadValue<Vector2>());
        _inputActions.Player.Look.canceled += ctx => OnLookPerformed(Vector2.zero);
        
        _inputActions.Player.Sprint.performed += ctx => OnSprintPerformed(true);
        _inputActions.Player.Sprint.canceled += ctx => OnSprintPerformed(false);
        
        _inputActions.Player.Jump.performed += ctx => OnJumpPerformed();
        _inputActions.Player.Dance.performed += ctx => OnDancePerformed();
        _inputActions.Player.Interact.performed += ctx => OnInteractPerformed();
        _inputActions.Player.SwitchWeapon.performed += ctx => OnSwitchWeaponPerformed();

        // 注册Combat输入事件
        _inputActions.Combat.LightAttack.performed += ctx => OnLightAttackPerformed();
        _inputActions.Combat.HeavyAttack.performed += ctx => OnHeavyAttackPerformed();
        _inputActions.Combat.SpecialAttack.performed += ctx => OnSpecialAttackPerformed();
    }

    private void OnEnable()
    {
        _inputActions.Enable();
    }

    private void OnDisable()
    {
        _inputActions.Disable();
    }

    private void Update()
    {
        // 重置单帧输入状态
        JumpInputDown = false;
        DanceInputDown = false;
        InteractInputDown = false;
        SwitchWeaponInputDown = false;
        LightAttackInputDown = false;
        HeavyAttackInputDown = false;
        SpecialAttackInputDown = false;
    }

    #region 输入事件处理
    private void OnMovementPerformed(Vector2 value)
    {
        MovementInput = value;
        OnMovement?.Invoke(value);
    }

    private void OnLookPerformed(Vector2 value)
    {
        LookInput = value;
        
        // 调试输出，仅当有明显的手柄输入时
        if (value.sqrMagnitude > 0.1f && IsUsingGamepad())
        {
            Debug.Log($"Look输入: {value}, 设备类型: {GetCurrentControllerType()}");
        }
        
        OnLook?.Invoke(value);
    }

    private void OnSprintPerformed(bool value)
    {
        SprintInput = value;
        OnSprint?.Invoke(value);
    }

    private void OnJumpPerformed()
    {
        JumpInput = true;
        JumpInputDown = true;
        OnJump?.Invoke();
    }

    private void OnDancePerformed()
    {
        DanceInputDown = true;
        OnDance?.Invoke();
    }

    private void OnInteractPerformed()
    {
        InteractInputDown = true;
        OnInteract?.Invoke();
    }

    private void OnSwitchWeaponPerformed()
    {
        SwitchWeaponInputDown = true;
        OnSwitchWeapon?.Invoke();
    }

    private void OnLightAttackPerformed()
    {
        LightAttackInputDown = true;
        OnLightAttack?.Invoke();
    }

    private void OnHeavyAttackPerformed()
    {
        HeavyAttackInputDown = true;
        OnHeavyAttack?.Invoke();
    }

    private void OnSpecialAttackPerformed()
    {
        SpecialAttackInputDown = true;
        OnSpecialAttack?.Invoke();
    }
    #endregion

    #region 兼容旧输入系统的方法
    /// <summary>
    /// 兼容旧输入系统的GetAxis方法
    /// </summary>
    public float GetAxis(string axisName)
    {
        switch (axisName)
        {
            case "Horizontal":
                return MovementInput.x;
            case "Vertical":
                return MovementInput.y;
            default:
                return 0f;
        }
    }

    /// <summary>
    /// 兼容旧输入系统的GetAxisRaw方法
    /// </summary>
    public float GetAxisRaw(string axisName)
    {
        switch (axisName)
        {
            case "Horizontal":
                // 检测是否为手柄输入（连续值）
                if (IsGamepadInput())
                {
                    // 对于手柄输入，保留原始值，不做离散化处理
                    return MovementInput.x;
                }
                else
                {
                    // 对于键盘输入，进行离散化处理
                    return Mathf.Approximately(MovementInput.x, 0) ? 0 : Mathf.Sign(MovementInput.x);
                }
            case "Vertical":
                // 检测是否为手柄输入（连续值）
                if (IsGamepadInput())
                {
                    // 对于手柄输入，保留原始值，不做离散化处理
                    return MovementInput.y;
                }
                else
                {
                    // 对于键盘输入，进行离散化处理
                    return Mathf.Approximately(MovementInput.y, 0) ? 0 : Mathf.Sign(MovementInput.y);
                }
            default:
                return 0f;
        }
    }

    /// <summary>
    /// 检测当前输入是否来自手柄
    /// </summary>
    private bool IsGamepadInput()
    {
        // 如果输入值不是接近0、1或-1，则很可能是手柄输入
        return ((Mathf.Abs(MovementInput.x) > 0.1f && Mathf.Abs(MovementInput.x) < 0.9f) ||
                (Mathf.Abs(MovementInput.y) > 0.1f && Mathf.Abs(MovementInput.y) < 0.9f));
    }

    /// <summary>
    /// 兼容旧输入系统的GetKey方法
    /// </summary>
    public bool GetKey(KeyCode key)
    {
        switch (key)
        {
            case KeyCode.LeftShift:
                return SprintInput;
            default:
                return false;
        }
    }

    /// <summary>
    /// 兼容旧输入系统的GetKeyDown方法
    /// </summary>
    public bool GetKeyDown(KeyCode key)
    {
        switch (key)
        {
            case KeyCode.Space:
                return JumpInputDown;
            case KeyCode.B:
                return DanceInputDown;
            case KeyCode.E:
                return InteractInputDown;
            case KeyCode.Q:
                return SwitchWeaponInputDown;
            case KeyCode.V:
                return SpecialAttackInputDown;
            default:
                return false;
        }
    }

    /// <summary>
    /// 兼容旧输入系统的GetMouseButtonDown方法
    /// </summary>
    public bool GetMouseButtonDown(int button)
    {
        switch (button)
        {
            case 0: // 左键
                return LightAttackInputDown;
            case 1: // 右键
                return HeavyAttackInputDown;
            default:
                return false;
        }
    }

    /// <summary>
    /// 兼容旧输入系统的GetButtonDown方法
    /// </summary>
    public bool GetButtonDown(string buttonName)
    {
        switch (buttonName)
        {
            case "Jump":
                return JumpInputDown;
            default:
                return false;
        }
    }
    #endregion

    /// <summary>
    /// 获取当前控制器类型
    /// </summary>
    public string GetCurrentControllerType()
    {
        if (_inputActions == null) return "未初始化";
        
        // 检查最后一个使用的设备
        if (Gamepad.current != null && Gamepad.current.wasUpdatedThisFrame)
        {
            return "手柄";
        }
        else if (Mouse.current != null && Mouse.current.wasUpdatedThisFrame)
        {
            return "鼠标";
        }
        else if (Keyboard.current != null && Keyboard.current.wasUpdatedThisFrame)
        {
            return "键盘";
        }
        
        return "未知";
    }
    
    /// <summary>
    /// 检查当前是否使用手柄输入
    /// </summary>
    public bool IsUsingGamepad()
    {
        return Gamepad.current != null && Gamepad.current.wasUpdatedThisFrame;
    }
} 