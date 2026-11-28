# Tiny Fly

![Unity](https://img.shields.io/badge/Unity-2022.3%20LTS-black?logo=unity&logoColor=white)
![C%23](https://img.shields.io/badge/C%23-9.0-239120?logo=csharp&logoColor=white)
![License](https://img.shields.io/badge/license-MIT-blue)

一个单键操作的 2D 休闲小游戏。点击让方块上升，穿过管道缝隙得分，撞到管道或上下边界即结束。

用 Unity 2022.3 LTS 从零搭建，目标是把「状态机、对象池、数据驱动难度、音效与操作反馈」这一套最小可用的工程结构跑通，作为后续接入广告变现与 Android 打包的底座。

## 玩法

| 操作 | 说明 |
| --- | --- |
| 鼠标左键 / 空格 | 上升（首次点击开始游戏） |
| R | 死亡后重开 |

每穿过一组管道 +1 分。管道速度与生成间隔随分数递增，且都设了上下限。

## 如何运行

1. 安装 **Unity 2022.3 LTS**（本项目在 `2022.3.62f2c1` 上开发）
2. Clone 本仓库，用 Unity Hub 打开项目根目录
3. 打开 `Assets/Scenes/SampleScene.unity`
4. 点 Play

> 首次打开需要等 Unity 重建 `Library/`，约 1–3 分钟；之后再开是秒开。

## 技术实现

- **状态机**：`GameManager` 管理 `Ready / Playing / Dead` 三态，所有游戏逻辑以状态为门禁，避免死亡后仍能加分、移动或重复触发死亡。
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
├── Prefabs/      PipePair 预制体
├── Scenes/       SampleScene
└── Scripts/
    ├── AudioManager.cs      音效单例
    ├── CameraShake.cs       屏幕震动
    ├── DifficultyConfig.cs  难度曲线
    ├── GameManager.cs       状态机 / 计分 / 死亡
    ├── ObjectPool.cs        对象池
    ├── PipePair.cs          单组管道逻辑
    ├── PipeSpawner.cs       管道生成循环
    └── PlayerController.cs  玩家输入与碰撞
```

## 开发日志

已完成：点击上升、重力下落、边界死亡、场景重开、
    管道生成、对象池、难度曲线、管道碰撞、
    音效系统、屏幕震动、死亡粒子、得分反馈。

## 素材与许可

- 音效：[Kenney](https://kenney.nl)
- 代码：[MIT](LICENSE)
