# UnityPractice

Unity 学习练习集。每个阶段一个独立工程，记录从零开始到能交付的完整过程。

最终作品不在本仓库，见 [unity-digital-twin](https://github.com/Asayarr/unity-digital-twin)。

## 进度

| 编号 | 项目 | 内容 | 状态 |
|---|---|---|---|
| 01 | `01_UnityBasics` | 编辑器、生命周期、Transform、物理、新 Input System | 进行中 |
| 02 | `02_SnakeGame` | 蛇重做：第一个能打包的完整小游戏 | 未开始 |
| 03 | `03_UGUI` | 界面：开始页 / 设置页 / 排行榜 | 未开始 |
| 04 | `04_ModelImport` | Blender 白模导入、材质、缩放校准 | 未开始 |
| 05 | `05_DataLink` | WebSocket 实时数据 + XCharts 图表 + 打包 | 未开始 |

## 结构

```
UnityPractice/
├─ 01_UnityBasics/     独立 Unity 工程
│   ├─ Assets/
│   ├─ Packages/
│   └─ ProjectSettings/
├─ 02_SnakeGame/
└─ ...
```

每个子目录都是独立的 Unity 工程，用 Unity Hub 单独打开。

## 环境

| 项 | 版本 |
|---|---|
| Unity | 6000.3.28f1（Universal 3D / URP） |
| Blender | 4.5.15 |
| IDE | Visual Studio 2026 |
| 参考课程 | 唐老狮《Unity 四部曲》入门篇（B站 BV1HX4y1V71E） |

## 关于 .gitignore

Unity 官方模板写的是 `/[Ll]ibrary/`，开头斜杠表示**只匹配根目录**。

本仓库是多项目容器，所以所有目录规则都加了 `**/` 前缀，否则每个子项目里几 GB 的 `Library/` 都会被推上来。