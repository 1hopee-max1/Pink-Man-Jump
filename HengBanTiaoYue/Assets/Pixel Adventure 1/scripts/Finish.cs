using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Finish : MonoBehaviour
{
    private AudioSource finishSound; //定义音乐
     
    private bool levelCompleted = false; //标记是否完成关卡

    private void Start()
    {
        finishSound = GetComponent<AudioSource>(); //获取音频组件
    }

    private void OnTriggerEnter2D(Collider2D collision) //触发器和实体发生碰撞时使用
    {
        if(collision.gameObject.name == "Player" && !levelCompleted) //碰到Player并且游戏还未完成
        {
            finishSound.Play();//释放音乐 不加音乐后边代码会被阻断在这
            levelCompleted = true;//修改游戏判断结束的标志
            Invoke("CompleteLevel", 2f);//2秒后调用CompleteLevel这个函数
        }
    }

    private void CompleteLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);//场景跳转
    }

}
