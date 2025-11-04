using UnityEngine;

public class DanceCameraController : MonoBehaviour
{
    [Header("目标设置")]
    public Transform target;            // 玩家角色
    public float frontDistance = 3.0f;  // 前方距离
    public float viewHeight = 1.5f;     // 视角高度
    public float lookAtOffset = 0.8f;   // 注视点高度偏移
    
    [Header("相机设置")]
    public float smoothTime = 0.1f;     // 平滑过渡时间（秒）
    
    [Header("舞蹈视角设置")]
    public bool lockCameraWhileDancing = true; // 是否在跳舞时锁定摄像机视角
    public Vector3 danceViewOffset = new Vector3(0, 0, 0); // 舞蹈视角的额外偏移
    
    [Header("调试")]
    public bool showDebugLines = true;  // 在Scene视图中显示调试线条
    
    // 引用
    private PlayerController playerController;
    private Camera cameraComponent;
    private Vector3 fixedDancePosition; // 固定的舞蹈摄像机位置
    private Quaternion fixedDanceRotation; // 固定的舞蹈摄像机旋转
    private bool wasDancing = false; // 上一帧是否在跳舞
    
    // 速度缓存变量
    private Vector3 currentVelocity = Vector3.zero;
    
    // 初始化
    void Start()
    {
        // 获取摄像机组件
        cameraComponent = GetComponent<Camera>();
        if (cameraComponent == null)
        {
            Debug.LogError("错误：DanceCameraController需要附加到Camera对象上！");
            enabled = false;
            return;
        }
        
        // 默认禁用舞蹈摄像机
        cameraComponent.enabled = false;
        
        // 查找目标
        if (target == null)
        {
            var player = FindObjectOfType<PlayerController>();
            if (player != null)
            {
                target = player.transform;
                Debug.Log("舞蹈相机控制器自动找到玩家目标");
            }
            else
            {
                Debug.LogError("错误：找不到玩家目标！");
                enabled = false;
                return;
            }
        }
        
        // 获取PlayerController组件
        playerController = target.GetComponent<PlayerController>();
        if (playerController == null)
        {
            Debug.LogError("错误：目标对象没有PlayerController组件！");
            enabled = false;
            return;
        }
        
        // 立即将摄像机放置在正确位置，而不是等待第一次更新
        UpdateCameraPosition();
    }
    
    void LateUpdate()
    {
        if (target == null || playerController == null) return;
        
        // 获取当前舞蹈状态
        bool isDancing = playerController.IsDancing;
        
        // 根据舞蹈状态启用/禁用摄像机
        if (cameraComponent.enabled != isDancing)
        {
            cameraComponent.enabled = isDancing;
        }
        
        // 检测舞蹈状态变化
        if (isDancing && !wasDancing)
        {
            // 刚开始跳舞，记录固定的摄像机位置和旋转
            if (lockCameraWhileDancing)
            {
                fixedDancePosition = CalculateIdealPosition();
                fixedDanceRotation = CalculateIdealRotation();
                Debug.Log("舞蹈开始，已锁定舞蹈摄像机视角");
            }
        }
        
        // 更新摄像机位置
        if (isDancing && lockCameraWhileDancing)
        {
            // 使用固定的舞蹈摄像机位置和旋转，使用SmoothDamp实现更平滑的过渡
            transform.position = Vector3.SmoothDamp(transform.position, fixedDancePosition, ref currentVelocity, smoothTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, fixedDanceRotation, 1 - Mathf.Exp(-10f * Time.deltaTime));
        }
        else
        {
            // 正常更新摄像机位置
            UpdateCameraPosition();
        }
        
        // 记录当前舞蹈状态
        wasDancing = isDancing;
    }
    
    // 更新摄像机位置
    void UpdateCameraPosition()
    {
        // 计算理想位置
        Vector3 targetPosition = CalculateIdealPosition();
        
        // 平滑移动到理想位置，使用SmoothDamp实现更平滑的过渡
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref currentVelocity, smoothTime);
        
        // 设置摄像机旋转，使用指数插值实现更平滑的旋转
        transform.rotation = Quaternion.Slerp(transform.rotation, CalculateIdealRotation(), 1 - Mathf.Exp(-10f * Time.deltaTime));
    }
    
    // 计算理想的摄像机位置
    Vector3 CalculateIdealPosition()
    {
        // 获取角色前方方向（水平面上）
        Vector3 targetForward = target.forward;
        targetForward.y = 0;
        targetForward.Normalize();
        
        // 计算在角色前方的位置 - 使用正向的向量（与角色面对面）
        Vector3 idealPosition = target.position 
            + Vector3.up * viewHeight      // 高度偏移
            + targetForward * frontDistance // 前方距离（正号表示在角色面前）
            + danceViewOffset;              // 额外的舞蹈视角偏移
            
        return idealPosition;
    }
    
    // 计算理想的摄像机旋转
    Quaternion CalculateIdealRotation()
    {
        // 计算注视点
        Vector3 lookAtPoint = target.position + Vector3.up * viewHeight * lookAtOffset;
        
        // 创建一个临时的旋转，使摄像机看向注视点
        Vector3 direction = lookAtPoint - CalculateIdealPosition();
        return Quaternion.LookRotation(direction);
    }
    
    // 在Scene视图中可视化舞蹈相机位置和方向
    void OnDrawGizmosSelected()
    {
        if (!showDebugLines || target == null) return;
        
        // 计算理想位置
        Vector3 targetForward = target.forward;
        targetForward.y = 0;
        targetForward.Normalize();
        
        // 使用正向的向量
        Vector3 idealPosition = target.position + Vector3.up * viewHeight + targetForward * frontDistance + danceViewOffset;
        Vector3 lookPoint = target.position + Vector3.up * (viewHeight * lookAtOffset);
        
        // 绘制舞蹈相机位置
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(idealPosition, 0.2f);
        
        // 绘制从相机到角色的视线
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(idealPosition, lookPoint);
        
        // 绘制角色前方方向
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(target.position, target.position + targetForward * 2);
        
        // 如果正在跳舞且摄像机锁定，显示固定的摄像机位置
        if (Application.isPlaying && playerController != null && playerController.IsDancing && lockCameraWhileDancing)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(fixedDancePosition, 0.25f);
        }
    }
} 