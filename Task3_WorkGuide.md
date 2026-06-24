# 任务三：场景布置与美化 - 工作指南

## 📁 场景文件位置
- **主场景副本**: `Assets/Scenes/CampaignA_Task3.unity`
- **已创建并可直接在Unity编辑器中打开**

---

## 🎯 任务三目标
在主场景副本中布置完整的玩家游玩路线，安装任务二的交互物体，添加环境线索，优化太空站氛围。

---

## 📍 主路线规划

### 路线顺序
```
出生舱 → 主走廊 → 电力区 → 控制区 → 线索区 → 逃生舱区
```

### 各区域布置清单

#### 1️⃣ 出生舱 (PlayerSpawnPoint)
**位置**: 场景起始区域

**需要布置**:
- ✅ `PlayerSpawnPoint` - 玩家出生点
- ✅ `OperationHintBoard` - 操作提示板 (WASD移动, E交互)
- ✅ 任务目标说明 - "太空站电力故障，需要恢复电力并逃离"

**Prefab使用**:
- 可创建空物体作为出生点标记

---

#### 2️⃣ 主走廊 (DirectionSigns, WarningLights)
**位置**: 连接出生舱和电力区的通道

**需要布置**:
- ✅ `DirectionSigns` - 方向指示牌 (指向电力区)
- ✅ `WarningLights` - 警报灯
- ✅ 装饰性管道、箱子、电缆

**Prefab使用**:
- `Assets/_Project/Prefabs/Environment/WarningLight.prefab`

---

#### 3️⃣ 电力区 (PowerPuzzlePoint)
**位置**: 主走廊后第一个功能区

**需要布置**:
- ✅ `PowerPuzzlePoint` - 电力谜题位置
- ✅ `PowerCore` - 电源核心
- ✅ 3个 `Switch` - 电力开关 (用于 A → C → B 谜题)
- ✅ ACB 线索牌 - 提示正确的开关顺序
- ✅ `PowerRoomObjects.prefab` - 电力室装饰

**Prefab使用**:
- `Assets/_Project/Prefabs/Interactables/Switch.prefab` x 3
- `Assets/_Project/Prefabs/Environment/PowerRoomObjects.prefab`

**谜题逻辑**:
- 玩家需要按照 A → C → B 的顺序打开3个开关
- 参考脚本: `PowerSequencePuzzle.cs`

---

#### 4️⃣ 控制区 (AlarmConsolePoint)
**位置**: 电力区之后

**需要布置**:
- ✅ `AlarmConsolePoint` - 警报控制台位置
- ✅ `AlarmScreen` - 警报屏幕
- ✅ 4个 `Button` - 四色按钮 (Red, Blue, Yellow, Green)
- ✅ 颜色线索 - 提示正确的按钮顺序
- ✅ `ControlConsole.prefab` - 控制台

**Prefab使用**:
- `Assets/_Project/Prefabs/Interactables/Button.prefab` x 4
- `Assets/_Project/Prefabs/Environment/ControlConsole.prefab`

**谜题逻辑**:
- 玩家需要按照 Red → Blue → Yellow → Green 的顺序按下按钮
- 参考脚本: `AlarmSequencePuzzle.cs`

---

#### 5️⃣ 线索区 (PasswordCluePoint)
**位置**: 控制区之后

**需要布置**:
- ✅ `PasswordCluePoint` - 密码线索位置
- ✅ `CrewTerminal` - 船员终端
- ✅ 储物柜编号 - 显示密码 "7426"
- ✅ 船员日志 - 提示密码相关信息

**线索内容**:
- 船员日志: "紧急逃生密码储存在7号储物柜"
- 储物柜编号: 7426
- 终端提示: "密码是四位数字"

---

#### 6️⃣ 逃生舱区 (EscapeDoorPoint, EscapeZonePoint)
**位置**: 场景最后区域

**需要布置**:
- ✅ `PasswordKeypadPoint` - 密码盘位置
- ✅ `EscapeDoorPoint` - 逃生门位置
- ✅ `EscapeZonePoint` - 逃脱区域位置
- ✅ `EscapePod.prefab` - 逃生舱模型
- ✅ 终点灯光效果

**Prefab使用**:
- `Assets/_Project/Prefabs/Interactables/Keypad.prefab`
- `Assets/_Project/Prefabs/Interactables/Door.prefab`
- `Assets/_Project/Prefabs/Interactables/EscapeZone.prefab`
- `Assets/_Project/Prefabs/Environment/EscapePod.prefab`

**谜题逻辑**:
- 玩家在密码盘输入 "7426" 并按下 Submit
- 逃生门打开
- 玩家进入 EscapeZone 触发成功结算
- 参考脚本: `KeypadController.cs`, `DoorController.cs`, `EscapeZoneTrigger.cs`

---

## 🔧 Unity编辑器操作步骤

### 步骤1: 打开场景副本
```
1. 打开Unity编辑器
2. File → Open Scene
3. 选择 Assets/Scenes/CampaignA_Task3.unity
```

### 步骤2: 创建区域管理空物体
```
1. 在Hierarchy右键 → Create Empty
2. 命名为 "Task3_RouteManager"
3. 创建子空物体:
   - SpawnPoint
   - Corridor
   - PowerRoom
   - ControlRoom
   - ClueArea
   - EscapePodArea
```

### 步骤3: 放置交互物体
```
1. 从 Project 窗口拖拽 Prefab 到场景
2. 放置到对应区域
3. 在 Inspector 中配置脚本参数
```

### 步骤4: 添加环境装饰
```
1. 使用 SciFi 工业资产包
2. 添加管道、电缆、箱子等装饰
3. 调整灯光效果
```

### 步骤5: 添加线索物体
```
1. 创建 3D Text 或 UI Text
2. 输入线索内容
3. 放置到对应位置
```

### 步骤6: 保存场景
```
File → Save Scene (Ctrl+S)
```

---

## 📝 Prefab配置要点

### Switch (电力开关)
- 挂载 `SwitchController.cs`
- 配置正确的开关顺序 (A=0, B=1, C=2)
- 连接到 PowerSequencePuzzle

### Button (四色按钮)
- 挂载 `ButtonController.cs`
- 设置按钮颜色标识 (Red/Blue/Yellow/Green)
- 连接到 AlarmSequencePuzzle

### Keypad (密码盘)
- 挂载 `KeypadController.cs`
- 设置正确密码: "7426"
- 连接到 DoorController

### Door (逃生门)
- 挂载 `DoorController.cs`
- 配置开门动画
- 连接到 EscapeZone

### EscapeZone (逃脱区域)
- 挂载 `EscapeZoneTrigger.cs`
- 连接到 GameManager 触发成功结算

---

## ✅ 任务三验收检查清单

- [ ] 玩家能从出生点开始
- [ ] 玩家能按路线走到电力区
- [ ] 电力谜题3个开关可交互，按 A→C→B 顺序完成
- [ ] 玩家能走到控制区
- [ ] 控制区4个按钮可交互，按 Red→Blue→Yellow→Green 顺序完成
- [ ] 线索区有密码提示 (7426)
- [ ] 逃生舱密码盘可输入密码
- [ ] 逃生门可打开
- [ ] 进入 EscapeZone 触发成功结算
- [ ] 场景灯光氛围符合太空站风格
- [ ] 有清晰的方向指示

---

## 📂 可用资源位置

### Prefabs
```
Assets/_Project/Prefabs/Interactables/
├── Button.prefab
├── Door.prefab
├── EscapeZone.prefab
├── Keypad.prefab
└── Switch.prefab

Assets/_Project/Prefabs/Environment/
├── ControlConsole.prefab
├── EscapePod.prefab
├── PowerRoomObjects.prefab
└── WarningLight.prefab
```

### 脚本
```
Assets/_Project/Scripts/Interaction/
├── PowerSequencePuzzle.cs (电力谜题)
├── AlarmSequencePuzzle.cs (警报谜题)
├── KeypadController.cs (密码盘)
├── DoorController.cs (门)
├── EscapeZoneTrigger.cs (逃脱区域)
├── ButtonController.cs (按钮)
└── SwitchController.cs (开关)
```

---

## 💡 优化建议

1. **灯光效果**: 使用 Area Light 和 Point Light 营造太空站氛围
2. **指示牌**: 创建 3D Text 指示方向和区域名称
3. **音效**: 在关键位置添加 AudioSource
4. **视觉效果**: 添加粒子效果（烟雾、火花）
5. **氛围**: 调整环境光和雾效

---

**任务三完成后，请通知组长进行整合验收。**
