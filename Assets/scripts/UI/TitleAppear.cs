using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TitleAppear : MonoBehaviour
{
    public SceneVariable sceneVariable;
    GameObject gameObject;
    GameVariable gameVariable;
    GameObject[] Texts;
    private int num = -1;
    // Start is called before the first frame update
    void Start()
    {
        gameObject = GameObject.Find("GameVariable");
        gameVariable = gameObject.GetComponent<GameVariable>();
        Texts = new GameObject[transform.childCount];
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
        if (sceneVariable.n == 3 || sceneVariable.n == 1)
        {
            AllTrue();
            for (int i = 2; i < 5; i++)
            {
                Texts[i].GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
            }
            if (num != -1)
            {
                Texts[num + 2].GetComponent<Image>().color = new Color(0f, 1f, 1f, 1f);
            }
            if ((sceneVariable.Inputs[0] && !sceneVariable.PastInputs[0]))
            {
                if (num == -1)
                {
                    num = 1;
                }
                if (num == 0)
                {
                    num = 3;
                }
                num -= 1;
                PlaySe1();
            }
            if ((sceneVariable.Inputs[1] && !sceneVariable.PastInputs[1]))
            {
                num += 1;
                num %= 3;
                PlaySe1();
            }
            if (sceneVariable.Inputs[4] && !sceneVariable.PastInputs[4])
            {
                PlaySe1();
                sceneVariable.PastInputs[4] = true;
                if (num == 0)
                {
                    SceneManager.LoadScene("LostEggStage");//ゲームへ
                }
                else if (num == 1)
                {
                    sceneVariable.n = 4;
                    //setting
                }
                else if (num == 2)
                {
                    sceneVariable.n = 2;
                }
            }
        }
        else
        {
            num = -1;
        }
    }
    void PlaySe1()
    {
        GetComponent<AudioSource>().volume = gameVariable.SeVol / 10f;
        GetComponent<AudioSource>().Play();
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
}
