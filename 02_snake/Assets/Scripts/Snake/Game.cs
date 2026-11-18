using UnityEngine;

namespace 贪食蛇
{
    /// <summary>
    /// 场景类型枚举
    /// </summary>
    public enum E_SceneType
    {
        /// <summary>
        /// 开始场景
        /// </summary>
        Start,
        /// <summary>
        /// 游戏场景
        /// </summary>
        Game,
        /// <summary>
        /// 结束场景
        /// </summary>
        End,
    }

    /// <summary>
    /// 原来是一个普通类 + while(true) 主循环；
    /// 挂到 Unity 物体上后，主循环换成 Unity 每帧调用的 Update()。
    /// </summary>
    public class Game : MonoBehaviour
    {
        // 游戏窗口宽高（沿用控制台版的数值）
        public const int w = 80;
        public const int h = 20;

        // 当前场景
        public static ISceneUpdate nowScene;

        // 当前场景的 UI 根节点
        static RectTransform sceneRoot;

        void Awake()
        {
            // 对应控制台版的 Console.SetWindowSize / 清屏准备
            GridDrawer.InitCanvas();
        }

        // 游戏开始（对应原来的 Start() 里的 while 循环）
        void Start()
        {
            ChangeScene(E_SceneType.Start);
        }

        // 原来写在 while(true) 里的 nowScene.Update()，交给 Unity 每帧调用
        void Update()
        {
            if (nowScene != null)
            {
                nowScene.Update();
            }
        }

        public static void ChangeScene(E_SceneType sceneType)
        {
            // 对应控制台版的 Console.Clear()：
            // 销毁上一场景的 UI，再新建一个干净的场景根节点
            if (sceneRoot != null)
            {
                sceneRoot.gameObject.SetActive(false);
                UnityEngine.Object.Destroy(sceneRoot.gameObject);
            }

            sceneRoot = GridDrawer.NewSceneRoot(sceneType.ToString());
            GridDrawer.SetSceneRoot(sceneRoot);

            switch (sceneType)
            {
                case E_SceneType.Start:
                    nowScene = new StartScene();
                    break;
                case E_SceneType.Game:
                    nowScene = new GameScene();
                    break;
                case E_SceneType.End:
                    nowScene = new EndScene();
                    break;
            }
        }
    }
}
