using UnityEngine;

/// <summary>
/// 可交互门类
/// 实现门的开关功能
/// </summary>
public class InteractableDoor : InteractableObject
{
    [Header("门设置")]
    public bool isOpen = false;  // 门是否打开
    public float openAngle = 90f;  // 打开角度
    public float openSpeed = 3f;  // 打开速度
    public bool canManuallyClose = true;  // 是否可以手动关闭
    
    [Header("动画设置")]
    public bool useAnimator = false;  // 是否使用动画器
    [Tooltip("动画参数名称，用于控制门的开关状态")]
    public string animParameterName = "character_nearby";  // 动画参数名称，默认为 character_nearby
    
    private Quaternion _closedRotation;  // 关闭时的旋转
    private Quaternion _openRotation;  // 打开时的旋转
    private float _targetAngle = 0f;  // 目标角度
    private float _currentAngle = 0f;  // 当前角度
    private Animator _animator;  // 动画器组件
    private int _animParameterHash;  // 动画参数哈希值
    
    protected override void Awake()
    {
        base.Awake();
        
        // 记录初始旋转作为关闭状态
        _closedRotation = transform.localRotation;
        
        // 计算打开时的旋转
        _openRotation = Quaternion.Euler(0, openAngle, 0) * _closedRotation;
        
        // 获取动画器组件
        _animator = GetComponent<Animator>();
        
        // 设置初始提示文本
        promptText = isOpen ? "关闭" : "打开";
        
        // 缓存动画参数哈希值，提高性能
        if (!string.IsNullOrEmpty(animParameterName) && _animator != null)
        {
            _animParameterHash = Animator.StringToHash(animParameterName);
        }
        
        // 如果初始状态为打开，直接设置旋转或动画状态
        if (isOpen)
        {
            if (useAnimator && _animator != null)
            {
                // 设置动画参数
                _animator.SetBool(_animParameterHash, true);
            }
            else
            {
                // 否则直接设置旋转
                transform.localRotation = _openRotation;
                _currentAngle = openAngle;
                _targetAngle = openAngle;
            }
        }
    }
    
    private void Update()
    {
        // 如果使用动画器，则不需要手动更新旋转
        if (useAnimator)
        {
            return;
        }
        
        // 平滑过渡到目标角度
        if (Mathf.Abs(_currentAngle - _targetAngle) > 0.1f)
        {
            _currentAngle = Mathf.Lerp(_currentAngle, _targetAngle, Time.deltaTime * openSpeed);
            transform.localRotation = Quaternion.Slerp(_closedRotation, _openRotation, _currentAngle / openAngle);
        }
    }
    
    /// <summary>
    /// 实现门的交互逻辑
    /// </summary>
    protected override void OnInteract()
    {
        if (isOpen && !canManuallyClose)
        {
            return;  // 如果门已打开且不能手动关闭，则不执行操作
        }
        
        isOpen = !isOpen;  // 切换门的状态
        
        // 更新提示文本
        promptText = isOpen ? "关闭" : "打开";
        
        if (useAnimator && _animator != null)
        {
            // 使用动画参数控制门的开关
            _animator.SetBool(_animParameterHash, isOpen);
        }
        else
        {
            // 使用旋转控制门的开关
            _targetAngle = isOpen ? openAngle : 0f;
        }
    }
    
    /// <summary>
    /// 手动设置门的状态
    /// </summary>
    public void SetDoorState(bool open)
    {
        if (isOpen != open)
        {
            // 只有在状态不同时才执行
            isOpen = open;
            
            // 更新提示文本
            promptText = isOpen ? "关闭" : "打开";
            
            if (useAnimator && _animator != null)
            {
                // 使用动画参数控制门的开关
                _animator.SetBool(_animParameterHash, isOpen);
            }
            else
            {
                // 使用旋转控制门的开关
                _targetAngle = isOpen ? openAngle : 0f;
            }
        }
    }
    
    /// <summary>
    /// 获取交互提示文本，根据门的状态动态变化
    /// </summary>
    public override string GetPromptText()
    {
        return promptText;
    }
    
    /// <summary>
    /// 在编辑器中验证设置
    /// </summary>
    private void OnValidate()
    {
        // 如果设置了使用动画器但没有Animator组件，显示警告
        if (useAnimator && GetComponent<Animator>() == null)
        {
            Debug.LogWarning("您启用了动画器控制，但未添加Animator组件。", this);
        }
    }
} 