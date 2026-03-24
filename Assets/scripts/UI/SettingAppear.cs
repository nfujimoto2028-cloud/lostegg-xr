using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingAppear : MonoBehaviour
{
    public SceneVariable sceneVariable;
    GameObject gameObject;
    GameVariable gameVariable;
    GameObject[] Texts;
    GameObject[] BgmChildren;
    GameObject[] SeChildren;
    GameObject[] ColorChildren;
    public int num = -1;
    public int colorchoose = 0;
    public MeshRenderer eggRenderer;
    public Material[] eggMaterials;
    public TextMeshProUGUI BgmVolText;
    public TextMeshProUGUI SeVolText;
    // Start is called before the first frame update
    void Start()
    {
        gameObject = GameObject.Find("GameVariable");
        gameVariable = gameObject.GetComponent<GameVariable>();
        Texts = new GameObject[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
        {
            Texts[i] = transform.GetChild(i).gameObject; // GetChild()で子オブジェクトを取得
            Texts[i].SetActive(false);
        }
        BgmChildren = new GameObject[Texts[2].transform.childCount];
        for (int i = 0; i < Texts[2].transform.childCount; i++)
        {
            BgmChildren[i] = Texts[2].transform.GetChild(i).gameObject; // GetChild()で子オブジェクトを取得
            BgmChildren[i].SetActive(false);
        }
        SeChildren = new GameObject[Texts[3].transform.childCount];
        for (int i = 0; i < Texts[3].transform.childCount; i++)
        {
            SeChildren[i] = Texts[3].transform.GetChild(i).gameObject; // GetChild()で子オブジェクトを取得
            SeChildren[i].SetActive(false);
        }
        ColorChildren = new GameObject[Texts[4].transform.childCount];
        for (int i = 0; i < Texts[4].transform.childCount; i++)
        {
            ColorChildren[i] = Texts[4].transform.GetChild(i).gameObject; // GetChild()で子オブジェクトを取得
            ColorChildren[i].SetActive(false);
        }
        eggRenderer.material = eggMaterials[gameVariable.eggcolor];
    }

    // Update is called once per frame
    void Update()
    {
        if (sceneVariable.n == 4)
        {
            AllTrue();
            if (num == 3)
            {
                Texts[5].GetComponent<Image>().color = new Color(0f, 1f, 1f, 1f);
                Texts[7].SetActive(false);
            }
            else if (num == -1)
            {
                Texts[7].SetActive(false);
                Texts[5].GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
            }
            else
            {
                Texts[7].SetActive(true);
                Texts[7].GetComponent<RectTransform>().anchoredPosition = new Vector3(-0.175f, 0.075f - 0.08f * num, 0f);
                Texts[5].GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
            }

            if (sceneVariable.Inputs[0] && !sceneVariable.PastInputs[0])
            {
                PlaySe1();
                if (num == -1)
                {
                    num = 1;
                }
                if (num == 0)
                {
                    num = 4;
                }
                num -= 1;
            }
            if (sceneVariable.Inputs[1] && !sceneVariable.PastInputs[1])
            {
                PlaySe1();
                num += 1;
                num %= 4;
            }
            if (sceneVariable.Inputs[2] && !sceneVariable.PastInputs[2])
            {
                PlaySe1();
                if (num == 0)
                {
                    gameVariable.BgmVol = Math.Min(gameVariable.BgmVol + 1, 10);
                }
                else if (num == 1)
                {
                    gameVariable.SeVol = Math.Min(gameVariable.SeVol + 1, 10);
                }
                else if (num == 2)
                {
                    colorchoose += 1;
                    colorchoose %= 6;
                }
            }
            if (sceneVariable.Inputs[3] && !sceneVariable.PastInputs[3])
            {
                PlaySe1();
                if (num == 0)
                {
                    gameVariable.BgmVol = Math.Max(gameVariable.BgmVol - 1, 0);
                }
                else if (num == 1)
                {
                    gameVariable.SeVol = Math.Max(gameVariable.SeVol - 1, 0);
                }
                else if (num == 2)
                {
                    if (colorchoose == 0)
                    {
                        colorchoose = 6;
                    }
                    colorchoose -= 1;
                }
            }

            if (sceneVariable.Inputs[4] && !sceneVariable.PastInputs[4])
            {
                PlaySe1();
                sceneVariable.PastInputs[4] = true;
                if (num == 2)
                {
                    gameVariable.eggcolor = colorchoose;
                }
                else if (num == 3)
                {
                    eggRenderer.material = eggMaterials[gameVariable.eggcolor];
                    sceneVariable.n = 3;
                }
            }
            if (sceneVariable.Inputs[5] && !sceneVariable.PastInputs[5])
            {
                PlaySe1();
                sceneVariable.PastInputs[5] = true;
                eggRenderer.material = eggMaterials[gameVariable.eggcolor];
                sceneVariable.n = 3;
            }

            for (int i = 0; i < 10; i++)
            {
                if (i < gameVariable.BgmVol)
                {
                    BgmChildren[i].GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                }
                else
                {
                    BgmChildren[i].GetComponent<Image>().color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
                }
                if (i < gameVariable.SeVol)
                {
                    SeChildren[i].GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                }
                else
                {
                    SeChildren[i].GetComponent<Image>().color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
                }
            }
            BgmVolText.text = gameVariable.BgmVol.ToString();
            SeVolText.text = gameVariable.SeVol.ToString();
            ColorChildren[0].GetComponent<RectTransform>().anchoredPosition = new Vector3(0.25f + 0.05f * colorchoose, 0f, 0f);
            ColorChildren[1].GetComponent<RectTransform>().anchoredPosition = new Vector3(0.25f + 0.05f * gameVariable.eggcolor, 0f, 0f);
            Texts[6].GetComponent<MeshRenderer>().material = eggMaterials[gameVariable.eggcolor];

        }
        else
        {
            AllFalse();
            num = -1;
        }
    }

    void AllFalse()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            Texts[i] = transform.GetChild(i).gameObject; // GetChild()で子オブジェクトを取得
            Texts[i].SetActive(false);
        }
        for (int i = 0; i < Texts[2].transform.childCount; i++)
        {
            BgmChildren[i] = Texts[2].transform.GetChild(i).gameObject; // GetChild()で子オブジェクトを取得
            BgmChildren[i].SetActive(false);
        }
        for (int i = 0; i < Texts[3].transform.childCount; i++)
        {
            SeChildren[i] = Texts[3].transform.GetChild(i).gameObject; // GetChild()で子オブジェクトを取得
            SeChildren[i].SetActive(false);
        }
        for (int i = 0; i < Texts[4].transform.childCount; i++)
        {
            ColorChildren[i] = Texts[4].transform.GetChild(i).gameObject; // GetChild()で子オブジェクトを取得
            ColorChildren[i].SetActive(false);
        }
    }

    void AllTrue()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            Texts[i] = transform.GetChild(i).gameObject; // GetChild()で子オブジェクトを取得
            Texts[i].SetActive(true);
        }
        for (int i = 0; i < Texts[2].transform.childCount; i++)
        {
            BgmChildren[i] = Texts[2].transform.GetChild(i).gameObject; // GetChild()で子オブジェクトを取得
            BgmChildren[i].SetActive(true);
        }
        for (int i = 0; i < Texts[3].transform.childCount; i++)
        {
            SeChildren[i] = Texts[3].transform.GetChild(i).gameObject; // GetChild()で子オブジェクトを取得
            SeChildren[i].SetActive(true);
        }
        for (int i = 0; i < Texts[4].transform.childCount; i++)
        {
            ColorChildren[i] = Texts[4].transform.GetChild(i).gameObject; // GetChild()で子オブジェクトを取得
            ColorChildren[i].SetActive(true);
        }
    }
    void PlaySe1()
    {
        GetComponent<AudioSource>().volume = gameVariable.SeVol / 10f;
        GetComponent<AudioSource>().Play();
    }
}
