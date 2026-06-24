# 任务三脚本使用说明

## 📁 脚本文件位置
```
Assets/_Project/Scripts/Task3/
├── Task3_SceneSetup.cs          # 场景布置脚本
├── Task3_PuzzleConfigurator.cs  # 谜题配置脚本
├── Task3_SceneValidator.cs      # 场景验证脚本
└── Task3_MenuItems.cs           # 菜单快捷操作
```

---

## 🚀 快速开始

### 步骤1: 打开场景
```
1. 打开Unity编辑器
2. File → Open Scene
3. 选择 Assets/Scenes/CampaignA_Task3.unity
```

### 步骤2: 自动布置场景
```
1. 菜单栏 → Tools → Task3 → 01. Setup Complete Scene
2. 在弹出的确认对话框中点击 "是"
3. 等待脚本自动布置所有区域
```

### 步骤3: 配置谜题参数
```
1. 菜单栏 → Tools → Task3 → 10. Configure Puzzles
2. 脚本会自动配置:
   - 电力谜题: A→C→B
   - 警报谜题: Red→Blue→Yellow→Green
   - 密码盘: 7426
```

### 步骤4: 验证场景
```
1. 菜单栏 → Tools → Task3 → 20. Validate Scene
2. 查看Console窗口的验证结果
3. 修复所有错误项
```

---

## 📋 菜单项说明

### 场景布置
| 菜单项 | 说明 |
|--------|------|
| 01. Setup Complete Scene | 一键布置整个场景（推荐） |
| 02. Setup Power Room | 只布置电力区 |
| 03. Setup Control Room | 只布置控制区 |
| 04. Setup Clue Area | 只布置线索区 |
| 05. Setup Escape Pod | 只布置逃生舱区 |

### 谜题配置
| 菜单项 | 说明 |
|--------|------|
| 10. Configure Puzzles | 配置所有谜题参数 |
| 11. Validate Puzzles | 验证谜题配置 |

### 验证与报告
| 菜单项 | 说明 |
|--------|------|
| 20. Validate Scene | 验证场景完整性 |
| 21. Generate Validation Report | 生成验证报告文件 |

### 清理与帮助
| 菜单项 | 说明 |
|--------|------|
| 30. Clean All Task3 Objects | 清理所有任务三物体 |
| 99. Open Work Guide | 打开工作指南 |

---

## 🔧 各区域布置详情

### 出生舱 (SpawnPoint)
- ✅ 玩家出生点标记
- ✅ 操作提示板
- 📍 位置: (0, 0, 0)

### 主走廊 (Corridor)
- ✅ 方向指示牌
- ✅ 警报灯
- 📍 位置: (0, 0, 10) → (0, 0, 50)

### 电力区 (PowerRoom)
- ✅ 电力开关 A, B, C (3个)
- ✅ 电源核心
- ✅ ACB 线索牌
- ✅ 电力室装饰
- 📍 位置: (0, 0, 60)

### 控制区 (ControlRoom)
- ✅ 警报控制台
- ✅ 四色按钮 (Red, Blue, Yellow, Green)
- ✅ 颜色线索牌
- 📍 位置: (0, 0, 90)

### 线索区 (ClueArea)
- ✅ 船员终端
- ✅ 储物柜编号 (7426)
- ✅ 船员日志提示
- 📍 位置: (0, 0, 120)

### 逃生舱区 (EscapePodArea)
- ✅ 密码盘
- ✅ 逃生门
- ✅ 逃脱区域
- ✅ 逃生舱模型
- ✅ 终点灯光
- 📍 位置: (0, 0, 150)

---

## 🎮 谜题逻辑

### 电力谜题
- **目标**: 恢复太空站电力
- **谜题**: 按照 A→C→B 的顺序打开3个开关
- **脚本**: `PowerSequencePuzzle.cs`
- **配置**: `correctSequence = {0, 2, 1}`

### 警报谜题
- **目标**: 解除警报系统
- **谜题**: 按照 Red→Blue→Yellow→Green 的顺序按下按钮
- **脚本**: `AlarmSequencePuzzle.cs`
- **配置**: `correctSequence = {"Red", "Blue", "Yellow", "Green"}`

### 密码盘谜题
- **目标**: 打开逃生门
- **谜题**: 输入正确的四位密码
- **脚本**: `KeypadController.cs`
- **配置**: `correctCode = "7426"`

---

## ✅ 验证清单

运行验证脚本后，检查以下项目：

### 必要项目（必须通过）
- [ ] 路由管理器 Task3_RouteManager 已创建
- [ ] 玩家出生点已创建
- [ ] 电力开关数量 >= 3
- [ ] 电力谜题 PowerSequencePuzzle 已挂载
- [ ] 电力谜题正确序列已配置
- [ ] 警报按钮数量 >= 4
- [ ] 警报谜题 AlarmSequencePuzzle 已挂载
- [ ] 警报谜题正确序列已配置
- [ ] 密码盘已创建
- [ ] 密码盘密码已配置
- [ ] 逃生门已创建
- [ ] 逃脱区域已创建
- [ ] GameManager已找到

### 可选项目（建议通过）
- [ ] 操作提示板已创建
- [ ] 方向指示牌已创建
- [ ] 警报灯已创建
- [ ] 电源核心已创建
- [ ] 警报控制台已创建
- [ ] 船员终端已创建
- [ ] 线索牌已创建
- [ ] 逃生舱模型已创建
- [ ] TimerManager已找到
- [ ] ObjectiveManager已找到

---

## 🐛 常见问题

### Q1: 菜单项没有出现？
**A:** 可能脚本正在编译，请等待编译完成。如果仍然没有出现，请检查脚本是否有编译错误。

### Q2: 运行Setup后物体位置不对？
**A:** 可以手动调整物体位置。脚本会创建默认位置，您可以根据场景需求调整。

### Q3: 验证提示"未找到 PowerSequencePuzzle"？
**A:** 请确保:
1. 场景中有挂载 PowerSequencePuzzle 脚本的物体
2. 或者在Configure Puzzles之前先运行Setup Scene

### Q4: 密码盘输入密码后没有反应？
**A:** 检查:
1. KeypadController 的 correctCode 是否配置为 "7426"
2. DoorController 是否正确引用
3. EscapeZoneTrigger 是否正确挂载

### Q5: 如何只布置某个区域？
**A:** 使用对应的菜单项:
- Tools → Task3 → 02. Setup Power Room
- Tools → Task3 → 03. Setup Control Room
- Tools → Task3 → 04. Setup Clue Area
- Tools → Task3 → 05. Setup Escape Pod

---

## 📝 手动调整指南

脚本会创建默认的物体和位置，您可能需要手动调整：

### 1. 调整物体位置
- 在Scene视图中选择物体
- 使用Move工具 (W) 调整位置

### 2. 添加3D文本
- 创建 → 3D Object → 3D Text
- 输入线索文本
- 放置到对应位置

### 3. 调整灯光
- 选择灯光物体
- 在Inspector中调整颜色、强度、范围

### 4. 添加音效
- 创建空物体
- 添加AudioSource组件
- 拖拽音效文件到AudioClip

---

## 📊 验证报告

运行 `Tools → Task3 → 21. Generate Validation Report` 会生成报告文件：
- 位置: `Assets/Task3_ValidationReport.txt`
- 内容: 完整的验证结果汇总
- 用途: 提交给组长进行整合验收

---

## 🎯 完成标准

当验证报告显示以下内容时，任务三完成：

```
========================================
✓ 场景验证通过！所有必要元素已就位。
========================================
```

**完成后请通知组长进行整合验收！**

---

## 📞 技术支持

如有问题，请查看：
1. 本README文件
2. `Task3_WorkGuide.md` 详细工作指南
3. 验证报告 `Task3_ValidationReport.txt`
4. 联系组长获取帮助
