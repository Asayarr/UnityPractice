using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace 贪食蛇
{
    abstract class BeginOrEndBaseScene : ISceneUpdate
    {
        protected int nowSelIndex = 0;
        protected string title;
        protected string choiceOne;
        protected string score;

        Text titleText;
        Text scoreText;
        Text choiceOneText;
        Text choiceTwoText;
        bool built;

        public abstract void OnConfirm();

        public void Update()
        {
            if (!built) BuildUI();

            // 控制台版每帧重画文字；Unity 里只改内容/颜色
            titleText.text = title;
            scoreText.text = score ?? "";

            choiceOneText.text = choiceOne;
            choiceOneText.color = nowSelIndex == 0 ? Color.red : Color.white;

            choiceTwoText.text = "结束游戏";
            choiceTwoText.color = nowSelIndex == 1 ? Color.red : Color.white;

            // 处理输入
            HandleInput();
        }

        void BuildUI()
        {
            built = true;

            titleText = GridDrawer.CreateText("Title", GridDrawer.SceneRoot,
                title, 48, Color.white, TextAnchor.MiddleCenter);
            SetCentered(titleText.rectTransform, new Vector2(0f, 170f), new Vector2(700f, 80f));

            scoreText = GridDrawer.CreateText("Score", GridDrawer.SceneRoot,
                score ?? "", 30, Color.white, TextAnchor.MiddleCenter);
            SetCentered(scoreText.rectTransform, new Vector2(0f, 95f), new Vector2(600f, 50f));

            // 控制台里分别是第 8 行和第 10 行，这里是屏幕中部的两个选项
            choiceOneText = GridDrawer.CreateText("ChoiceOne", GridDrawer.SceneRoot,
                choiceOne, 32, Color.red, TextAnchor.MiddleCenter);
            SetCentered(choiceOneText.rectTransform, new Vector2(0f, 10f), new Vector2(500f, 50f));

            choiceTwoText = GridDrawer.CreateText("ChoiceTwo", GridDrawer.SceneRoot,
                "结束游戏", 32, Color.white, TextAnchor.MiddleCenter);
            SetCentered(choiceTwoText.rectTransform, new Vector2(0f, -60f), new Vector2(500f, 50f));
        }

        void SetCentered(RectTransform rt, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;
        }

        void HandleInput()
        {
            // 鼠标可以直接点选项
            if (GridDrawer.Clicked(choiceOneText.rectTransform))
            {
                nowSelIndex = 0;
                OnConfirm();
                return;
            }
            if (GridDrawer.Clicked(choiceTwoText.rectTransform))
            {
                nowSelIndex = 1;
                OnConfirm();
                return;
            }

            var kb = Keyboard.current;
            if (kb == null) return;

            if (kb.upArrowKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame)
            {
                --nowSelIndex;
                if (nowSelIndex < 0)
                {
                    nowSelIndex = 0;
                }
            }
            else if (kb.downArrowKey.wasPressedThisFrame || kb.sKey.wasPressedThisFrame)
            {
                ++nowSelIndex;
                if (nowSelIndex > 1)
                {
                    nowSelIndex = 1;
                }
            }
            else if (kb.enterKey.wasPressedThisFrame || kb.jKey.wasPressedThisFrame)
            {
                OnConfirm();
            }
        }

        // 对应 Console 版里的 Environment.Exit(0)
        protected void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
