using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreditsAppear : MonoBehaviour
{
    public SceneVariable sceneVariable;
    GameObject[] Texts;
    public GameVariable gameVariable;
    // Start is called before the first frame update
    void Start()
    {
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
        if (sceneVariable.n == 2)
        {
            AllTrue();

            if (sceneVariable.Inputs[5] && !sceneVariable.PastInputs[5])
            {
                PlaySe1();
                sceneVariable.PastInputs[5] = true;
                sceneVariable.n = 3;
            }
        }
        else
        {
            AllFalse();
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