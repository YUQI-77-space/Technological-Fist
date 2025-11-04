using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 可交互物体基类
/// 所有可交互物体都应继承自此类
/// </summary>
public abstract class InteractableObject : MonoBehaviour
{
    [Header("交互设置")]
    public string promptText = "交互";  // 交互提示文本
    public float interactionDistance = 3f;  // 交互距离
    public bool isInteractable = true;  // 是否可以交互
    
    [Header("交互反馈")]
    public bool playSound = true;  // 是否播放声音
    public AudioClip interactionSound;  // 交互声音
    public float soundVolume = 1f;  // 声音音量
    
    [Header("事件")]
    public UnityEvent onInteract;  // 交互事件
    
    private AudioSource _audioSource;  // 音频源
    
    protected virtual void Awake()
    {
        // 检查是否在正确的层
        if (gameObject.layer != LayerMask.NameToLayer("Interactable"))
        {
            Debug.LogWarning("可交互物体应该在'Interactable'层！", this);
        }
        
        // 添加音频源（如果需要）
        if (playSound && _audioSource == null)
        {
            _audioSource = gameObject.AddComponent<AudioSource>();
            _audioSource.playOnAwake = false;
            _audioSource.spatialBlend = 1.0f;  // 3D音效
            _audioSource.minDistance = 1.0f;
            _audioSource.maxDistance = 20.0f;
        }
    }
    
    /// <summary>
    /// 与物体交互的方法
    /// </summary>
    public virtual void Interact()
    {
        if (!isInteractable)
        {
            return;
        }
        
        // 播放声音
        if (playSound && interactionSound != null && _audioSource != null)
        {
            _audioSource.clip = interactionSound;
            _audioSource.volume = soundVolume;
            _audioSource.Play();
        }
        
        // 触发交互事件
        onInteract.Invoke();
        
        // 执行具体交互逻辑（由子类实现）
        OnInteract();
    }
    
    /// <summary>
    /// 具体的交互逻辑，由子类实现
    /// </summary>
    protected abstract void OnInteract();
    
    /// <summary>
    /// 获取交互提示文本
    /// </summary>
    /// <returns>交互提示文本</returns>
    public virtual string GetPromptText()
    {
        return promptText;
    }
    
    /// <summary>
    /// 获取交互距离
    /// </summary>
    /// <returns>交互距离</returns>
    public float GetInteractionDistance()
    {
        return interactionDistance;
    }
    
    /// <summary>
    /// 设置是否可交互
    /// </summary>
    /// <param name="interactable">是否可交互</param>
    public virtual void SetInteractable(bool interactable)
    {
        isInteractable = interactable;
    }
}