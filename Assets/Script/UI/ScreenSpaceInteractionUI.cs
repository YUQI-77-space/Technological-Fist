using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro; // 添加TextMeshPro命名空间

/// <summary>
/// 屏幕空间交互UI管理器
/// 用于在屏幕上显示交互提示UI，而非在3D世界空间中
/// </summary>
public class ScreenSpaceInteractionUI : MonoBehaviour
{
    [Header("交互UI设置")]
    public GameObject interactionPromptPrefab;  // 交互提示预制体
    public float fadeInSpeed = 5f;  // 淡入速度
    public float fadeOutSpeed = 3f;  // 淡出速度
    
    [Header("UI位置设置")]
    [Tooltip("交互提示在屏幕上的位置")]
    public Vector2 screenPosition = new Vector2(0.5f, 0.3f);  // 默认在屏幕底部中间偏上位置
    
    [Header("交互图标设置")]
    public Image keyIcon;  // 按键图标
    [Tooltip("使用传统Text组件还是TextMeshPro组件")]
    public bool useTextMeshPro = true;  // 是否使用TextMeshPro
    [Tooltip("传统UI.Text组件 (useTextMeshPro = false时使用)")]
    public Text keyTextLegacy;  // 传统按键文本
    [Tooltip("传统UI.Text组件 (useTextMeshPro = false时使用)")]
    public Text promptTextLegacy;  // 传统提示文本
    [Tooltip("TextMeshPro文本组件 (useTextMeshPro = true时使用)")]
    public TMP_Text keyTextTMP;  // TextMeshPro按键文本
    [Tooltip("TextMeshPro文本组件 (useTextMeshPro = true时使用)")]
    public TMP_Text promptTextTMP;  // TextMeshPro提示文本
    
    [Header("UI布局设置")]
    [Tooltip("按键图标的相对位置偏移")]
    public Vector2 keyIconOffset = new Vector2(0f, 0f);  // 按键图标偏移
    [Tooltip("按键文本的相对位置偏移")]
    public Vector2 keyTextOffset = new Vector2(0f, 0f);  // 按键文本偏移
    [Tooltip("提示文本的相对位置偏移")]
    public Vector2 promptTextOffset = new Vector2(0f, 30f);  // 提示文本偏移，默认向上偏移30像素
    [Tooltip("按键图标的大小")]
    public Vector2 keyIconSize = new Vector2(50f, 50f);  // 按键图标大小
    
    [Header("性能优化")]
    [Tooltip("淡入淡出更新的时间间隔")]
    public float fadeUpdateInterval = 0.03f;  // 淡入淡出更新间隔
    
    private CanvasGroup _canvasGroup;  // Canvas组
    private bool _isVisible = false;  // 是否可见
    private float _currentAlpha = 0f;  // 当前透明度
    private float _fadeTimer = 0f;  // 淡入淡出计时器
    private string _currentPromptText = "";  // 当前提示文本
    
    private void Awake()
    {
        // 获取Canvas组件
        _canvasGroup = GetComponent<CanvasGroup>();
        if (_canvasGroup == null)
        {
            _canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
        
        // 初始状态为隐藏
        _canvasGroup.alpha = 0f;
        
        // 设置UI位置
        RectTransform rectTransform = GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            rectTransform.anchorMin = screenPosition;
            rectTransform.anchorMax = screenPosition;
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.anchoredPosition = Vector2.zero;
        }
        
        // 应用布局设置
        ApplyLayoutSettings();
    }
    
    /// <summary>
    /// 应用布局设置
    /// </summary>
    private void ApplyLayoutSettings()
    {
        // 设置按键图标位置和大小
        if (keyIcon != null)
        {
            RectTransform iconRect = keyIcon.GetComponent<RectTransform>();
            if (iconRect != null)
            {
                iconRect.anchoredPosition = keyIconOffset;
                iconRect.sizeDelta = keyIconSize;
            }
        }
        
        // 设置按键文本位置
        if (useTextMeshPro && keyTextTMP != null)
        {
            RectTransform keyTextRect = keyTextTMP.GetComponent<RectTransform>();
            if (keyTextRect != null)
            {
                keyTextRect.anchoredPosition = keyTextOffset;
            }
        }
        else if (!useTextMeshPro && keyTextLegacy != null)
        {
            RectTransform keyTextRect = keyTextLegacy.GetComponent<RectTransform>();
            if (keyTextRect != null)
            {
                keyTextRect.anchoredPosition = keyTextOffset;
            }
        }
        
        // 设置提示文本位置
        if (useTextMeshPro && promptTextTMP != null)
        {
            RectTransform promptTextRect = promptTextTMP.GetComponent<RectTransform>();
            if (promptTextRect != null)
            {
                promptTextRect.anchoredPosition = promptTextOffset;
            }
        }
        else if (!useTextMeshPro && promptTextLegacy != null)
        {
            RectTransform promptTextRect = promptTextLegacy.GetComponent<RectTransform>();
            if (promptTextRect != null)
            {
                promptTextRect.anchoredPosition = promptTextOffset;
            }
        }
    }
    
    private void Update()
    {
        // 降低淡入淡出更新频率
        _fadeTimer -= Time.deltaTime;
        if (_fadeTimer <= 0f)
        {
            UpdateFade();
            _fadeTimer = fadeUpdateInterval;
        }
    }
    
    /// <summary>
    /// 更新淡入淡出效果
    /// </summary>
    private void UpdateFade()
    {
        float targetAlpha = _isVisible ? 1f : 0f;
        
        // 如果当前透明度已经接近目标值，直接设置为目标值
        if (Mathf.Abs(_currentAlpha - targetAlpha) < 0.01f)
        {
            _currentAlpha = targetAlpha;
        }
        else
        {
            // 否则进行平滑过渡
            float speed = _isVisible ? fadeInSpeed : fadeOutSpeed;
            _currentAlpha = Mathf.MoveTowards(_currentAlpha, targetAlpha, fadeUpdateInterval * speed);
        }
        
        // 应用透明度
        if (_canvasGroup != null)
        {
            _canvasGroup.alpha = _currentAlpha;
        }
        
        // 如果完全不可见，禁用游戏对象以节省性能
        if (_currentAlpha <= 0.01f && gameObject.activeSelf && !_isVisible)
        {
            gameObject.SetActive(false);
        }
    }
    
    /// <summary>
    /// 显示交互提示
    /// </summary>
    /// <param name="show">是否显示</param>
    /// <param name="text">提示文本</param>
    public void ShowPrompt(bool show, string text = "")
    {
        _isVisible = show;
        
        if (show && !string.IsNullOrEmpty(text))
        {
            // 只有当文本发生变化时才更新
            if (text != _currentPromptText)
            {
                _currentPromptText = text;
                
                // 设置提示文本
                if (useTextMeshPro && promptTextTMP != null)
                {
                    promptTextTMP.text = text;
                }
                else if (!useTextMeshPro && promptTextLegacy != null)
                {
                    promptTextLegacy.text = text;
                }
            }
            
            // 确保游戏对象激活
            if (!gameObject.activeSelf)
            {
                gameObject.SetActive(true);
            }
        }
    }
    
    /// <summary>
    /// 设置按键图标
    /// </summary>
    /// <param name="keySprite">按键图标</param>
    public void SetKeyIcon(Sprite keySprite)
    {
        if (keyIcon != null && keySprite != null)
        {
            keyIcon.sprite = keySprite;
        }
    }
    
    /// <summary>
    /// 设置按键文本
    /// </summary>
    /// <param name="text">按键文本</param>
    public void SetKeyText(string text)
    {
        if (useTextMeshPro && keyTextTMP != null)
        {
            keyTextTMP.text = text;
        }
        else if (!useTextMeshPro && keyTextLegacy != null)
        {
            keyTextLegacy.text = text;
        }
    }
    
    /// <summary>
    /// 立即隐藏UI
    /// </summary>
    public void HideImmediately()
    {
        _isVisible = false;
        _currentAlpha = 0f;
        if (_canvasGroup != null)
        {
            _canvasGroup.alpha = 0f;
        }
        gameObject.SetActive(false);
    }
    
    /// <summary>
    /// 在运行时更新UI布局
    /// </summary>
    public void UpdateLayout()
    {
        ApplyLayoutSettings();
    }
    
    /// <summary>
    /// 在编辑器中验证设置
    /// </summary>
    private void OnValidate()
    {
        // 如果在编辑器中更改了设置，应用布局
        if (gameObject.activeInHierarchy)
        {
            ApplyLayoutSettings();
        }
        
        // 根据useTextMeshPro设置启用/禁用相应的文本组件
        if (Application.isEditor && !Application.isPlaying)
        {
            if (keyTextTMP != null) keyTextTMP.gameObject.SetActive(useTextMeshPro);
            if (promptTextTMP != null) promptTextTMP.gameObject.SetActive(useTextMeshPro);
            if (keyTextLegacy != null) keyTextLegacy.gameObject.SetActive(!useTextMeshPro);
            if (promptTextLegacy != null) promptTextLegacy.gameObject.SetActive(!useTextMeshPro);
        }
    }
} 