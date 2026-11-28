# Tiny Fly

![Unity](https://img.shields.io/badge/Unity-2022.3%20LTS-black?logo=unity&logoColor=white)
![C%23](https://img.shields.io/badge/C%23-9.0-239120?logo=csharp&logoColor=white)
![License](https://img.shields.io/badge/license-MIT-blue)

一个单键操作的 2D 休闲小游戏。点击让方块上升，穿过管道缝隙得分，撞到管道或上下边界即结束。

用 Unity 2022.3 LTS 从零搭建，目标是把「状态机、对象池、数据驱动难度、UI 分层、本地存档、音效与操作反馈」这一套最小可用的工程结构跑通，作为后续接入广告变现与 Android 打包的底座。

## 演示

![demo](demo.gif)

## 下载

[最新版本](https://github.com/Csxao/tiny-game/releases/latest)

- 平台：Windows 10 / 11 64 位
- 绿色包，无需安装
- 最高分保存在本机，换电脑不跟随

## 玩法

| 操作 | 说明 |
| --- | --- |
| 点击 START | 开始游戏 |
| 鼠标左键 / 空格 | 上升 |
| 点击 RETRY 或按 R | 死亡后重开 |

每穿过一组管道 +1 分。管道速度与生成间隔随分数递增，且都设了上下限，保证难度有天花板、不会变成不可通过。

最高分会自动保存，下次打开仍在。

## 如何运行

1. 安装 **Unity 2022.3 LTS**（本项目在 `2022.3.62f2c1` 上开发）
2. Clone 本仓库，用 Unity Hub 打开项目根目录
3. 打开 `Assets/Scenes/SampleScene.unity`
4. 点 Play

> 首次打开需要等 Unity 重建 `Library/`，约 1–3 分钟；之后再开是秒开。
> TextMeshPro 资源已随仓库提供，无需再导入。

## 技术实现

- **状态机**：`GameManager` 管理 `Ready / Playing / Dead` 三态，所有游戏逻辑以状态为门禁，避免死亡后仍能加分、移动或重复触发死亡。
- **界面分层**：`UIHud` 只负责显示（`ShowMenu / ShowHud / ShowDead / SetScore`）和转发按钮点击，规则仍然留在 `GameManager`，两边通过方法调用通信，UI 不反过来改游戏状态。
- **一键生成 UI**：`Assets/Editor/SetupUI.cs` 提供 `Tools → 搭建 UI` 菜单，按 1920×1080 参考分辨率生成 Canvas、开始页、计分 HUD、结算页并自动绑定引用，改版式只需重跑一次。
- **本地存档**：`PlayerPrefs` 存单个 `BestScore` 键，只在破纪录时写入并显式 `Save()`，不污染项目目录。
- **对象池**：`ObjectPool` 预热 6 组管道，用 `Queue` 复用实例，避免高频 `Instantiate / Destroy` 带来的 GC 卡顿。
- **数据驱动难度**：`DifficultyConfig` 是 ScriptableObject，速度、生成间隔、缝隙大小都能在 Inspector 里调。
- **动态缩放管道**：`PipePair` 按缝隙中心与大小实时计算上下管长度和位置，一组预制体就能适配任意缝隙。
- **音效系统**：`AudioManager` 单例 + `AudioSource.PlayOneShot`，多个音效可同时播放且互不打断；对象池复用时状态自动重置。
- **操作反馈**：撞击时屏幕震动（`CameraShake`）、死亡粒子爆开、穿过管道时管道闪色，强化打击感。

## 目录结构

```
Assets/
├── Audio/        音效
├── Config/       DifficultyConfig 资源
├── Editor/       SetupUI.cs
├── Prefabs/      PipePair 预制体
├── Scenes/       SampleScene
├── TextMesh Pro/ TMP 官方资源（字体、着色器）
└── Scripts/
    ├── AudioManager.cs      音效单例
    ├── CameraShake.cs       屏幕震动
    ├── DifficultyConfig.cs  难度曲线
    ├── GameManager.cs       状态机 / 计分 / 死亡 / 存档
    ├── ObjectPool.cs        对象池
    ├── PipePair.cs          单组管道逻辑
    ├── PipeSpawner.cs       管道生成循环
    ├── PlayerController.cs  玩家输入与碰撞
    └── UIHud.cs             界面显示与按钮转发
```

## 已完成功能

- **核心循环**：点击上升、重力下落、上下边界死亡、场景重开
- **管道系统**：对象池生成、动态缩放、随分数递增的难度曲线
- **打击反馈**：音效（跳跃 / 得分 / 撞击 / 按钮）、屏幕震动、死亡粒子、穿管闪色
- **正式 UI**：开始页、实时计分 HUD、死亡结算页
- **本地存档**：记录最高分，关掉重开仍在
- **打包发布**：Windows 64 位构建已发布到 Releases

## Roadmap

- [x] 正式 UI（开始页 / 实时计分 / 死亡结算 / 最佳分存档）
- [x] Windows 构建并发布 Release
- [ ] AdMob 激励视频接入（复活、双倍奖励）
- [ ] Android 打包

## 素材与许可

- 音效：[Kenney](https://kenney.nl)
- 代码：[MIT](LICENSE)
