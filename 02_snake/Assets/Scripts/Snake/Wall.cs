using UnityEngine;

namespace 贪食蛇
{
    class Wall : GridObject
    {
        public Wall(int x, int y)
        {
            pos = new Position(x, y);
            view = GridDrawer.CreateCell(pos, Color.red);
        }

        public override void Draw()
        {
            GridDrawer.SetCellPos(view, pos);
        }
    }
}
