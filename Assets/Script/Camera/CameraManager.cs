using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [Header("摄像机引用")]
    public Camera mainCamera;         // 主摄像机（背面视角）
    public Camera danceCamera;        // 舞蹈摄像机（前面视角）
    public Camera demoCamera;         // Demo摄像机（广角俯视视角）
    
    [Header("目标引用")]
    public PlayerController player;   // 玩家控制器引用
    
    // 当前相机状态
    private enum CameraState { Main, Dance, Demo }
    private CameraState currentState = CameraState.Main;
    
    // 缓存组件引用
    private DanceCameraController danceCameraController;
    private DemoCameraController demoCameraController;
    
    void Awake()
    {
        // 查找并缓存组件引用
        FindCameraReferences();
        
        // 初始状态设置
        SetInitialCameraState();
    }
    
    void FindCameraReferences()
    {
        // 自动查找引用
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
            if (mainCamera == null)
            {
                Debug.LogError("错误：找不到主摄像机！");
            }
        }
        
        if (danceCamera == null)
        {
            // 尝试查找带有DanceCameraController的摄像机
            danceCameraController = FindObjectOfType<DanceCameraController>();
            if (danceCameraController != null)
            {
                danceCamera = danceCameraController.GetComponent<Camera>();
            }
            
            if (danceCamera == null)
            {
                Debug.LogError("错误：找不到舞蹈摄像机！请确保场景中有带有DanceCameraController组件的摄像机。");
            }
        }
        else
        {
            danceCameraController = danceCamera.GetComponent<DanceCameraController>();
        }
        
        if (demoCamera == null)
        {
            // 尝试查找带有DemoCameraController的摄像机
            demoCameraController = FindObjectOfType<DemoCameraController>();
            if (demoCameraController != null)
            {
                demoCamera = demoCameraController.GetComponent<Camera>();
            }
            
            if (demoCamera == null)
            {
                Debug.LogWarning("未找到Demo摄像机！如需使用Demo摄像机功能，请确保场景中有带有DemoCameraController组件的摄像机。");
            }
        }
        else
        {
            demoCameraController = demoCamera.GetComponent<DemoCameraController>();
        }
        
        if (player == null)
        {
            player = FindObjectOfType<PlayerController>();
            if (player == null)
            {
                Debug.LogError("错误：找不到PlayerController！");
            }
        }
    }
    
    void SetInitialCameraState()
    {
        // 初始状态：主摄像机启用，其他摄像机禁用
        if (mainCamera) mainCamera.enabled = true;
        if (danceCamera) danceCamera.enabled = false;
        if (demoCamera) demoCamera.enabled = false;
        
        currentState = CameraState.Main;
    }
    
    void LateUpdate()
    {
        if (player == null) return;
        
        // 获取当前舞蹈状态
        bool isDancing = player.IsDancing;
        
        // 根据当前状态和玩家状态决定是否需要切换相机
        switch (currentState)
        {
            case CameraState.Main:
                if (isDancing)
                {
                    SwitchToCamera(CameraState.Dance);
                }
                break;
                
            case CameraState.Dance:
                if (!isDancing)
                {
                    SwitchToCamera(CameraState.Main);
                }
                break;
                
            case CameraState.Demo:
                // Demo相机状态下不自动切换，需要通过OnDemoCameraToggled方法切换
                break;
        }
    }
    
    // 切换到指定相机状态
    private void SwitchToCamera(CameraState newState)
    {
        // 如果状态相同，不做任何操作
        if (currentState == newState) return;
        
        // 先禁用所有相机
        if (mainCamera) mainCamera.enabled = false;
        if (danceCamera) danceCamera.enabled = false;
        if (demoCamera) demoCamera.enabled = false;
        
        // 根据新状态启用对应相机
        switch (newState)
        {
            case CameraState.Main:
                if (mainCamera) mainCamera.enabled = true;
                Debug.Log("切换回主摄像机");
                break;
                
            case CameraState.Dance:
                if (danceCamera) danceCamera.enabled = true;
                Debug.Log("切换到舞蹈摄像机");
                break;
                
            case CameraState.Demo:
                if (demoCamera) demoCamera.enabled = true;
                Debug.Log("切换到Demo摄像机");
                break;
        }
        
        // 更新当前状态
        currentState = newState;
    }
    
    // 当Demo相机状态改变时调用此方法
    public void OnDemoCameraToggled(bool isActive)
    {
        if (isActive)
        {
            SwitchToCamera(CameraState.Demo);
        }
        else
        {
            // 退出Demo模式时，根据玩家舞蹈状态切换到对应相机
            bool isDancing = player != null && player.IsDancing;
            SwitchToCamera(isDancing ? CameraState.Dance : CameraState.Main);
        }
    }
}
