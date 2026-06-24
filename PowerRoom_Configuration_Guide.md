# 电力区交互配置指南

## 🎯 目标

在电力区添加3个可交互的开关，玩家需要按照 A→C→B 的顺序打开开关才能完成谜题。

---

## 📋 配置清单

| 物体 | 配置项 | 值 |
|------|--------|-----|
| PowerSequencePuzzle | puzzleId | "PowerPuzzle" |
| PowerSequencePuzzle | correctSequence | ["A", "C", "B"] |
| Switch_A | switchId | "A" |
| Switch_A | powerPuzzle | 引用 PowerSequencePuzzle |
| Switch_B | switchId | "B" |
| Switch_B | powerPuzzle | 引用 PowerSequencePuzzle |
| Switch_C | switchId | "C" |
| Switch_C | powerPuzzle | 引用 PowerSequencePuzzle |

---

## 🔧 步骤1：创建 PowerSequencePuzzle 管理器

### 操作步骤

1. **在 Hierarchy 中创建空物体**
   ```
   右键 → Create Empty
   命名为: PowerPuzzleManager
   ```

2. **添加脚本**
   ```
   选中 PowerPuzzleManager
   Inspector → Add Component
   搜索: PowerSequencePuzzle
   点击添加
   ```

3. **配置脚本参数**
   ```
   Puzzle Id: PowerPuzzle
   Correct Sequence Size: 3
   Element 0: A
   Element 1: C
   Element 2: B
   ```

---

## 🔧 步骤2：创建开关 A

### 操作步骤

1. **复制 Switch Prefab**
   ```
   Project 窗口: Assets/_Project/Prefabs/Interactables/Switch.prefab
   拖拽到 Hierarchy 窗口
   ```

2. **重命名**
   ```
   在 Hierarchy 中选择 Switch
   按 F2 重命名
   输入: Switch_A
   ```

3. **移动位置**
   ```
   在 Scene 视图中选择 Switch_A
   使用 Move 工具 (W)
   移动到电力区左侧位置
   ```

4. **配置 SwitchController 脚本**
   ```
   选中 Switch_A
   Inspector → Switch Controller (Script)
   
   Switch Id: A
   Power Puzzle: 拖拽 PowerPuzzleManager 物体到这里
   ```

---

## 🔧 步骤3：创建开关 B

### 操作步骤

1. **复制 Switch Prefab**
   ```
   Project 窗口: Switch.prefab
   拖拽到 Hierarchy 窗口
   ```

2. **重命名**
   ```
   命名为: Switch_B
   ```

3. **移动位置**
   ```
   移动到电力区中间位置
   ```

4. **配置 SwitchController 脚本**
   ```
   Switch Id: B
   Power Puzzle: 拖拽 PowerPuzzleManager 物体到这里
   ```

---

## 🔧 步骤4：创建开关 C

### 操作步骤

1. **复制 Switch Prefab**
   ```
   Project 窗口: Switch.prefab
   拖拽到 Hierarchy 窗口
   ```

2. **重命名**
   ```
   命名为: Switch_C
   ```

3. **移动位置**
   ```
   移动到电力区右侧位置
   ```

4. **配置 SwitchController 脚本**
   ```
   Switch Id: C
   Power Puzzle: 拖拽 PowerPuzzleManager 物体到这里
   ```

---

## 📍 推荐位置

```
电力区布局示意图：

      ┌─────────────────────────────────────┐
      │           Power Room                │
      │                                     │
      │   ┌─────┐   ┌─────┐   ┌─────┐     │
      │   │  A  │   │  B  │   │  C  │     │
      │   └─────┘   └─────┘   └─────┘     │
      │    -3,1,60   0,1,60   3,1,60       │
      │                                     │
      │         ┌───────────┐               │
      │         │ PowerCore │               │
      │         └───────────┘               │
      └─────────────────────────────────────┘
```

### 建议坐标
- Switch_A: (-3, 1, 60)
- Switch_B: (0, 1, 60)
- Switch_C: (3, 1, 60)
- PowerPuzzleManager: (0, 2, 60) - 随意放置即可

---

## ✅ 配置检查清单

### PowerPuzzleManager
- [ ] 物体已创建
- [ ] PowerSequencePuzzle 脚本已添加
- [ ] puzzleId = "PowerPuzzle"
- [ ] correctSequence = ["A", "C", "B"]

### Switch_A
- [ ] Switch Prefab 已复制
- [ ] 已重命名为 Switch_A
- [ ] 位置已调整
- [ ] switchId = "A"
- [ ] powerPuzzle 已引用 PowerPuzzleManager

### Switch_B
- [ ] Switch Prefab 已复制
- [ ] 已重命名为 Switch_B
- [ ] 位置已调整
- [ ] switchId = "B"
- [ ] powerPuzzle 已引用 PowerPuzzleManager

### Switch_C
- [ ] Switch Prefab 已复制
- [ ] 已重命名为 Switch_C
- [ ] 位置已调整
- [ ] switchId = "C"
- [ ] powerPuzzle 已引用 PowerPuzzleManager

---

## 🧪 测试方法

### 测试步骤

1. **点击 Play 按钮**
   ```
   运行游戏
   ```

2. **移动到电力区**
   ```
   使用 WASD 移动到开关位置
   ```

3. **测试错误顺序**
   ```
   先按 E 交互 Switch_A ✓
   再按 E 交互 Switch_B ✗ (应该重置)
   ```

4. **测试正确顺序**
   ```
   按 E 交互 Switch_A ✓
   按 E 交互 Switch_C ✓
   按 E 交互 Switch_B ✓
   谜题完成！
   ```

### 预期结果

| 操作 | 结果 |
|------|------|
| A → B → C | ❌ 失败（B时重置） |
| A → C → B | ✅ 成功 |
| B → A → C | ❌ 失败（B时重置） |
| C → A → B | ❌ 失败（C时重置） |

---

## 🐛 常见问题

### Q1: 按 E 没有反应
**检查：**
- Switch 是否有 BoxCollider 组件？
- PlayerInteractor 脚本是否正常工作？
- 开关位置是否在可交互范围内？

### Q2: 开关没有旋转效果
**检查：**
- Switch Transform 是否正确引用？
- onEulerAngles 和 offEulerAngles 是否配置？

### Q3: 谜题完成后没有反应
**检查：**
- GameManager 是否存在？
- puzzleId 是否正确？
- GameManager 是否接受谜题完成？

### Q4: 开关顺序不工作
**检查：**
- switchId 是否正确（大小写敏感）？
- PowerSequencePuzzle 的 correctSequence 是否配置正确？

---

## 📝 配置示例截图

### Inspector 配置示例

```
┌─────────────────────────────────────────┐
│ Switch_A                                │
├─────────────────────────────────────────┤
│ Transform                               │
│   Position: (-3, 1, 60)                │
│   Rotation: (0, 0, 0)                  │
│   Scale: (1, 1, 1)                     │
├─────────────────────────────────────────┤
│ Switch Controller (Script)              │
│   Switch Id: A                         │
│   Power Puzzle: PowerPuzzleManager     │
│   Switch Transform: Switch_A (Transform)│
│   On Euler Angles: (-35, 0, 0)         │
│   Off Euler Angles: (35, 0, 0)         │
├─────────────────────────────────────────┤
│ Box Collider                            │
│   Size: (1, 1, 1)                      │
│   Center: (0, 0, 0)                    │
└─────────────────────────────────────────┘
```

---

## 🎯 完成后的效果

配置完成后，玩家可以：

1. **看到3个开关** - 分别标记为 A、B、C
2. **与开关交互** - 靠近后按 E 键
3. **开关会旋转** - 表示开关状态
4. **正确顺序** - 按 A→C→B 顺序完成谜题
5. **错误重置** - 按错顺序会重置进度

---

**现在请按照以上步骤在 Unity 编辑器中配置！有问题随时告诉我。**
