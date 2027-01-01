# UnityBasics · 第三人称近战系统测试场

UnityBasics 是一个用 Unity 和 C# 搭建的第三人称动作游戏原型。**当前版本用于独立测试移动、镜头、近战判定、生命值和受击反馈等系统，并在训练场中验证它们如何协同工作。**

> **角色尚未完成实际构建。** 玩家和五个训练假人均使用基础几何体占位，尚未接入正式角色模型、骨骼和动作动画。普通攻击在出招时立即判定，画面中没有挥击动作。假人通过变色和整体旋转表现受击与倒地，暂不具备追击、反击或战斗胜负逻辑。

## 快速体验

1. 使用 Unity Hub 打开包含 `Assets`、`Packages` 和 `ProjectSettings` 的项目根目录。项目使用 Unity `2022.3.62f3c1`。
2. 打开 [TrainingYard.unity](Assets/Scenes/TrainingYard.unity)，点击 **Play**，在 Game 窗口中单击左键锁定光标。
3. 移动到假人正面附近，让玩家朝向假人。距离在 2 个 Unity 单位以内时，间隔至少 0.6 秒单击左键。普通命中会让假人短暂变红，第 4 次有效命中后假人变灰倒地。
4. 从倒下的假人处走过，检查碰撞是否已关闭。按 **R** 重开，五个假人应全部恢复。再次单击左键锁定光标。

### 训练场操作

| 输入 | 效果 |
| --- | --- |
| W / A / S / D | 相对镜头在水平面上移动，玩家逐渐转向移动方向 |
| 按住左 Shift 并移动 | 冲刺，速度提升至平时的 1.5 倍 |
| 移动鼠标 | 锁定光标后水平环绕、上下调整视角 |
| 鼠标左键 | 光标未锁定时仅锁定，锁定后每次单击尝试发动一次普通攻击 |
| Esc | 释放光标，停止鼠标转镜头，不暂停游戏 |
| R | 重新加载当前场景，恢复初始状态 |

## 训练场中的独立系统

下表中的数值来自当前训练场配置。点击脚本名可查看实现。

| 系统 | 作用 | 已实现的功能 |
| --- | --- | --- |
| [移动与转向](Assets/Scripts/PlayerMovement.cs) | 将键盘输入转换为刚体运动 | 将镜头前方向投影到水平面，限制斜向速度，保留竖直速度。常速 5、冲刺 7.5 单位/秒，停止输入后保留朝向 |
| [第三人称镜头](Assets/Scripts/ThirdPersonCamera.cs) | 跟随玩家并允许独立观察四周 | 水平环绕，俯仰限制在 −5° 至 60°。通过球形扫掠检测障碍，起点与障碍重叠时补充射线检测，按结果缩短镜头距离 |
| [光标控制](Assets/Scripts/CursorController.cs) | 区分进入操作状态和发动攻击 | 启动、按 Esc 或窗口失焦时释放光标。记录刚锁定的那一帧，避免首次点击误触攻击 |
| [攻击输入与冷却](Assets/Scripts/PlayerAttack.cs) | 控制出招时机 | 检查光标状态和 0.6 秒攻击间隔。出招即进入冷却，挥空也计时 |
| [范围与方向判定](Assets/Scripts/PlayerAttack.cs) | 找出玩家面前可命中的目标 | 用 `Physics.OverlapSphere` 获取候选碰撞体，再按水平距离和方向点积筛选。范围为玩家正前方 120°、半径 2 个单位，可同时命中多个目标 |
| [受伤接口](Assets/Scripts/IDamageable.cs)与[伤害去重](Assets/Scripts/PlayerAttack.cs) | 避免同一目标因多个碰撞体重复扣血 | 沿碰撞体父级查找受伤组件，用 `HashSet<IDamageable>` 按组件实例去重。一次攻击对每个有效目标造成 25 点伤害 |
| [假人生命值](Assets/Scripts/EnemyHealth.cs) | 管理每个假人的存活状态 | 复用[生命值逻辑](Assets/Scripts/Player.cs)，每个假人初始 100 点生命、无护盾。生命变化和死亡分别触发事件 |
| [受击反馈](Assets/Scripts/EnemyHitFeedback.cs) | 让玩家辨认哪个目标受到伤害 | 受击后变红 0.15 秒，连续受击会重新计时。死亡时停止闪烁并保持灰色 |
| [死亡与倒地](Assets/Scripts/EnemyDeathFeedback.cs) | 表现击倒并让出通行空间 | 关闭假人自身的碰撞体，绕脚部轴心在约 0.4 秒内旋转 90°。组件重新启用时同步死亡姿态 |
| [场景重开](Assets/Scripts/GameManager.cs) | 快速重复同一组测试 | 按 R 将时间倍率恢复为 1，按构建索引重新加载当前场景 |

### 如何观察攻击判定

在 Unity 的 **Scene** 窗口中打开 **Gizmos**，选中挂有 `PlayerAttack` 的 `Player`。白色线框球表示初筛范围，蓝线表示玩家正前方，黄线和红弧标出攻击扇区。

可以先面向假人攻击，再让玩家背对假人、只转动镜头看向它。第二次攻击应当落空。**判定依据是玩家朝向，镜头朝向只影响观察和移动。** 可在 Console 中查看每次命中的生命值变化。

## 独立实验场景

下列场景保留在工程内，供编辑器单独运行。当前 Windows 构建只包含训练场。

### [MovementLab](Assets/Scenes/MovementLab.unity) · 移动与坐标

- **基础移动**　复用 [PlayerMovement](Assets/Scripts/PlayerMovement.cs)，不绑定相机时按世界坐标移动。可对照训练场检查转向、斜向冲刺和贴墙移动。[NoFriction](Assets/PhysicalMaterials/NoFriction.physicMaterial) 将动摩擦、静摩擦和弹性设为零。
- **坐标转换**　启用默认关闭的 [CoordinateProbe](Assets/Scripts/CoordinateProbe.cs)，在 Console 对照局部方向、向量和位置转换到世界坐标后的结果。

### [LifeCycleLab](Assets/Scenes/LifeCycleLab.unity) · 生命值与组件生命周期

- **生命值与护盾**　[PlayerHealth](Assets/Scripts/PlayerHealth.cs) 连接 [Player](Assets/Scripts/Player.cs) 与测试输入。初始生命 110、护盾 20，护盾上限 100。伤害先扣护盾，治疗和补盾均受上限约束，死亡后无法继续恢复。
- **事件与血条刷新**　[HealthBarUI](Assets/Scripts/HealthBarUI.cs) 订阅初始化和生命值变化事件，重新启用时读取当前生命值。当前通过 Console 日志验证刷新，尚无图形血条。
- **生命周期与帧统计**　按需启用默认关闭的 [LifecycleProbe](Assets/Scripts/LifecycleProbe.cs) 和 [UpdateCounter](Assets/Scripts/UpdateCounter.cs)，观察组件启停顺序，以及约两秒游戏时间内三种更新回调的执行次数。

| 仅在 LifeCycleLab 使用 | J | K | H | L |
| --- | --- | --- | --- | --- |
| 测试操作 | 受到 50 点伤害 | 受到 10 点伤害 | 恢复 20 点生命 | 增加 20 点护盾 |

例如，刚启动场景时按 **K**，护盾吸收全部伤害，生命值保持 110。再按 **J**，剩余的 10 点护盾被消耗，生命值降至 70。此时可在 Console 中看到生命值变化。

## Windows 构建

在 Unity 中打开 **File → Build Settings**，确认 [TrainingYard](Assets/Scenes/TrainingYard.unity) 为已勾选的首场景，选择 Windows x86_64，点击 **Build** 并输出到 `Builds/` 下的独立目录。

分发时请压缩整个输出目录。试玩时先完整解压，再运行其中的 `.exe`，保留同目录的 `UnityPlayer.dll`、`MonoBleedingEdge` 和对应的 `_Data` 文件夹。生成的构建产物由 [.gitignore](.gitignore) 排除。
