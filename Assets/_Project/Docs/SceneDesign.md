# 太空站逃脱 - 场景设计文档

## 项目概述
本文档描述了成员3负责的场景设计与模型美化工作，包括太空站路线规划、各区域布置、灯光氛围和视觉效果优化。

## 场景路线规划
玩家出生点 → 走廊 → 电力室 → 控制室 → 线索区 → 逃生舱

## 区域设计

### 1. 出生舱（Starting Area）
- **位置**：场景起点 (0, 0, 0)
- **功能**：玩家出生点、操作提示、任务目标说明
- **布置内容**：
  - PlayerSpawnPoint：玩家出生点
  - OperationHintBoard：操作提示板
  - 初始灯光：柔和的白色灯光

### 2. 主走廊（Main Corridor）
- **位置**：从出生舱延伸 (0, 0, 10) 到 (0, 0, 30)
- **功能**：连接各区域，引导玩家移动
- **布置内容**：
  - DirectionSigns：方向指示牌
  - WarningLights：警报灯
  - 管道、箱子、电缆等装饰物
  - 应急灯光：红色闪烁灯光

### 3. 电力室（Power Room）
- **位置**：走廊末端左侧 (-10, 0, 30)
- **功能**：电力恢复谜题区域
- **布置内容**：
  - PowerPuzzlePoint：电力开关和能源模块
  - PowerCore：电源核心
  - 电源箱、电缆、ACB线索牌
  - 蓝色主色调灯光

### 4. 控制室（Control Room）
- **位置**：走廊末端右侧 (10, 0, 30)
- **功能**：警报解除谜题区域
- **布置内容**：
  - AlarmConsolePoint：警报解除控制台
  - AlarmScreen：警报屏幕
  - 四色按钮（Red, Blue, Yellow, Green）
  - 红色警报灯
  - 颜色线索提示

### 5. 线索区（Clue Area）
- **位置**：控制室后方 (10, 0, 40)
- **功能**：密码线索、环境叙事
- **布置内容**：
  - PasswordCluePoint：密码线索点
  - CrewTerminal：船员终端
  - 船员日志、储物柜编号、终端提示
  - 给出密码 7426

### 6. 逃生舱区（Escape Pod Area）
- **位置**：场景终点 (0, 0, 50)
- **功能**：最终密码门、逃脱结算触发
- **布置内容**：
  - PasswordKeypadPoint：逃生舱密码盘
  - EscapeDoorPoint：最终逃生门
  - EscapeZonePoint：逃脱触发区
  - 逃生舱模型、终点灯光

## 灯光氛围设计

### 正常灯光
- 出生舱：柔和白色灯光 (Intensity: 0.8)
- 走廊：中性白色灯光 (Intensity: 0.6)

### 应急灯光
- 走廊：红色闪烁灯光 (Intensity: 0.4)
- 电力室：蓝色主色调 (Intensity: 0.7)

### 警报灯光
- 控制室：红色警报灯 (Intensity: 1.0)
- 警报解除后：恢复正常灯光

### 终点区域
- 逃生舱：高亮白色灯光 (Intensity: 1.2)

## 视觉效果优化

### 环境装饰
- 管道系统：天花板和墙壁管道
- 电缆：地面和墙壁电缆
- 箱子：储物箱和设备箱
- 控制台：各种控制面板和屏幕

### 太空背景
- 窗外星空
- 星球模型
- 飞船残骸等视觉元素

## 材质设计

### 主要材质
- 金属材质：银灰色金属质感
- 玻璃材质：透明玻璃效果
- 发光材质：控制台和屏幕
- 警报材质：红色闪烁效果

### 颜色方案
- 主色调：银灰色、蓝色
- 强调色：红色（警报）、绿色（正常）、黄色（警告）
- 背景色：深空黑色

## 预制件清单

### Environment 文件夹
1. PowerRoomObjects.prefab - 电力室物体集合
2. ControlConsole.prefab - 控制台
3. EscapePod.prefab - 逃生舱
4. WarningLight.prefab - 警报灯
5. CorridorSection.prefab - 走廊段
6. PipeSystem.prefab - 管道系统
7. CableSystem.prefab - 电缆系统

## 技术实现

### Unity版本
- Unity 2019.3.7f1 (64-bit)

### 渲染管线
- HDRP (High Definition Render Pipeline)

### 灯光类型
- Point Light：点光源
- Area Light：面光源
- Spot Light：聚光灯

### 优化建议
1. 使用LOD系统优化远处物体
2. 合理使用光照贴图减少实时光源
3. 使用遮挡剔除优化渲染性能
4. 控制多边形数量，保持运行流畅

## 提交内容清单
1. Assets/_Project/Scenes/SceneDesign_TestScene.unity
2. Assets/_Project/Prefabs/Environment/PowerRoomObjects.prefab
3. Assets/_Project/Prefabs/Environment/ControlConsole.prefab
4. Assets/_Project/Prefabs/Environment/EscapePod.prefab
5. Assets/_Project/Prefabs/Environment/WarningLight.prefab
6. Assets/_Project/Materials/
7. Assets/_Project/Docs/SceneDesign.md
