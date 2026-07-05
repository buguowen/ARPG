# ARPG

## 主界面/加载界面

### 功能

- 主界面: 实现点击按钮进入加载界面
- 加载界面: 游戏tips, 轮播图, 加载结束, 进入游戏

### 实现

- UI框架
    - UIBasePanel: UI面板基类, 提供Open, Close等管理面板的生命周期
    - UIManager: 单例类, 缓存UI面板, 提供打开面板, 关闭面板方法
- MVC
    - Modle负责读取配置/数据, 存储运行时数据, 提供数据改变的OnChanged事件
    - View负责引用UI组件, 提供更新UI的方法
    - Controller负责存储Model和View引用, 进行事件的订阅, 逻辑的处理
- 协程异步加载
    - 开启一个协程, 在协程中开启子线程进行场景资源加载
    - 在协程的 `while` 循环中, 通过 `yield return null` 每帧监听异步加载进度, 使用 `Mathf.MoveTowards` 对进度条的 `fillAmount` 进行平滑的数值插值

![mainScreen](https://github.com/user-attachments/assets/d59b1a0c-0679-4a57-804c-2e83e3139e5c)

## HUD: 血条, 技能CD遮罩

### 功能

- 血条跟随玩家血量变换
- 释放技能后, 存在CD冷却遮罩

### 实现

- `HUDController`：在场景启动时订阅 `Health` 和 `CharacterSkillSystem` 的事件，并将状态实时推送给 `HUDView`
- 角色受到伤害/治疗, `Health` 组件触发 `OnHPChanged(current, max)` 事件, `HUDController` 的`OnHPChanged` 调用，方法内调用 `HUDView.UpdateHP()` 更新 UI 中的血条
- 技能冷却遮罩
    - 当技能成功释放时, `CharacterSkillSystem` 触发 `OnSkillCooldownStarted(id, startTime, coolTime)` 事件
    - `HUDController` 的`OnSkillCooldownStarted` 调用，方法内 `HUDView.StartSkillCooldown` 开始冷却遮罩

![HUD](https://github.com/user-attachments/assets/ecb55916-489f-4158-ad2c-1cbb93d5cdd5)

## 技能系统

### 功能

- 提供角色释放技能的方法

### 实现

- **SkillConfig:** ScriptableObject, 配置技能的属性 (id, 技能预制体, 伤害, 范围, 冷却时间, 持续时间, 选择器等)
- **CharacterSkillSystem:** 
    - 挂载在角色身上, 存储角色拥有的技能
    - 对外提供UseSkill()方法, 检查技能释放条件.
    - 为动画事件提供生成预制体 `GenerateSkill()` 方法.
- **SkillDeployer** 
    - 挂载在技能预制体上, 存储技能的选择器, 技能的影响效果. 
    - 初始化, 根据 `CharacterSkillSystem` 传进来的 `skillData` 生成选择器 `selector` 和 影响效果 `selfImpact` `targetImpact`
    - 对外提供Deployer方法, 调用选择器和影响效果方法. 在预制体生成时调用
- **ISkillSelector:** 选择器接口, 提供技能选择器的算法, 比如扇形选择范围, 矩形选择范围
- **ISkillSelfImpact | ISkillTargetImpact:** 影响效果接口, 提供技能影响的算法, 比如扣除sp, 扣除hp
- **DeployerConfigFactory:**
    - 在 `SkillDeployer ` 初始化时使用, 用来生成选择器和影响效果实例.
    - 根据传入的 `skillData` , 不同的枚举生成不同的算法
