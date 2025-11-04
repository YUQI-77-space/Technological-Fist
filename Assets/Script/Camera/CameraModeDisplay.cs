using UnityEngine;
using UnityEngine.UI;

public class CameraModeDisplay : MonoBehaviour
{
    [Header("UI引用")]
    public Text cameraInfoText;        // UI文本组件
    
    [Header("显示设置")]
    public float displayDuration = 3f;  // 显示持续时间
    public Color normalColor = Color.white;
    public Color demoColor = Color.green;
    public Color danceColor = Color.cyan;
    
    // 私有变量
    private CameraManager cameraManager;
    private float displayTimer = 0f;
    private bool isDisplaying = false;
    
    // 缓存上一次检测到的相机状态
    private bool lastMainActive = false;
    private bool lastDanceActive = false;
    private bool lastDemoActive = false;
    
    void Start()
    {
        // 查找相机管理器
        cameraManager = FindObjectOfType<CameraManager>();
        if (cameraManager == null)
        {
            Debug.LogError("错误：找不到CameraManager！");
            enabled = false;
            return;
        }
        
        // 查找文本组件
        if (cameraInfoText == null)
        {
            cameraInfoText = GetComponent<Text>();
            if (cameraInfoText == null)
            {
                Debug.LogError("错误：找不到Text组件！请手动指定或将此脚本附加到带有Text组件的GameObject上。");
                enabled = false;
                return;
            }
        }
        
        // 初始化隐藏文本
        cameraInfoText.enabled = false;
        
        // 初始化相机状态
        if (cameraManager.mainCamera) lastMainActive = cameraManager.mainCamera.enabled;
        if (cameraManager.danceCamera) lastDanceActive = cameraManager.danceCamera.enabled;
        if (cameraManager.demoCamera) lastDemoActive = cameraManager.demoCamera.enabled;
    }
    
    void Update()
    {
        // 检测相机状态变化
        CheckCameraStateChange();
        
        // 处理显示计时
        if (isDisplaying)
        {
            displayTimer -= Time.deltaTime;
            if (displayTimer <= 0)
            {
                isDisplaying = false;
                cameraInfoText.enabled = false;
            }
        }
        
        // 检测F5键按下（Demo相机切换键）
        if (Input.GetKeyDown(KeyCode.F5))
        {
            DisplayCameraMode("Demo相机模式", demoColor);
        }
    }
    
    void CheckCameraStateChange()
    {
        // 获取当前激活的相机
        bool isMainActive = cameraManager.mainCamera && cameraManager.mainCamera.enabled;
        bool isDanceActive = cameraManager.danceCamera && cameraManager.danceCamera.enabled;
        bool isDemoActive = cameraManager.demoCamera && cameraManager.demoCamera.enabled;
        
        // 检查相机状态是否发生变化
        bool stateChanged = (isMainActive != lastMainActive) || 
                            (isDanceActive != lastDanceActive) || 
                            (isDemoActive != lastDemoActive);
        
        // 如果状态发生变化，更新显示
        if (stateChanged)
        {
            // 更新缓存的状态
            lastMainActive = isMainActive;
            lastDanceActive = isDanceActive;
            lastDemoActive = isDemoActive;
            
            // 根据激活的相机显示相应信息
            if (isDemoActive)
            {
                DisplayCameraMode("Demo相机模式", demoColor);
            }
            else if (isDanceActive)
            {
                DisplayCameraMode("舞蹈相机模式", danceColor);
            }
            else if (isMainActive)
            {
                DisplayCameraMode("标准相机模式", normalColor);
            }
        }
    }
    
    void DisplayCameraMode(string message, Color textColor)
    {
        cameraInfoText.text = message;
        cameraInfoText.color = textColor;
        cameraInfoText.enabled = true;
        displayTimer = displayDuration;
        isDisplaying = true;
    }
} 