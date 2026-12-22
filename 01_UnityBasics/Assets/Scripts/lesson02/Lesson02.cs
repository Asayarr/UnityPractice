using System.Collections.Generic;
using System.Threading;
using Unity.Hierarchy;
using UnityEngine;
using UnityEngine.UIElements;

public class Lesson02 : MonoBehaviour
{
    public Lesson02 otherlesson02;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        #region 成员


        //1.获取依附的GameObject
        print(this.gameObject.name);

        //2.获取依附的GameObject的位置信息
        print(this.transform.position);
        print(this.transform.eulerAngles);
        print(this.transform.lossyScale);
        //this.gameObject.transform 这种写法和上面的写法效果一样 都得到依附的对象的位置信息

        //3.获取脚本是否激活
        this.enabled = false;


        //获取别的脚本对象 依附的gameObject
        print(otherlesson02.gameObject.name);

        #endregion

        #region 脚本
        //1.得到自己挂载的单个脚本

        //跟据脚本名获取
        //获取脚本的方法 如果获取失败没有对应的脚本 就会返回NULL
        Lesson02_Test t = this.GetComponent("Lesson02_Test") as Lesson02_Test;
        print(t);

        //跟据Type获取
        t = this.GetComponent(typeof(Lesson02_Test)) as Lesson02_Test;
        print(t);
        //跟据泛型获取
        t = this.GetComponent<Lesson02_Test>();
        print(t);
        #endregion

        //2.得到自己挂在的多个脚本
        Lesson02[] array = this.GetComponents<Lesson02>();  //数组
        print(array.Length);

        List<Lesson02> list = new List<Lesson02>(); //List
        this.GetComponents<Lesson02>(list);
        print(list.Count);

        //3.得到子对象挂在的脚本（它默认也会找自己身上是否挂该脚本）
        //函数是有一个参数的 默认是false 如果子对象失活 是不会去找这个对象上是否有某个脚本的
        //true失活也会找
        t = this.GetComponentInChildren<Lesson02_Test>(true);
        print(t);
        //得子对象 挂在脚本
        Lesson02_Test[] lts = this.GetComponentsInChildren<Lesson02_Test>(true); //数组
        print(lts.Length);

        List<Lesson02_Test> list2 = new List<Lesson02_Test>(); //List
        this.GetComponentsInChildren<Lesson02_Test>(true, list2);
        print(list2.Count);

        //4.得到父对象挂在的脚本（它默认也会找自己身上是否挂该脚本）
        t = this.GetComponentInParent<Lesson02_Test>();
        print(t);


        lts = this.GetComponentsInParent<Lesson02_Test>();
        print(lts.Length);

        //5.尝试获取脚本
        Lesson02_Test l2t;
        //提供了一个更加安全的 获得单个脚本的方法 如果得到了 就返回true
        //然后进行逻辑处理
        if(this.TryGetComponent<Lesson02_Test>(out l2t))
        {

        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
