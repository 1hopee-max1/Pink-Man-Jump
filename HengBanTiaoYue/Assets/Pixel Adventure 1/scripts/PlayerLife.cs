using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using static AllControl;
public class PlayerLife : MonoBehaviour
{
    // Start is called before the first frame update

    private Rigidbody2D rb;//物理身体
    private Animator anim;//动画
    [SerializeField] private AudioSource dethSoundEffect;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();//找到自己身上的物理组件
        anim = GetComponent<Animator>();//找到自己身上的动画组件
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Trap"))//如果碰到了标签为Trap 的物体
        {
            dethSoundEffect.Play();
            Die();//执行死亡函数
        }
    }

    private void Die() {

        rb.bodyType = RigidbodyType2D.Static;//让物体静止不能动，不受重力
        anim.SetTrigger("death");//播放死亡动画
        GameManager.Instance.score = GameManager.Instance.levelStartScore;
    }

    private void RestartLevel() {

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);//重启当前关卡
    }



}
