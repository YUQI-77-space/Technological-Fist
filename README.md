# 🥊 科技拳头 (Technological Fist)

<div align="center">

![Unity](https://img.shields.io/badge/Unity-2021.3+-black.svg?style=flat-square&logo=unity)
![C#](https://img.shields.io/badge/C%23-239120?style=flat-square&logo=c-sharp&logoColor=white)
![License](https://img.shields.io/badge/License-MIT-blue.svg?style=flat-square)
![Status](https://img.shields.io/badge/Status-In%20Development-yellow.svg?style=flat-square)

一个基于Unity 3D开发的第三人称动作游戏，具有完整的角色控制、武器系统和交互机制。

[特性](#-核心特性) • [快速开始](#-快速开始) • [系统架构](#-系统架构) • [开发文档](#-开发文档) • [贡献指南](#-贡献指南)

</div>

---

## 📋 目录

- [核心特性](#-核心特性)
- [快速开始](#-快速开始)
- [系统架构](#-系统架构)
- [项目结构](#-项目结构)
- [游戏系统](#-游戏系统)
- [开发文档](#-开发文档)
- [技术栈](#-技术栈)
- [开发路线图](#-开发路线图)
- [贡献指南](#-贡献指南)
- [许可证](#-许可证)

---

## 🎮 核心特性

### 角色控制系统
- ✨ **流畅的移动系统** - 支持行走、奔跑、跳跃等基础动作
- 🎭 **动画状态机** - 完整的角色动画系统，包含多种状态转换
- 💃 **特殊动作** - 舞蹈等特殊动作系统

### 武器系统
- ⚔️ **多武器切换** - 支持在空手和多种武器之间无缝切换
- 🎯 **攻击系统** - 轻击、重击、特殊攻击三种攻击方式
- 📊 **武器数据库** - 可配置的武器属性系统
- 🛠️ **配置工具** - 运行时武器位置和旋转调整工具

### 交互系统
- 🖱️ **屏幕空间UI** - 优化的交互提示系统
- 🚪 **可交互物体** - 门、开关等多种可交互元素
- 📍 **智能检测** - 基于射线检测的交互识别

### 相机系统
- 📹 **多相机切换** - 第三人称跟随相机和特殊场景相机
- 🎬 **平滑跟随** - 流畅的相机跟随和旋转
- 🧱 **碰撞检测** - 防止相机穿墙的智能系统

---

## 🚀 快速开始

### 环境要求

- **Unity版本**: 2021.3 或更高
- **操作系统**: Windows 10/11, macOS, Linux
- **.NET版本**: .NET Standard 2.1

### 安装步骤

1. **克隆仓库**
```bash
git clone https://github.com/YUQI-77-space/Technological-Fist.git
cd Technological-Fist
```

2. **使用Unity Hub打开项目**
   - 打开Unity Hub
   - 点击"添加"并选择项目文件夹
   - 选择合适的Unity版本打开项目

3. **等待Unity导入资源**
   - 首次打开项目时，Unity会自动导入所有资源
   - 这个过程可能需要几分钟时间

4. **打开场景**
   - 导航到 `Assets/Sence/`
   - 打开 `Technological Fist.unity` 场景

5. **运行游戏**
   - 点击Unity编辑器顶部的播放按钮
   - 开始体验游戏

### 基本操作

| 操作 | 按键 |
|------|------|
| 移动 | `W` `A` `S` `D` |
| 奔跑 | `Left Shift` + 移动键 |
| 跳跃 | `Space` |
| 交互 | `E` |
| 武器切换 | `Q` |
| 轻击 | `鼠标左键` |
| 重击 | `鼠标右键` |
| 特殊攻击 | `V` |
| 舞蹈 | `B` |
| 相机旋转 | `鼠标移动` |

---

## 🏗️ 系统架构

```
┌─────────────────────────────────────────────────────┐
│                   Game Manager                       │
│                 (游戏管理器)                          │
└──────────────┬──────────────────────────────────────┘
               │
     ┌─────────┴─────────┬──────────────┬──────────────┐
     ▼                   ▼              ▼              ▼
┌──────────┐      ┌─────────────┐ ┌──────────┐  ┌─────────┐
│  Player  │      │   Weapon    │ │  Camera  │  │   UI    │
│ Controller│◄────►│   Manager   │ │  Manager │  │ Manager │
└────┬─────┘      └──────┬──────┘ └────┬─────┘  └────┬────┘
     │                   │              │             │
     │            ┌──────┴──────┐       │             │
     │            ▼             ▼       │             │
     │      ┌──────────┐ ┌──────────┐  │             │
     │      │  Weapon  │ │  Weapon  │  │             │
     │      │   Data   │ │  Attack  │  │             │
     │      │ Database │ │  Manager │  │             │
     │      └──────────┘ └──────────┘  │             │
     │                                  │             │
     └──────────────────────────────────┴─────────────┘
                         │
                         ▼
              ┌─────────────────┐
              │   Interactable  │
              │     Objects     │
              └─────────────────┘
```

### 核心组件关系

```mermaid
graph TD
    A[PlayerController] --> B[WeaponManager]
    A --> C[InputManager]
    A --> D[Animator]
    B --> E[WeaponDatabase]
    B --> F[WeaponAttackManager]
    F --> D
    G[CameraManager] --> H[ThirdPersonCamera]
    G --> I[DanceCameraController]
    J[ScreenInteractionManager] --> K[ScreenSpaceInteractionUI]
    J --> L[InteractableObject]
    L --> M[InteractableDoor]
    A --> J
    H --> A
```

---

## 📁 项目结构

```
Technological Fist/
├── Assets/
│   ├── Script/                    # 所有C#脚本
│   │   ├── Player/               # 角色控制相关脚本
│   │   │   └── PlayerController.cs
│   │   ├── Camera/               # 相机系统脚本
│   │   │   ├── CameraManager.cs
│   │   │   ├── ThirdPersonCamera.cs
│   │   │   └── DanceCameraController.cs
│   │   ├── Weapon/               # 武器系统脚本
│   │   │   ├── WeaponManager.cs
│   │   │   ├── WeaponData.cs
│   │   │   ├── WeaponDatabase.cs
│   │   │   ├── WeaponConfigurationTool.cs
│   │   │   └── WeaponAttackManager.cs
│   │   ├── Interactable/         # 交互系统脚本
│   │   │   ├── InteractableObject.cs
│   │   │   └── InteractableDoor.cs
│   │   ├── UI/                   # UI系统脚本
│   │   │   ├── ScreenInteractionManager.cs
│   │   │   └── ScreenSpaceInteractionUI.cs
│   │   ├── Input/                # 输入管理脚本
│   │   │   └── InputManager.cs
│   │   ├── GameManager.cs        # 游戏管理器
│   │   └── GameInitializer.cs    # 游戏初始化器
│   │
│   ├── Resources/                 # 资源文件
│   │   ├── Animation/            # 动画资源
│   │   │   ├── BasicCharacterActions/  # 基础角色动作
│   │   │   ├── ItemAnimation/          # 物品动画
│   │   │   └── WeaponAttackAction/     # 武器攻击动画
│   │   ├── Weapons/              # 武器预制体
│   │   ├── UI/                   # UI预制体
│   │   └── Fonts/                # 字体资源
│   │
│   ├── Sence/                     # 游戏场景
│   │   └── Technological Fist.unity
│   │
│   ├── Models/                    # 3D模型
│   ├── Prefabs/                   # 预制体
│   └── InputSystem/               # 输入系统配置
│
├── ProjectSettings/               # Unity项目设置
└── Packages/                      # Unity包管理
```

---

## 🎯 游戏系统

### 1. 角色控制系统

**PlayerController.cs** 是游戏的核心组件，负责处理所有玩家输入和角色行为。

#### 主要功能
- 基础移动（行走/奔跑）
- 跳跃系统
- 状态管理（空闲、行走、奔跑、跳跃、攻击等）
- 动画控制集成

#### 状态机
```csharp
public enum MovementState {
    Idle,           // 空闲
    Walking,        // 行走
    Running,        // 奔跑
    Jumping,        // 跳跃
    Falling,        // 下落
    Dancing,        // 舞蹈
    WeaponDrawing,  // 拔出武器
    WeaponSheathing,// 收起武器
    Attacking       // 攻击中
}
```

---

### 2. 武器系统

完整的武器管理和切换系统，支持多种武器类型。

#### 武器数据结构
```csharp
public class WeaponData {
    public int id;                    // 武器ID
    public string name;               // 武器名称
    public string prefabPath;         // 预制体路径
    public Vector3 positionOffset;    // 位置偏移
    public Vector3 rotationOffset;    // 旋转角度偏移
    public float attackPower;         // 攻击力
}
```

#### 默认武器
- **空手** (ID: 0) - 默认状态
- **单手斧** (ID: 1) - 近战武器
- **单手狼牙棒** (ID: 2) - 重型武器
- **单手矛** (ID: 3) - 长柄武器

#### 武器切换流程
1. 玩家按下Q键
2. 检查当前状态是否允许切换
3. 播放拔出/收起动画
4. 在动画事件中实际切换武器
5. 切换完成后恢复正常状态

---

### 3. 攻击系统

**WeaponAttackManager.cs** 实现了完整的攻击系统。

#### 攻击类型
- **轻击** (Light Attack) - 快速攻击，伤害较低
- **重击** (Heavy Attack) - 慢速攻击，伤害较高
- **特殊攻击** (Special Attack) - 独特攻击，带有位移效果

#### 攻击特性
- 攻击只能在空闲和行走状态触发
- 攻击动画不可被打断
- 特殊攻击支持向前冲刺
- 每种武器有独特的攻击动画

---

### 4. 交互系统

基于屏幕空间UI的交互系统，提供直观的交互体验。

#### 组件
- **ScreenInteractionManager** - 交互检测和管理
- **ScreenSpaceInteractionUI** - UI显示控制
- **InteractableObject** - 可交互物体基类
- **InteractableDoor** - 门的具体实现

#### 交互流程
```
射线检测 → 发现可交互物体 → 显示UI提示 → 玩家按E → 执行交互 → 隐藏UI
```

---

### 5. 相机系统

多相机系统，根据游戏状态自动切换。

#### 相机类型
- **第三人称相机** - 正常游戏时使用
- **舞蹈相机** - 舞蹈模式专用前置相机

#### 特性
- 平滑跟随玩家
- 鼠标控制视角
- 自动避免穿墙
- 可配置的跟随参数

---

## 📚 开发文档

### 代码规范

#### 命名约定
```csharp
// 类名 - PascalCase
public class PlayerController { }

// 公共属性/方法 - PascalCase
public float JumpForce { get; set; }
public void HandleMovement() { }

// 私有变量 - camelCase with underscore prefix
private float _currentSpeed;
private bool _isGrounded;

// 序列化字段 - camelCase
[SerializeField] private float walkSpeed = 2.0f;
```

#### 代码组织
```csharp
public class ExampleClass : MonoBehaviour
{
    #region Serialized Fields
    [Header("Movement Settings")]
    [SerializeField] private float speed = 5.0f;
    #endregion

    #region Private Fields
    private Rigidbody _rb;
    private int _currentStateHash;
    #endregion

    #region Unity Lifecycle
    private void Awake() { }
    private void Start() { }
    private void Update() { }
    #endregion

    #region Public Methods
    public void Move() { }
    #endregion

    #region Private Methods
    private void CalculateMovement() { }
    #endregion
}
```

### 性能优化建议

1. **缓存组件引用**
```csharp
// ❌ 不推荐
void Update() {
    GetComponent<Rigidbody>().velocity = Vector3.zero;
}

// ✅ 推荐
private Rigidbody _rb;
void Awake() {
    _rb = GetComponent<Rigidbody>();
}
void Update() {
    _rb.velocity = Vector3.zero;
}
```

2. **使用StringToHash缓存动画参数**
```csharp
// 在Awake或Start中缓存
private int _jumpTriggerHash;
void Awake() {
    _jumpTriggerHash = Animator.StringToHash("Jump");
}

// 使用时直接调用哈希值
animator.SetTrigger(_jumpTriggerHash);
```

3. **避免在Update中进行复杂计算**
```csharp
// ❌ 不推荐
void Update() {
    // 复杂的查找和计算
}

// ✅ 推荐 - 使用协程或定时器
IEnumerator PeriodicUpdate() {
    while(true) {
        // 复杂计算
        yield return new WaitForSeconds(0.5f);
    }
}
```

---

## 🛠️ 技术栈

| 技术 | 用途 |
|------|------|
| ![Unity](https://img.shields.io/badge/Unity-000000?style=for-the-badge&logo=unity&logoColor=white) | 游戏引擎 |
| ![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white) | 编程语言 |
| ![TextMeshPro](https://img.shields.io/badge/TextMeshPro-FFFFFF?style=for-the-badge) | 文本渲染 |
| ![Cinemachine](https://img.shields.io/badge/Cinemachine-000000?style=for-the-badge) | 相机系统 |
| ![Input System](https://img.shields.io/badge/Input_System-000000?style=for-the-badge) | 输入管理 |
| ![URP](https://img.shields.io/badge/URP-000000?style=for-the-badge) | 渲染管线 |

---

## 🗺️ 开发路线图

### ✅ 已完成 (v0.1 - v0.3)
- [x] 角色控制系统
- [x] 相机系统
- [x] 交互系统
- [x] 武器切换系统
- [x] 武器攻击系统

### 🚧 开发中 (v0.4)
- [ ] 武器伤害计算
- [ ] 敌人AI系统基础
- [ ] 战斗反馈效果
- [ ] UI系统完善

### 📋 计划中 (v0.5+)
- [ ] 完整的敌人AI
- [ ] 任务系统
- [ ] 装备系统
- [ ] 技能系统
- [ ] 多场景支持
- [ ] 存档系统
- [ ] 音效和音乐系统
- [ ] 特效和后处理优化

### 🎯 未来展望 (v1.0+)
- [ ] 剧情模式
- [ ] Boss战斗
- [ ] 多人联机
- [ ] 成就系统
- [ ] 自定义角色

---

## 🤝 贡献指南

我们欢迎所有形式的贡献！无论是报告bug、提出新功能建议，还是直接提交代码。

### 如何贡献

1. **Fork 这个仓库**
2. **创建你的特性分支**
   ```bash
   git checkout -b feature/AmazingFeature
   ```
3. **提交你的更改**
   ```bash
   git commit -m 'Add some AmazingFeature'
   ```
4. **推送到分支**
   ```bash
   git push origin feature/AmazingFeature
   ```
5. **开启一个 Pull Request**

### 代码审查流程

- 所有提交必须通过代码审查
- 确保代码符合项目的编码规范
- 添加必要的测试和文档
- 确保没有引入新的警告或错误

### 报告 Bug

使用 [GitHub Issues](https://github.com/YUQI-77-space/Technological-Fist/issues) 报告bug，请包含：
- 详细的问题描述
- 复现步骤
- 期望的行为
- 实际的行为
- 截图（如果适用）
- Unity版本和操作系统信息

---

## 📄 许可证

本项目采用 MIT 许可证 - 查看 [LICENSE](LICENSE) 文件了解详情。

---

## 👥 开发团队

- **项目负责人**: YUQI-77-space
- **主程序**: YUQI-77-space

---

## 📧 联系方式

- **GitHub**: [@YUQI-77-space](https://github.com/YUQI-77-space)
- **Project Link**: [https://github.com/YUQI-77-space/Technological-Fist](https://github.com/YUQI-77-space/Technological-Fist)

---

## 🙏 致谢

感谢以下资源和工具：

- Unity Technologies - 游戏引擎
- TextMesh Pro - 文本渲染
- 各种资源包的创作者
- 所有贡献者和支持者

---

<div align="center">

**⭐ 如果这个项目对你有帮助，请给它一个星标！⭐**

Made with ❤️ by YUQI-77-space

</div>

