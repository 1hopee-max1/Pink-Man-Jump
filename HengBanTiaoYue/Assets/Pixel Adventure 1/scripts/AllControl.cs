using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AllControl : MonoBehaviour //实现全局控制的脚本
{
    public class GameManager //整个游戏就一个gameManager
    {
        //单例模式
        /*
        你调用：GameManager.Instance
        进入 get
        发现 _instance == null（空盒子）
        创建一个新的 GameManager() 放进盒子
        把盒子里的对象返回给你
        第二次调用GameManager.Instance
        进入get
        发现_instance已经有东西了，不是null了
        那就返回原来的那个对象
        */


        private static GameManager _instance; //存放单例的盒子
        public static GameManager Instance //给外部的接口
        {
            get
            {
                if (_instance == null) _instance = new GameManager();
                return _instance;
            }
        }
        public int score = 0;
        public int levelStartScore = 0;
    }

}
