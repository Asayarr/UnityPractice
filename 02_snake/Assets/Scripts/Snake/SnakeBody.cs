using UnityEngine;

namespace 贪食蛇
{
    enum E_SnakeBodyType
    {
        /// <summary>
        /// 蛇头
        /// </summary>
        Head,
        /// <summary>
        /// 蛇身
        /// </summary>
        Body,
    }

    class SnakeBody : GridObject
    {
        private E_SnakeBodyType type;

        public SnakeBody(E_SnakeBodyType type, int x, int y)
        {
            this.type = type;
            this.pos = new Position(x, y);

            // 对应控制台里的 ConsoleColor.Yellow / Green
            view = GridDrawer.CreateCell(pos, type == E_SnakeBodyType.Head ? Color.yellow : Color.green);
        }

        public override void Draw()
        {
            GridDrawer.SetCellPos(view, pos);
        }
    }
}
