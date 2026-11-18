using UnityEngine;

namespace 贪食蛇
{
    /// <summary>
    /// 原来的 GameObject 改名为 GridObject：
    /// Unity 自己有一个 UnityEngine.GameObject，重名会打架，所以只改这一个类名。
    /// 另外多存一个 view，表示它在屏幕上对应的那个 UI 方块。
    /// </summary>
    abstract class GridObject : IDraw
    {
        // 位置
        public Position pos;
        // 屏幕上对应的 UI 方块
        protected RectTransform view;

        public abstract void Draw();
    }
}
