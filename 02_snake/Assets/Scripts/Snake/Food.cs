using UnityEngine;

namespace 贪食蛇
{
    class Food : GridObject
    {
        public Food(Snake snake)
        {
            RandomPos(snake);
            view = GridDrawer.CreateCell(pos, Color.cyan);
        }

        public override void Draw()
        {
            GridDrawer.SetCellPos(view, pos);
        }

        // 生成随机位置 和 蛇的位置不重叠
        public void RandomPos(Snake snake)
        {
            System.Random r = new System.Random(); // 写全名，避免和 UnityEngine.Random 冲突
            int x = r.Next(2, Game.w / 2 - 1) * 2;
            int y = r.Next(1, Game.h - 4);
            pos = new Position(x, y);

            if (snake.CheckSamePos(pos))
            {
                RandomPos(snake);
            }
        }
    }
}
