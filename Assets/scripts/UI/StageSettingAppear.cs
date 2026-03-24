using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StageSettingAppear : MonoBehaviour
{
    public SceneVariable sceneVariable;
    GameObject gameObject;
    GameVariable gameVariable;
    GameObject[] Texts;
    public Transform Basket;
    public Transform Pan;
    public Transform egg;
    public TextMeshProUGUI RightHandMassage;
    private int num = -1;
    private int num2 = -1;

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
        Basket.position = gameVariable.BasketPosition;
        Basket.eulerAngles = gameVariable.BasketAngle;
        Pan.position = gameVariable.PanPosition;
        Pan.eulerAngles = gameVariable.PanAngle;
        egg.position = Basket.position + new Vector3(0.0f, 0.162f, 0.0f);
        RightHandMassage.text = "";
    }

    // Update is called once per frame
    void Update()
    {
        if (sceneVariable.n == 5)
        {
            if (num == 0)
            {
                Texts[0].SetActive(true);
                if ((sceneVariable.Inputs[0] && !sceneVariable.PastInputs[0]) || (sceneVariable.Inputs[1] && !sceneVariable.PastInputs[1]) ||
                (sceneVariable.Inputs[2] && !sceneVariable.PastInputs[2]) || (sceneVariable.Inputs[3] && !sceneVariable.PastInputs[3]))
                {
                    num2 += 1;
                    num2 %= 1;
                    PlaySe1();
                }
                if (num2 != -1)
                {
                    Texts[0].transform.GetChild(3).GetComponent<Image>().color = new Color(0f, 1f, 1f, 1f);
                }
                else
                {
                    Texts[0].transform.GetChild(3).GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                }
                if (sceneVariable.Inputs[4] && !sceneVariable.PastInputs[4] && num2 == 0)
                {
                    num += 1;
                    num2 = -1;
                    sceneVariable.PastInputs[4] = true;
                    Texts[0].SetActive(false);
                    PlaySe1();
                }

            }
            if (num == 1)
            {
                Basket.position = sceneVariable.leftHand.position + new Vector3(0.0f, -0.03f, 0.0f);
                Basket.eulerAngles = new Vector3(0.0f, sceneVariable.leftHand.eulerAngles.y + 90f, 0.0f);
                RightHandMassage.text = "Press A";
                if (sceneVariable.Inputs[4] && !sceneVariable.PastInputs[4])
                {
                    sceneVariable.PastInputs[4] = true;
                    gameVariable.BasketPosition = Basket.position;
                    gameVariable.BasketAngle = Basket.eulerAngles;
                    RightHandMassage.text = "";
                    num += 1;
                    PlaySe1();
                }

            }
            if (num == 2)
            {
                Texts[1].SetActive(true);
                if ((sceneVariable.Inputs[2] && !sceneVariable.PastInputs[2]) || (sceneVariable.Inputs[3] && !sceneVariable.PastInputs[3]))
                {
                    num2 += 1;
                    num2 %= 2;
                    PlaySe1();
                }
                Texts[1].transform.GetChild(3).GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                Texts[1].transform.GetChild(4).GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                if (num2 != -1)
                {
                    Texts[1].transform.GetChild(3 + num2).GetComponent<Image>().color = new Color(0f, 1f, 1f, 1f);
                }
                if (sceneVariable.Inputs[4] && !sceneVariable.PastInputs[4] && num2 != -1)
                {
                    PlaySe1();

                    Texts[1].SetActive(false);
                    sceneVariable.PastInputs[4] = true;
                    if (num2 == 0)
                    {
                        num += 1;
                        num2 = -1;
                    }
                    if (num2 == 1)
                    {
                        num -= 1;
                        num2 = -1;
                    }
                }

            }

            if (num == 3)
            {
                Texts[2].SetActive(true);
                if ((sceneVariable.Inputs[0] && !sceneVariable.PastInputs[0]) || (sceneVariable.Inputs[1] && !sceneVariable.PastInputs[1]) ||
                (sceneVariable.Inputs[2] && !sceneVariable.PastInputs[2]) || (sceneVariable.Inputs[3] && !sceneVariable.PastInputs[3]))
                {
                    num2 += 1;
                    num2 %= 1;
                    PlaySe1();
                }
                if (num2 != -1)
                {
                    Texts[2].transform.GetChild(3).GetComponent<Image>().color = new Color(0f, 1f, 1f, 1f);
                }
                else
                {
                    Texts[2].transform.GetChild(3).GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                }
                if (sceneVariable.Inputs[4] && !sceneVariable.PastInputs[4] && num2 == 0)
                {
                    PlaySe1();
                    num += 1;
                    num2 = -1;
                    Texts[2].SetActive(false);
                    sceneVariable.PastInputs[4] = true;
                }

            }
            if (num == 4)
            {
                Pan.position = sceneVariable.leftHand.position + new Vector3(0.0f, -0.03f, 0.0f);
                Pan.eulerAngles = new Vector3(0.0f, sceneVariable.leftHand.eulerAngles.y + 20, 0.0f);
                RightHandMassage.text = "Press A";
                if (sceneVariable.Inputs[4] && !sceneVariable.PastInputs[4])
                {
                    num += 1;
                    gameVariable.PanPosition = Pan.position;
                    gameVariable.PanAngle = Pan.eulerAngles;
                    RightHandMassage.text = "";
                    sceneVariable.PastInputs[4] = true;
                    PlaySe1();
                }

            }
            if (num == 5)
            {
                Texts[3].SetActive(true);
                if ((sceneVariable.Inputs[2] && !sceneVariable.PastInputs[2]) || (sceneVariable.Inputs[3] && !sceneVariable.PastInputs[3]))
                {
                    num2 += 1;
                    num2 %= 2;
                    PlaySe1();
                }
                Texts[3].transform.GetChild(3).GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                Texts[3].transform.GetChild(4).GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                if (num2 != -1)
                {
                    Texts[3].transform.GetChild(3 + num2).GetComponent<Image>().color = new Color(0f, 1f, 1f, 1f);
                }
                if (sceneVariable.Inputs[4] && !sceneVariable.PastInputs[4] && num2 != -1)
                {
                    sceneVariable.PastInputs[4] = true;
                    PlaySe1();

                    Texts[3].SetActive(false);
                    if (num2 == 0)
                    {
                        num += 1;
                        num2 = -1;
                    }
                    if (num2 == 1)
                    {
                        num -= 1;
                        num2 = -1;
                    }
                }

            }
            if (num == 6)
            {
                sceneVariable.n = 7;
            }

        }
        else
        {
            AllFalse();
            num = 0;
            num2 = -1;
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
