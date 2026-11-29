# Tiny Fly

![Unity](https://img.shields.io/badge/Unity-2022.3%20LTS-black?logo=unity&logoColor=white)
![C%23](https://img.shields.io/badge/C%23-9.0-239120?logo=csharp&logoColor=white)
![Platform](https://img.shields.io/badge/platform-Windows%20%7C%20Android%20%7C%20WebGL-lightgrey)
![License](https://img.shields.io/badge/license-MIT-blue)

一个单键操作的 2D 休闲小游戏。点击让方块上升，穿过管道缝隙得分，撞到管道或上下边界即结束；看一次激励视频可以原地复活。

用 Unity 2022.3 LTS 从零搭建，目标是把「状态机、对象池、数据驱动难度、UI 分层、本地存档、音效与操作反馈、广告变现、Android 打包」这一整套最小可用的工程结构跑通。

## 在线试玩

**<https://tiny-fly-csxao.netlify.app>**

> WebGL 版首次加载约 5–10 秒（需下载 6.5MB 资源），之后再打开会走缓存。

## 演示

![demo](demo.gif)

## 下载

[最新版本](https://github.com/Csxao/tiny-game/releases/latest)

| 平台 | 文件 | 说明 |
| --- | --- | --- |
| Windows 10 / 11 64 位 | `TinyFly-v0.2.0-win64.zip` | 解压后双击 `Tiny Fly.exe`，绿色包 |
| Android 8.0+ | `TinyFly-v0.2.0.apk` | 直接安装，需允许「安装未知来源应用」 |
| 浏览器（WebGL） | [在线试玩](https://tiny-fly-csxao.netlify.app) | 免安装，桌面与手机浏览器均可 |

## 玩法

| 操作 | 说明 |
| --- | --- |
| 点击 START | 开始游戏 |
| 鼠标左键 / 空格 / 触屏点击 | 上升 |
| 点击 RETRY 或按 R | 死亡后重开 |
| 死亡后点 WATCH AD +1 LIFE | 看一次激励视频，原地复活，分数保留 |

每穿过一组管道 +1 分。管道速度与生成间隔随分数递增，且都设了上下限，保证难度有天花板、不会变成不可通过。每局最多复活 1 次。

## 如何运行

1. 安装 **Unity 2022.3 LTS**（本项目在 `2022.3.62f2c1` 上开发）
2. Clone 本仓库，用 Unity Hub 打开项目根目录
3. 打开 `Assets/Scenes/SampleScene.unity`
4. 点 Play

> 首次打开需要等 Unity 重建 `Library/`，约 1–3 分钟；之后再开是秒开。
> TextMeshPro 资源已随仓库提供，无需再导入。

### 打 Android 包

1. Unity Hub → 该版本 → Add modules → 安装 **Android Build Support**（含 SDK / NDK / OpenJDK）
2. Project Settings → Player → Package Name、Minimum API Level 24、Target API Level 35
3. File → Build Settings → Android → Build

### 打 WebGL 包并部署

1. Unity Hub → 该版本 → Add modules → 安装 **WebGL Build Support**
2. Project Settings → Player → Publishing Settings：`Compression Format = Brotli`，勾选 `Decompression Fallback`
3. File → Build Settings → WebGL → Switch Platform → Build 到 `WebBuild/`
4. 本地验证：在 `WebBuild/` 下执行 `python -m http.server 8000`，打开 `http://localhost:8000`

> 直接双击 `index.html` 会白屏，必须走 http 服务。

5. 部署：`WebBuild/` 里的内容打包上传到 Netlify，站点即为在线版

## 技术实现

- **状态机**：`GameManager` 管理 `Ready / Playing / Dead` 三态，所有游戏逻辑以状态为门禁，避免死亡后仍能加分、移动或重复触发死亡。
- **界面分层**：`UIHud` 只负责显示（`ShowMenu / ShowHud / ShowDead / SetScore`）和转发按钮点击，规则仍然留在 `GameManager`，两边通过方法调用通信，UI 不反过来改游戏状态。
- **一键生成 UI**：`Assets/Editor/SetupUI.cs` 提供 `Tools → 搭建 UI` 菜单，按 1920×1080 参考分辨率生成 Canvas、开始页、计分 HUD、结算页、复活按钮并自动绑定引用，改版式只需重跑一次。
- **本地存档**：`PlayerPrefs` 存单个 `BestScore` 键，只在破纪录时写入并显式 `Save()`，不污染项目目录。
- **对象池**：`ObjectPool` 预热 6 组管道，用 `Queue` 复用实例，避免高频 `Instantiate / Destroy` 带来的 GC 卡顿；复活时 `PipeSpawner.ClearAll()` 把在飞的管道一次性回收，避免复活瞬间撞管。
- **数据驱动难度**：`DifficultyConfig` 是 ScriptableObject，速度、生成间隔、缝隙大小都能在 Inspector 里调。
- **动态缩放管道**：`PipePair` 按缝隙中心与大小实时计算上下管长度和位置，一组预制体就能适配任意缝隙。
- **音效系统**：`AudioManager` 单例 + `AudioSource.PlayOneShot`，多个音效可同时播放且互不打断；对象池复用时状态自动重置。
- **操作反馈**：撞击时屏幕震动（`CameraShake`）、死亡粒子爆开、穿过管道时管道闪色，强化打击感。
- **广告接入**：`AdManager` 单例封装 Google Mobile Ads 激励视频，对外只暴露 `ShowRewarded(onReward, onUnavailable)` 和 `IsReady`；奖励在 `OnAdFullScreenContentClosed` 里按 `earned` 标记发放，加载失败 5 秒后重试，关闭后立刻预加载下一条。

## 目录结构

```
Assets/
├── Audio/          音效
├── Config/         DifficultyConfig 资源
├── Editor/         SetupUI.cs
├── GoogleMobileAds/ Google Mobile Ads 插件
├── Prefabs/        PipePair 预制体
├── Scenes/         SampleScene
├── Shaders/        背景渐变着色器
├── TextMesh Pro/   TMP 官方资源
└── Scripts/
    ├── AdManager.cs          激励视频封装
    ├── AudioManager.cs       音效单例
    ├── CameraShake.cs        屏幕震动
    ├── DifficultyConfig.cs   难度曲线
    ├── GameManager.cs        状态机 / 计分 / 死亡 / 复活 / 存档
    ├── GradientBackground.cs 运行时生成渐变背景
    ├── ObjectPool.cs         对象池
    ├── PipePair.cs           单组管道逻辑
    ├── PipeSpawner.cs        管道生成循环
    ├── PlayerController.cs   玩家输入与碰撞
    ├── PlayerTrail.cs        飞行拖尾
    ├── RoundedSprite.cs      运行时生成圆角贴图
    ├── UIHud.cs              界面显示与按钮转发
    └── UIPunch.cs            分数弹跳 / 按钮按压

tools/               Android 模块与 cmdline-tools 安装脚本
WebBuild/            WebGL 构建产物
```

## 已完成功能

- **核心循环**：点击上升、重力下落、上下边界死亡、场景重开
- **管道系统**：对象池生成、动态缩放、随分数递增的难度曲线
- **打击反馈**：音效（跳跃 / 得分 / 撞击 / 按钮）、屏幕震动、死亡粒子、穿管闪色
- **正式 UI**：开始页、实时计分 HUD、死亡结算页（含 NEW BEST 提示）
- **本地存档**：记录最高分，关掉重开仍在
- **广告变现**：AdMob 激励视频复活，每局限一次，复活后清场续飞
- **多平台构建**：Windows 64 位 + Android APK + WebGL 在线版
- **视觉与手感**：渐变背景（自定义 shader）、圆角描边玩家、飞行拖尾、圆头管道、分数弹跳与按钮按压

## 已知限制

- AdMob 的广告需要设备能访问 Google 的广告服务器，中国大陆网络环境下通常加载失败并自动重试，属预期行为。
- 仅适配横屏 16:9，未做异形屏和折叠屏适配。
- WebGL 版首次加载需下载约 6.5MB 资源，弱网下会有 5–10 秒白屏等待；已开启 Data Caching，二次访问走缓存。
- 网页版的「看广告复活」为模拟发奖（WebGL 不支持 AdMob SDK），真机 Android 版才走真实激励视频。

## Roadmap

- [x] 正式 UI（开始页 / 实时计分 / 死亡结算 / 最佳分存档）
- [x] Windows 构建并发布 Release
- [x] Android 打包
- [x] AdMob 激励视频接入（复活）

## 素材与许可

- 音效：[Kenney](https://kenney.nl)
- 代码：[MIT](LICENSE)

## 关于作者
江汉大学数字媒体技术专业在读，方向为 Unity 客户端开发。