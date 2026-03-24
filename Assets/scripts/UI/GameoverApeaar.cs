using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameoverApeaar : MonoBehaviour
{
    // Start is called before the first frame update
    public SceneVariable sceneVariable;
    GameObject gameObject;
    GameVariable gameVariable;
    GameObject[] Texts;
    public int num = -1;
    public float timer = 0;
    private bool timeron = false;

    void Start()
    {
        Texts = new GameObject[transform.childCount];
        gameObject = GameObject.Find("GameVariable");
        gameVariable = gameObject.GetComponent<GameVariable>();
        for (int i = 0; i < transform.childCount; i++)
        {
            Texts[i] = transform.GetChild(i).gameObject; // GetChild()で子オブジェクトを取得
            //Debug.Log($"検索方法１： {i} 番目の子供は {Texts[i].name} です");
            Texts[i].SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (sceneVariable.n == 9)
        {
            timeron = true;
        }
        else
        {
            timeron = false;
            num = -1;
        }

        Timer();

        if (timer == 0)
        {
            AllFalse();
        }
        if (timer > 3)
        {
            AllTrue();
            for (int i = 2; i < 4; i++)
            {
                Texts[i].GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
            }
            if (num != -1)
            {
                Texts[num + 2].GetComponent<Image>().color = new Color(0f, 1f, 1f, 1f);
            }
            if ((sceneVariable.Inputs[3] && !sceneVariable.PastInputs[3]) || (sceneVariable.Inputs[2] && !sceneVariable.PastInputs[2]))
            {
                num += 1;
                num %= 2;
                PlaySe1();
            }
            if (sceneVariable.Inputs[4] && !sceneVariable.PastInputs[4])
            {
                PlaySe1();
                sceneVariable.PastInputs[4] = true;
                if (num == 0)
                {
                    sceneVariable.n = 7;
                }
                else if (num == 1)
                {
                    SceneManager.LoadScene("Title");
                }
            }
        }
    }

    void Timer()
    {
        if (timeron)
        {
            timer += Time.deltaTime;
        }
        else
        {
            timer = 0;
        }
    }

    void AllFalse()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            Texts[i].SetActive(false);
        }
    }

    void AllTrue()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            Texts[i].SetActive(true);
        }
    }

    void PlaySe1()
    {
        GetComponent<AudioSource>().volume = gameVariable.SeVol / 10f;
        GetComponent<AudioSource>().Play();
    }
}
