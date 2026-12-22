using UnityEngine;

public class Lesson01 : MonoBehaviour
{
    //类似构造函数
    private void Awake()
    {
        Debug.Log("1");
        //Debug.LogError("出错了");
        //Debug.LogWarning("警告");

        print("hi");
    }

    //每次激活的时候都会调用
    private void OnEnable()
    {
        print("OnEnable");
    }

    //第一次帧更新的时候运行
    private void Start()
    {
        print("start");
    }

    //进行物理更新
    //每一帧都执行 但是这个帧和游戏帧不同
    //它的时间间隔 是可以在 project setting中的Time里去设置的
    private void FixedUpdate()
    {
        print("fixedupdate");
    }


    //主要用于处理游戏核心逻辑更新的函数
    private void Update()
    {
        print("update");
    }


    //一般是用来处理 摄像机位置更新的相关内容的
    //update和lateupdate之间 Unity进行了一些处理（影响渲染相关的结果） 处理我们动画相关的更新
    private void LateUpdate()
    {
        print("lateupdate");
    }

    //失活的时候调用 与OnEnable对应
    private void OnDisable()
    {
        print("OnDisable");
    }


    //消除对象后调用
    //先调用一次失活 再调用OnDestroy
    private void OnDestroy()
    {
        print("OnDestroy");
    }
}
