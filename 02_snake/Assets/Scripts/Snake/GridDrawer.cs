using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace 贪食蛇
{
    /// <summary>
    /// 新的“画笔”。
    /// 控制台版：Console.SetCursorPosition(x, y) + Console.Write("■")。
    /// Unity 版：在 Canvas 上摆一个 Image 方块，用 anchoredPosition 定位。
    ///
    /// 坐标换算：控制台里 x 每次 += 2（一个汉字占两列），
    /// 这里一格 = 控制台两列，所以屏幕列 = pos.x / 2。
    /// </summary>
    static class GridDrawer
    {
        public const float CELL = 24f;          // 每一格多少像素
        const int COLS = Game.w / 2;            // 80 / 2 = 40 列
        const int ROWS = Game.h;                // 20 行

        static Canvas canvas;
        static Font font;
        static RectTransform sceneRoot;

        // 当前游戏场景的棋盘根节点（地图、蛇、食物都挂在它下面）
        public static RectTransform BoardRoot { get; private set; }
        public static RectTransform SceneRoot => sceneRoot;

        // ---------------- 初始化 ----------------
        public static void InitCanvas()
        {
            if (canvas != null) return;

            var canvasGo = new GameObject("SnakeCanvas", typeof(Canvas), typeof(CanvasScaler));
            canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1024f, 768f);
            scaler.matchWidthOrHeight = 0.5f;

            // 中文字体：优先微软雅黑，实在没有就用 Unity 自带字体
            font = Font.CreateDynamicFontFromOSFont(
                new[] { "Microsoft YaHei", "SimHei", "Arial" }, 32);
            if (font == null)
                font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            // 全屏黑底，对应控制台的黑窗口
            RectTransform bg = NewRect("Background", canvas.transform);
            Stretch(bg);
            var img = bg.gameObject.AddComponent<Image>();
            img.color = Color.black;
            img.raycastTarget = false;
        }

        // 每次切换场景（对应 Console.Clear）新建一个干净的根节点
        public static RectTransform NewSceneRoot(string name)
        {
            RectTransform rt = NewRect("Scene_" + name, canvas.transform);
            Stretch(rt);
            return rt;
        }

        public static void SetSceneRoot(RectTransform root)
        {
            sceneRoot = root;
            BoardRoot = null;
        }

        // ---------------- 棋盘 ----------------
        public static void CreateBoard()
        {
            BoardRoot = NewRect("Board", sceneRoot);
            BoardRoot.anchorMin = BoardRoot.anchorMax = new Vector2(0.5f, 0.5f);
            BoardRoot.pivot = new Vector2(0.5f, 0.5f);
            BoardRoot.sizeDelta = new Vector2(COLS * CELL, ROWS * CELL);
            BoardRoot.anchoredPosition = Vector2.zero;

            var img = BoardRoot.gameObject.AddComponent<Image>();
            img.color = new Color(0.04f, 0.06f, 0.09f);
            img.raycastTarget = false;
        }

        // 造一个格子（相当于 Console.Write 一个字符）
        public static RectTransform CreateCell(Position p, Color color)
        {
            RectTransform rt = NewRect("Cell", BoardRoot);
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f); // 棋盘左上角为原点
            rt.pivot = new Vector2(0f, 1f);
            rt.sizeDelta = new Vector2(CELL - 1f, CELL - 1f);

            var img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = false;

            SetCellPos(rt, p);
            return rt;
        }

        // 相当于 Console.SetCursorPosition：只改位置，不重造方块
        public static void SetCellPos(RectTransform rt, Position p)
        {
            rt.anchoredPosition = new Vector2((p.x / 2) * CELL + 0.5f, -p.y * CELL - 0.5f);
        }

        // ---------------- 文字 / 按钮 ----------------
        public static Text CreateText(string name, Transform parent, string content,
            int size, Color color, TextAnchor anchor)
        {
            RectTransform rt = NewRect(name, parent);

            var text = rt.gameObject.AddComponent<Text>();
            text.font = font;
            text.text = content;
            text.fontSize = size;
            text.color = color;
            text.alignment = anchor;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            return text;
        }

        public static RectTransform CreateButton(Transform parent, string label,
            Vector2 anchoredPos, Vector2 size, Color color)
        {
            RectTransform rt = NewRect("Button", parent);
            rt.anchorMin = rt.anchorMax = new Vector2(1f, 1f); // 屏幕右上角
            rt.pivot = new Vector2(1f, 1f);
            rt.sizeDelta = size;
            rt.anchoredPosition = anchoredPos;

            var img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = false;

            Text text = CreateText("Label", rt, label, 20, Color.white, TextAnchor.MiddleCenter);
            Stretch(text.rectTransform);
            return rt;
        }

        // 手写点击检测，不用 EventSystem，少一堆配置
        public static bool Clicked(RectTransform rt)
        {
            if (rt == null) return false;
            if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame) return false;
            return RectTransformUtility.RectangleContainsScreenPoint(
                rt, Mouse.current.position.ReadValue(), null);
        }

        // ---------------- 小工具 ----------------
        public static RectTransform NewRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            return rt;
        }

        public static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}
