using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static AllControl;

public class item_collector : MonoBehaviour
{
    // Start is called before the first frame update
    int cherries = GameManager.Instance.score;
    [SerializeField] private Text cherriesText;
    [SerializeField] private AudioSource collectSoundEffect;

    private void Start()
    {
        GameManager.Instance.levelStartScore = GameManager.Instance.score;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Cherry"))//´¥Åöµ½tagÎªCherryµÄ
        {
            collectSoundEffect.Play();
            Destroy(collision.gameObject);
            cherries++;
            if (cherriesText != null) {
                cherriesText.text = "Cherries £º" + cherries;
                GameManager.Instance.score = cherries;
            }
        }
    }

}
