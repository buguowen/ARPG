# ARPG

## 1. 敌人AI

### 玩法

1. **自动巡逻行为**：

    - AI 在未发现玩家时，会在场景中按照预设的路点（`wayPoints`）移动。

2. **警觉与追击**：

    - 每帧 AI 都会检测玩家。
    - 当探测到玩家，AI 立即切入**追击状态**，开启跑步动画并利用导航系统追踪玩家。

    - 当玩家跑出视野范围时，AI 将自动丢失目标并返回**默认状态**。

3. **战斗与智能施法**：

    - 追击玩家到攻击距离内后，AI 会自动进入**攻击状态**（AttackState）。

    - 在攻击状态中，AI 会根据设置的攻击间隔，调用技能系统随机使用可用技能（UseRandomSkill）攻击玩家。

4. **死亡处理**：
    - AI 生命值为 0 时，自动转入**死亡状态**（DeadState），播放死亡动画并关闭 AI 状态机的行为逻辑更新（`fsm.enabled = false`）。
  
<img width="620" height="470" alt="GIF 2026-7-5 20-37-15" src="https://github.com/user-attachments/assets/44f46110-9ce1-4995-859e-b21ab344ba32" />
<img width="609" height="436" alt="GIF 2026-7-5 20-38-45" src="https://github.com/user-attachments/assets/79ab0f69-bfdd-4a1d-ab46-8b87558e5c04" />
<img width="1079" height="537" alt="GIF 2026-7-5 20-40-26" src="https://github.com/user-attachments/assets/a1926d1c-caca-46cf-9225-2d07a778bda9" />

### 技术栈

有限状态机 | NavMesh寻路 | 配置数据 | 反射

- **数据配置**

    - 通过解析 `AI.txt`，动态构建每个状态的转移字典

        ```
        [Idle]
        NoHealth>Dead
        SawTarget>Pursuit
        ```

    - 可以通过直接修改文本文件，来重新定义怪物的 AI 决策，无需修改 C# 代码

- **状态与触发条件的解耦**
    - 把状态（`FSMState`）和转换条件（`FSMTrigger`）拆分为独立的类。
        状态对象仅包含触发器列表，通过遍历触发器是否返回真（`HandleTriggle`）来判断是否发生状态改变。
    - 当需要新增触发条件时，只需新增一个 `FSMTrigger` 子类，而无需修改现有的状态逻辑
        当需要增加新状态时，只需新增一个 `FSMState` 子类。
- **FSM 核心基类**
    - **FSMBase**： AI 的驱动中心,   挂载在敌人游戏对象上。
        - 它在 `Start` 中初始化各个组件，并读取对应的 AI 配置文件。
        - 在 `Update` 里，依次执行当前状态的 `Reason` 判断以及 `ActionState` 执行。
        - 存储当前追击目标 `targetTF`、导航组件 `navAgent`、巡逻路点 `wayPoints` 等，为具体的 `FSMState` 提供数据和引用。
    - **FSMState**： 每个状态的模板类。
        - `map`：存储触发条件 ID 到目标状态 ID 的映射表。
        - `Triggers`：该状态拥有的触发器集合。
        - `Reason(FSMBase fsm)`：遍历所有 `Triggers`，一旦条件成立，便通过 `fsm.ChangeActiveState()` 发生状态转移。
        - `EnterState` / `ActionState` / `ExitState`：提供虚生命周期函数，让状态子类复写具体的行为。
    - **FSMTrigger**： 用于描述切换状态条件的抽象类。
        - `HandleTriggle(FSMBase fsm)` 返回一个 `bool` 值，代表当前条件是否满足。
- **反射**
    - 解析数据配置字典: 首先读取外部 AI 文本配置文件，解析并构建一个双层嵌套的配置字典
        - 数据结构：`Dictionary<string, Dictionary<string, string>>`
        - 映射关系：`Dictionary<状态名称, Dictionary<触发条件名称, 目标状态名称>>`
    - 动态创建状态实例: 系统遍历配置字典的外层 Key，利用反射机制动态组装并实例化对应的状态类
    -  动态加载触发器并绑定映射表: 对于每个状态实例，系统会进一步遍历其内层字典（触发条件与目标状态）

## 2.  技能系统

### 作用

- **单一职责**:  将技能数据（`SkillData`）、寻路选敌（`Selector`）、实施技能（`Deployer`）、技能效果（`Impact`）拆分到不同的类中
- **开闭原则**:  通过反射机制，新增效果只需遵循命名规范写一个 `FreezeImpactEffect` 类，在 `SkillData` 的数组里配上 `"Freeze"` 即可

### 技术栈

工厂模式 |  反射 | 对象池 | 策略模式 | 协程 | Unity动画事件

#### 1. 核心管理者

- **CharacterSkillManager**： 挂载在角色身上。初始化时通过资源管理器载入所有预制件；当角色试图释放技能时进行可用性校验（冷却与 SP），利用对象池生成特效判定体，并启动协程 `CoolTimeDown` 倒计时。
- **CharacterSkillSystem**： 控制角色的 Animator 播放对应的攻击动画（进入前摇）。它订阅了动画帧组件 AnimationEventBehaviour 的 `attackHandler` 事件，在动作挥出的特定一帧，触发真实的技能判定生成。

#### 2. 配置与组装工厂

- **SkillData (技能数据结构)**： 纯数据载体。内部包含技能的基础数值（攻击距离、角度、伤害、CD、消耗），以及描述算法的字符串参数：
    - `selectorType`（选敌策略，如 `Arc` 圆弧/扇形）
    - `impacts`（影响效果字符串数组，如 `["Damage", "CosSP"]`）
- **DeployConfigFactory (动态装配工厂)**： 使用 C# 反射根据 `SkillData` 中的字符串拼装对应的类，并使用 `Dictionary<string, object> cache` 对反射出的对象进行**静态缓存**，避免了重复调用反射带来的 CPU 性能损耗。

#### 3. 算法与效果策略

- **SkillDeployer (技能释放器基类)**： 所有具体释放器（如近战释放器 MeleeSkillDeployer）的基类。它定义了技能释放时的核心步骤：
    1. `CalculateTargets()`：调用选敌策略选择目标。
    2. `ImpactTargets()`：遍历执行所有影响效果策略。
- **IAttackSelector (范围选敌策略)**： 定义了筛选目标的算法接口。例如 ArcAttackSelector（扇形选敌），通过计算玩家与周边敌人之间的**向量夹角**，快速筛选出符合扇形或圆形范围内的敌人。
- **IImpactEffect (影响效果策略)**： 定义了当技能命中目标（或施展）时发生的效果修改。如 DamageImpactEffect 读取 `SkillData.damage` 对被击中者调用 `Damage()` 方法造成血量扣减。

## 3. 对象池

### 作用

* **循环复用**：生成对象时优先从池中提取并激活闲置（`SetActive(true)`）的对象，无空闲才创建。
* **延迟自动回收**：支持传入时间，通过协程自动计时并将对象设为隐藏（`SetActive(false)`）以回收。
* **状态自动重置**：复用对象时自动调用 IResetable 接口，清空残留数据。
* **池子内存清理**：切换场景时支持一键物理销毁池中所有对象，释放物理内存。

### 解决问题

* **解决掉帧卡顿**：用显隐操作代替频繁的 `Instantiate` 和 `Destroy`，消除垃圾回收（GC）引起的卡顿，保障动作游戏的流畅手感。
* **脏数据 Bug**：强制执行重置逻辑，防止出现复用对象时“生命值为0即死”、“粒子残留”或“速度方向异常”等业务 Bug。
* **精简代码**：将判定体、特效等物体的寿命管理统一托管给对象池，减少了子弹、粒子脚本中重复编写的自毁计时逻辑。

### 技术栈

接口 | 集合 | 协程 | 单例

* **接口解耦**：使用 `IResetable` 接口解耦重置逻辑。
* **缓存容器**：使用 `Dictionary<string, List<GameObject>>` 作为对象缓存仓库。
* **Unity 协程**：使用协程处理延迟回收（非阻塞、不干扰主线程）。
* **单例模式**：继承自 `MonoSingleton` 以支持全局静态便捷访问。

* **`CreateObject` 流程**：在字典列表中筛选 `activeInHierarchy == false` 的对象 $\rightarrow$ 找到则调用 `UseObject()` 移动、激活并执行 `OnReset()` ；若无空闲则执行 `Instantiate` 实例化新对象。
* **`CollectObject` 流程**：开启协程 $\rightarrow$ `yield return new WaitForSeconds(delay)` $\rightarrow$ 执行 `obj.SetActive(false)` 归池。
* **数据重置机制**：物体上的组件实现 `IResetable`，在对象被池激活的瞬间，池自动调用该组件的 `OnReset()` 重置血量、速度或粒子状态。



## 4. 单例

### 作用

* **全局唯一静态访问**：保证继承自它的类（如 UI/对象池管理器）在场景中只有一个实例，提供全局共享的 `Instance` 属性。
* **延迟自动创建（懒加载）**：外部第一次调用单例时若场景中不存在，它会在后台自动生成游戏物体并挂载该单例脚本。
* **安全的初始化入口**：提供 `init()` 虚方法，供派生类进行数据初始化，确保生命周期安全。

### 技术栈

* **C# 泛型约束**：采用 `where T : MonoSingleton<T>` 泛型约束，确保了单例的强类型安全且易于继承。
* **C# 属性访问器**：通过只读的 `Instance` 属性，封装复杂的“获取与创建”逻辑。
* **Unity 场景检索**：使用 `FindObjectOfType<T>()` 在场景中检索已有组件。
* **动态组件挂载**：利用 `new GameObject().AddComponent<T>()` 实现后台动态实例化。

### 技术栈说明

* **`Instance` 获取流程**：外部访问 `Instance` $\rightarrow$ 若 `instance != null` 直接返回 $\rightarrow$ 若为 `null`，先用 `FindObjectOfType` 搜索 $\rightarrow$ 若完全不存在，在后台创建带有组件的 GameObject（此时触发 `Awake` 完成初始化）$\rightarrow$ 执行 `init()`。
* **时序与绑定**：在 `Awake` 阶段，通过 `instance = this as T` 完成自我绑定。
* **虚方法初始化**：使用子类重写的 `init()` 方法替代 `Awake()`。因为如果直接覆写 `Awake()` 容易漏调 `base.Awake()` 导致单例失效，而虚函数 `init()` 则可以完全规避这一风险。

### 解决问题

* **避免代码重复**：消除每个 Manager 里都要重复编写单例声明、`Awake` 自我判定等冗余的模板代码。
* **防范场景配置漏挂 Bug**：即便策划人员在编辑关卡场景时漏挂了管理器预制体，代码运行时也能自动创建并托管，保证了系统的健壮性。
* **解决初始化时序问题**：避免了多个管理器在各自的 `Awake` 里互相引用时，由于 Unity 加载顺序不确定而引发的空指针异常 (NullReferenceException)。
