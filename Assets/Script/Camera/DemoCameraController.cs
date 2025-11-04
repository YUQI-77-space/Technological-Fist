using UnityEngine;

public class DemoCameraController : MonoBehaviour
{
    [Header("相机设置")]
    public float fieldOfView = 90f;        // 广角视野角度
    public Vector3 positionOffset = new Vector3(0, 4, 0);  // 相对于场景中心的位置偏移
    public Vector3 rotationAngles = new Vector3(30, 0, 0); // 相机旋转角度
    
    [Header("目标设置")]
    public Transform target;               // 跟踪的目标（通常是玩家）
    public Vector3 lookOffset = new Vector3(0, 1, 0); // 注视点偏移
    
    [Header("跟随设置")]
    public bool followTarget = true;       // 是否跟随目标
    public float smoothTime = 0.2f;        // 平滑过渡时间（秒）
    
    [Header("切换设置")]
    public KeyCode toggleKey = KeyCode.F5; // 切换相机的按键
    
    // 私有变量
    private Camera cameraComponent;
    private Vector3 initialPosition;
    private Quaternion initialRotation;
    private bool isActive = false;
    
    // 速度缓存变量
    private Vector3 currentVelocity = Vector3.zero;
    
    void Start()
    {
        // 获取相机组件
        cameraComponent = GetComponent<Camera>();
        if (cameraComponent == null)
        {
            Debug.LogError("错误：DemoCameraController需要附加到Camera对象上！");
            enabled = false;
            return;
        }
        
        // 设置广角视野
        cameraComponent.fieldOfView = fieldOfView;
        
        // 默认禁用Demo相机
        cameraComponent.enabled = false;
        
        // 查找目标（如果未设置）
        if (target == null)
        {
            var player = FindObjectOfType<PlayerController>();
            if (player != null)
            {
                target = player.transform;
                Debug.Log("Demo相机控制器自动找到玩家目标");
            }
        }
        
        // 初始化位置和旋转
        if (target != null && followTarget)
        {
            initialPosition = target.position + positionOffset;
        }
        else
        {
            initialPosition = transform.position;
        }
        
        initialRotation = Quaternion.Euler(rotationAngles);
        transform.rotation = initialRotation;
    }
    
    void Update()
    {
        // 处理相机切换
        if (Input.GetKeyDown(toggleKey))
        {
            isActive = !isActive;
            cameraComponent.enabled = isActive;
            
            // 通知CameraManager
            CameraManager cameraManager = FindObjectOfType<CameraManager>();
            if (cameraManager != null)
            {
                cameraManager.OnDemoCameraToggled(isActive);
            }
        }
    }
    
    void LateUpdate()
    {
        if (!isActive || target == null) return;
        
        // 计算目标位置
        Vector3 targetPosition = followTarget ? target.position + positionOffset : initialPosition;
        
        // 平滑移动到目标位置，使用SmoothDamp实现更平滑的过渡
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref currentVelocity, smoothTime);
        
        // 计算注视点
        Vector3 lookAtPoint = followTarget ? target.position + lookOffset : target.position;
        
        // 计算目标旋转
        Quaternion targetRotation = Quaternion.LookRotation(lookAtPoint - transform.position);
        
        // 使用指数插值实现更平滑的旋转
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 1 - Mathf.Exp(-10f * Time.deltaTime));
    }
    
    public void SetActive(bool active)
    {
        isActive = active;
        cameraComponent.enabled = active;
    }
    
    // 在Scene视图中可视化相机位置和方向
    void OnDrawGizmosSelected()
    {
        if (target == null) return;
        
        // 计算相机位置
        Vector3 cameraPosition = target.position + positionOffset;
        
        // 绘制相机位置
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(cameraPosition, 0.3f);
        
        // 绘制相机视线
        Vector3 lookPoint = target.position + lookOffset;
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(cameraPosition, lookPoint);
    }
} 