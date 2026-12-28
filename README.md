# KMA Body Drag — SPT 4.0.12 移植版

这是 [awnova/KMA-BodyDrag](https://github.com/awnova/KMA-BodyDrag) 的 SPT 4.0.12 移植。
原项目只支持 SPT 4.1.x；由于 4.0.12 与 4.1 的 Assembly-CSharp 内部类名/API 不同，本仓库做了适配。

- 原版作者：awnova（MIT）
- 适用：SPT **4.0.12**（EFT 1.0.0.0），单机
- 不适用：SPT 4.1.x、Fika 联机

## 安装

把 release 里的 `KMABodyDrag.dll` 放到：

```
<SPT 根目录>/BepInEx/plugins/KeepMeAlive/KMABodyDrag.dll
```

（原版 KMA 系列都装在这个文件夹；也可以直接放 `BepInEx/plugins/`）

## 用法（默认）

- 对准尸体**按住 F 约 1 秒**：拖起；轻点 F：正常搜刮
- 拖拽中再按 F：放下（也可通过站起来/趴下/拿主武器/走远/转身脱手）
- 拖拽时可以拔**手枪**打；拖拽中按 **Tab** 可以搜尸
- 设置：游戏内 F12 → `KMA Body Drag`
  - Drag Mode：`KMA`（长按/双击 + 提示条） / `Vanilla`（尸体菜单里多一个 Drag 选项） / `NoUI`
  - Drag Input：`Hold` / `DoubleTap`
  - Drag Modifier：无 / Shift / Ctrl / Alt
  - Hold Time、Interact Drops Body

## 相对上游的移植改动

4.0.12 的程序集里不少类型被混淆/改名，适配如下：

| 4.1 上游 | 4.0.12 移植 |
| --- | --- |
| `CorpseRagdoll` | `RagdollClass` |
| `TransformSync` | `GStruct138` |
| `AvailableInteractionState` / `InteractionAction` | `ActionsReturnClass` / `ActionsTypesClass` |
| `RemoveItemEventArgs` | `GEventArgs3` |
| `Corpse.GetTransformSync()` | `Corpse.method_20()`（不读缓存的 `TransformSyncs`，否则放下时尸体会弹回原位） |
| `Corpse.Init` | `Corpse.method_17`（4.0.12 的初始化方法，13 个参数） |
| `InteractionContextHelper.GetAvailableActions` | `GetActionsClass.smethod_8`（LootItem 分支） |
| `LayersMaskController` | `LayerMaskClass` |
| `NotificationManager` | `NotificationManagerClass` |
| `LocalizationManager` | 固定 `en`（语言设置仍可手动选） |
| `PhysicsExtensions.SyncTransforms/Simulate` | `Physics.SyncTransforms/Simulate`；`UnsupportRigidbody` 相关去掉 |
| `CorpseRagdoll._isPhysicsDone` | 新增 `IsPhysicsDone()` 扩展（刚体全部睡着/kinematic 即算完成） |
| `CorpseRagdoll.GetPartsTogether` | 4.0.12 无，去掉 |
| `MovementContext._yawLimit/_pitchTargetLimit` | `YawLimit` / `PitchTargetLimit` |
| `InputPreset.UpdateBindings`（读按键绑定） | 不支持，退回默认 F / 0.3 秒 |
| `EftScreenManager` 界面判断 | 简化（战斗界面恒显示） |
| Fika 联机 | 移除（4.0.12 无 Fika） |

## 构建

需要 .NET SDK（8+ 均可，本项目用 10 构建）：

```
dotnet build KMABodyDrag-Core/KMABodyDrag.csproj -c Release -p:SPTBaseDir="<SPT 根目录>"
```

构建会顺带把 DLL 复制到 `<SPT 根目录>/BepInEx/plugins/KeepMeAlive/`。

## 已知限制/未验证项

- 只测过单机 SPT 4.0.12。
- 按键绑定读取、界面状态判断、物理辅助（`PhysicsExtensions.UpdateController`）为简化实现。
- 原版的 Fika 联机同步代码仍在 `KMABodyDrag-Fika/` 目录中，但 4.0.12 构建不包含它。

## License

MIT — 见 `LICENSE.md`（原项目 awnova）。
