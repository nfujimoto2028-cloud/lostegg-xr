using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuApper : MonoBehaviour
{
    public SceneVariable sceneVariable;
    GameObject gameObject;
    GameVariable gameVariable;
    GameObject[] Texts;
    public int num = -1;
    // Start is called before the first frame update
    void Start()
    {
        //sceneVariable = GameObject.Find("SceneVariable").GetComponent<SceneVariable>();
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
        if (sceneVariable.n == 3)
        {
            Time.timeScale = 0f;
            AllTrue();
            for (int i = 2; i < 8; i++)
            {
                Texts[i].GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
            }
            if (num != -1)
            {
                Texts[num + 2].GetComponent<Image>().color = new Color(0f, 1f, 1f, 1f);
            }

            if (sceneVariable.Inputs[0] && !sceneVariable.PastInputs[0])
            {
                if (num == -1)
                {
                    num = 1;
                }
                if (num == 0)
                {
                    num = 6;
                }
                num -= 1;
                PlaySe1();
            }
            if (sceneVariable.Inputs[1] && !sceneVariable.PastInputs[1])
            {
                num += 1;
                num %= 6;
                PlaySe1();
            }

            if (sceneVariable.Inputs[4] && !sceneVariable.PastInputs[4])
            {
                PlaySe1();
                sceneVariable.PastInputs[4] = true;
                if (num == 0)
                {
                    sceneVariable.n = 1;
                }
                else if (num == 1)
                {
                    sceneVariable.n = 8;
                }
                else if (num == 2)
                {
                    sceneVariable.n = 9;
                }
                else if (num == 3)
                {
                    sceneVariable.n = 5;
                }
                else if (num == 4)
                {
                    sceneVariable.n = 4;
                }
                else if (num == 5)
                {
                    SceneManager.LoadScene("Title");
                }
            }
            if (sceneVariable.Inputs[5] && !sceneVariable.PastInputs[5])
            {
                sceneVariable.PastInputs[5] = true;
                sceneVariable.n = 1;
                PlaySe1();
            }



        }
        else if (sceneVariable.n == 4)
        {
            Time.timeScale = 0f;
        }
        else if (sceneVariable.n == 5)
        {
            Time.timeScale = 0f;
            AllFalse();
        }
        else
        {
            Time.timeScale = 1.0f;
            AllFalse();
            num = -1;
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
