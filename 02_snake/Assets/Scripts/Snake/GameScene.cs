using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace 贪食蛇
{
    class GameScene : ISceneUpdate
    {
        Map map;
        Snake snake;
        Food food;

        // 本局得分
        // static：结束场景（EndScene）也需要读取这个分数
        public static int score = 0;

        // 控制台版用 updateIndex % 4444 控制速度（死循环转得飞快）；
        // Unity 一帧只调用一次 Update，所以改成按秒计时。
        float moveTimer = 0f;
        const float MOVE_INTERVAL = 0.15f;

        Text scoreText;
        RectTransform restartButton;

        public GameScene()
        {
            // 每次进入游戏场景（新开一局）都从 0 分开始
            score = 0;

            // 准备棋盘（相当于 Console.Clear 之后的空白窗口）
            GridDrawer.CreateBoard();

            map = new Map();
            snake = new Snake(40, 10);
            food = new Food(snake);

            // 得分文字：放在棋盘最底行（控制台版的第 h-1 行）
            scoreText = GridDrawer.CreateText("Score", GridDrawer.BoardRoot,
                "得分：0", 22, Color.yellow, TextAnchor.MiddleLeft);
            RectTransform scoreRt = scoreText.rectTransform;
            scoreRt.anchorMin = scoreRt.anchorMax = new Vector2(0f, 0f);
            scoreRt.pivot = new Vector2(0f, 0f);
            scoreRt.sizeDelta = new Vector2(400f, GridDrawer.CELL);
            scoreRt.anchoredPosition = new Vector2(4f, 0f);

            // 重开按钮（新增的小功能，随时可以点）
            restartButton = GridDrawer.CreateButton(GridDrawer.SceneRoot, "重新开始",
                new Vector2(-20f, -16f), new Vector2(150f, 42f),
                new Color(0.12f, 0.54f, 0.30f));
        }

        public void Update()
        {
            // 计时到了才走一步
            moveTimer += Time.deltaTime;
            if (moveTimer >= MOVE_INTERVAL)
            {
                moveTimer = 0f;

                map.Draw();
                food.Draw();

                snake.Move();
                snake.Draw();

                // 先检测是否撞墙/撞自己：死了直接切结束场景
                if (snake.CheckEnd(map))
                {
                    Game.ChangeScene(E_SceneType.End);
                    return;
                }
                else
                {
                    // 没死才检测吃食物 -> 加一分 -> 刷新得分显示
                    if (snake.CheckEatFood(food))
                    {
                        ++score;
                    }

                    DrawScore();
                }
            }

            // 判断键盘输入
            HandleInput();
        }

        void HandleInput()
        {
            // 鼠标点“重新开始”
            if (GridDrawer.Clicked(restartButton))
            {
                Game.ChangeScene(E_SceneType.Game);
                return;
            }

            var kb = Keyboard.current;
            if (kb == null) return;

            if (kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame)
                snake.ChangeDir(E_MoveDir.Up);
            else if (kb.aKey.wasPressedThisFrame || kb.leftArrowKey.wasPressedThisFrame)
                snake.ChangeDir(E_MoveDir.Left);
            else if (kb.sKey.wasPressedThisFrame || kb.downArrowKey.wasPressedThisFrame)
                snake.ChangeDir(E_MoveDir.Down);
            else if (kb.dKey.wasPressedThisFrame || kb.rightArrowKey.wasPressedThisFrame)
                snake.ChangeDir(E_MoveDir.Right);
        }

        // 在棋盘最底行绘制得分
        void DrawScore()
        {
            scoreText.text = "得分：" + score;
        }
    }
}
