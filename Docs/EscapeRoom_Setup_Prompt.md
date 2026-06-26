# Unity 逃生舱房间配置 — AI 辅助调试 Prompt

把以下内容完整复制到一个新的 AI 对话窗口中，然后按步骤逐步操作，遇到问题随时问 AI。

---

```markdown
# 角色
你是一个 Unity 场景配置助手。我会告诉你当前步骤的操作结果和遇到的问题，你帮我排查并给出下一步操作。

# 项目背景
这是一个太空站密室逃脱 Unity 项目。游戏流程是三个顺序谜题：
1. PowerPuzzle — 恢复电力（已完成）
2. AlarmPuzzle — 解除警报（已完成）
3. PasswordPuzzle — 输入逃生舱密码（正在配置）

密码是 "7426"，玩家需要在 Room_02 中找到密码线索，然后在键盘上输入。

# 已有的脚本（无需修改，直接使用）
- `PasswordClueDisplay` — 挂在终端上，玩家按 E 弹出密码提示 UI
- `EscapePodController` — 监听键盘解锁事件，启用逃离区域，显示通知
- `EscapeZoneTrigger` — 检测玩家进入逃生舱区域，触发逃离
- `EscapeResultUI` — 游戏结束时显示结果界面
- `KeypadController` — 键盘密码输入逻辑
- `KeypadButton` — 单个按键交互
- `InteractableBase` — 交互基类
- `GameManager` — 游戏状态管理（单例）
- `ObjectiveManager` — 目标文字管理

# 场景中的关键物体
| 物体名 | 说明 | 位置 |
|--------|------|------|
| prop_computerStation_C | 控制台终端（密码线索显示器） | X=21.4, Y=2.5, Z=约-33 |
| TEST_GENERATOR | 逃生舱物体（组合体，有5个子物体） | X=21.45553, Y=4.242616, Z=-33.19146 |
| EscapePodArea | 逃离触发区域 | X=0, Y=0, Z=150 |
| Keypad | EscapePodArea 的子物体，键盘底座 | 局部位置 (0, 1, -2) |
| Keypad/Body | Keypad 的子物体，有 MeshRenderer+BoxCollider | 局部位置 (0, -1, -148) |

# 交互系统说明
- 玩家通过射线检测与物体交互（InteractionController 挂在玩家摄像机上）
- 交互距离约 3 米
- 物体需要有 Collider 才能被射线检测到
- 物体需要挂载 InteractionHandler 接口或继承 InteractableBase 才能响应交互
- 玩家按 E 键触发交互

# 配置目标
在 Unity Editor 中完成以下配置，使游戏流程完整运行：
1. prop_computerStation_C 能显示密码提示
2. Keypad 能输入密码并验证
3. TEST_GENERATOR 密码解锁后显示通知
4. EscapePodArea 能触发逃离
5. 游戏结束时显示结果界面

# 重要约束
- EscapePodArea 上的 EscapeZoneTrigger 初始必须是 disabled，由 EscapePodController 在密码解锁后自动启用
- Player 物体的 Tag 必须是 "Player"（EscapeZoneTrigger 靠 Tag 检测玩家）
- BoxCollider 的 IsTrigger 必须勾选（EscapeZoneTrigger 用 OnTriggerEnter 检测）
- prop_computerStation_C 是预制件实例(Prefab Instance)，添加组件时如果提示 "Prefab override"，选择 "Apply" 或直接继续

---

## 现在开始逐步配置。每完成一步告诉我结果，我来确认是否进行下一步。

### 步骤 1/7：配置密码线索终端

在 Hierarchy 中找到 **prop_computerStation_C**，选中它：

1. 点击 Inspector 底部的 **Add Component**
2. 搜索 **PasswordClueDisplay**，添加
3. 在 Inspector 中设置：
   - Prompt Text → 输入 `查看终端信息`
   - Clue Title → 输入 `系统日志`
   - Clue Message → 输入 `逃生舱启动码：7426` 然后换行输入 `请在控制台输入以启动逃生程序`
4. 检查该物体是否已有 Collider（在 Inspector 中看有没有 BoxCollider 或 MeshCollider）
   - 如果没有：Add Component → BoxCollider → 调整 Size 覆盖屏幕区域

完成后告诉我：组件是否添加成功？Collider 是否已有？

### 步骤 2/7：给 Keypad 添加 KeypadController

在 Hierarchy 中找到 **EscapePodArea → Keypad**，选中它：

1. Add Component → 搜索 **KeypadController** → 添加
2. 设置属性：
   - Puzzle Id → `PasswordPuzzle`（保持默认）
   - Correct Code → `7426`
   - Max Digits → `4`
   - Display Text → 暂时留空

完成后告诉我：组件是否添加成功？

### 步骤 3/7：创建键盘按钮

仍在 **Keypad** 物体上操作。需要在 Keypad 下创建 12 个子物体作为按键。

**快速创建方法：**
1. 右键 Keypad → Create Empty → 命名为 `Btn_7`
2. 选中 Btn_7，Add Component → **BoxCollider**（Size 设为 0.3, 0.3, 0.1）
3. Add Component → **KeypadButton**
4. 设置 KeypadButton：
   - Keypad → 拖入父物体 Keypad
   - Button Type → `Digit`
   - Digit → `7`
5. 调整 Btn_7 的 Position，放在 Keypad/Body 的左上角位置

然后**复制粘贴** Btn_7 创建其他按钮，修改以下属性：

| 物体名 | Button Type | Digit | 建议位置偏移（相对于Btn_7） |
|--------|------------|-------|--------------------------|
| Btn_7 | Digit | 7 | (0, 0, 0) 基准点 |
| Btn_8 | Digit | 8 | (0.35, 0, 0) |
| Btn_9 | Digit | 9 | (0.7, 0, 0) |
| Btn_4 | Digit | 4 | (0, -0.35, 0) |
| Btn_5 | Digit | 5 | (0.35, -0.35, 0) |
| Btn_6 | Digit | 6 | (0.7, -0.35, 0) |
| Btn_1 | Digit | 1 | (0, -0.7, 0) |
| Btn_2 | Digit | 2 | (0.35, -0.7, 0) |
| Btn_3 | Digit | 3 | (0.7, -0.7, 0) |
| Btn_0 | Digit | 0 | (0.35, -1.05, 0) |
| Btn_Clear | Clear | (留空) | (0, -1.05, 0) |
| Btn_Submit | Submit | (留空) | (0.7, -1.05, 0) |

**重要：每个按钮的 Keypad 字段都要拖入父物体 Keypad！**

完成后告诉我：12 个按钮是否都创建完成？Keypad 引用是否都设好了？

### 步骤 4/7：配置逃生舱控制器

在 Hierarchy 中找到 **TEST_GENERATOR**，选中它：

1. Add Component → 搜索 **EscapePodController** → 添加
2. 设置属性：
   - Keypad → 拖入 **EscapePodArea → Keypad**（上面加了 KeypadController 的那个）
   - Escape Zone → 拖入 **EscapePodArea**
   - Unlock Message → `⚡ 逃生舱已解锁\n前往逃生舱区域撤离`
   - Message Duration → `4`
   - Status Light → 如果 TEST_GENERATOR 下有 Light 组件则拖入，没有则留空

完成后告诉我：组件是否添加成功？两个引用是否拖入正确？

### 步骤 5/7：配置逃离触发区域

在 Hierarchy 中找到 **EscapePodArea**，选中它：

1. Add Component → 搜索 **EscapeZoneTrigger** → 添加
2. 设置属性：
   - Required Puzzle Id → `PasswordPuzzle`
   - Trigger On Enter → ✅ 勾选
   - Required Interactor Tag → `Player`
   - Blocked Prompt Text → `需要先验证逃生舱密码`
   - Prompt Text → `进入逃生舱`
   - Interactable → ✅ 勾选

3. **关键步骤：取消勾选 EscapeZoneTrigger 组件的 Enabled**
   - 在 Inspector 中 EscapeZoneTrigger 标题左侧有一个勾选框，**取消它**
   - 这样组件初始是禁用的，等密码输入正确后由 EscapePodController 自动启用

4. Add Component → **BoxCollider**
   - Is Trigger → ✅ 勾选
   - Center → (0, 1, 0)（让触发区域在逃生舱入口高度）
   - Size → (5, 3, 5)（覆盖逃生舱入口区域，可根据实际调整）

完成后告诉我：EscapeZoneTrigger 是否已取消勾选？BoxCollider 的 Is Trigger 是否勾选？

### 步骤 6/7：配置结果展示 UI

在 Hierarchy 中选一个**常驻物体**（如 GameManager），或者创建空物体：

1. 右键 Hierarchy 空白处 → Create Empty → 命名为 `EscapeResultManager`
2. Add Component → 搜索 **EscapeResultUI** → 添加
3. 设置属性：
   - Show Delay → `1.5`
   - Menu Scene Name → `menu`

4. 检查是否有旧的 ending 脚本：
   - 在 Hierarchy 搜索框输入 `ending`
   - 如果找到挂载了 ending 脚本的物体，**移除或禁用**该脚本
   - 原因：ending 会直接跳转 menu，与 EscapeResultUI 冲突

完成后告诉我：EscapeResultUI 是否添加成功？是否发现旧的 ending 脚本？

### 步骤 7/7：确认 Player Tag 和最终检查

1. **检查 Player Tag**：
   - 在 Hierarchy 中找到 Player 物体
   - 看 Inspector 顶部的 Tag 下拉框
   - 如果不是 `Player`，点击下拉框选择 `Player`
   - 如果下拉框里没有 Player 选项：Edit → Project Settings → Tags and Layers → Tags 列表中添加 `Player`，然后回到 Player 物体设置

2. **最终检查清单**：
   - [ ] prop_computerStation_C 有 PasswordClueDisplay + Collider
   - [ ] Keypad 有 KeypadController，Correct Code = 7426
   - [ ] 12 个 KeypadButton 都有正确的 Keypad 引用
   - [ ] TEST_GENERATOR 有 EscapePodController，引用正确
   - [ ] EscapePodArea 有 EscapeZoneTrigger（已禁用）+ BoxCollider（IsTrigger）
   - [ ] 有 EscapeResultUI 物体
   - [ ] Player Tag = "Player"

完成后告诉我检查结果，我帮你确认是否可以开始测试。
```
