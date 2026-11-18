namespace 贪食蛇
{
    class EndScene : BeginOrEndBaseScene
    {
        public EndScene()
        {
            title = "游戏结束";
            // 原版是“回到开始界面”，这里改成直接重开，满足“有重开按钮”的验收
            choiceOne = "重新开始";
            score = "得分：" + GameScene.score;
        }

        public override void OnConfirm()
        {
            if (nowSelIndex == 0)
            {
                Game.ChangeScene(E_SceneType.Game);
            }
            else
            {
                QuitGame();
            }
        }
    }
}
