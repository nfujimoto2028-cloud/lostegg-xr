using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HPcalculation : MonoBehaviour
{

    public SceneVariable sceneVariable;
    public float health;
    public float healthMax = 100f;
    public TextMeshProUGUI healthText;
    public float timer;
    public TextMeshProUGUI timeTextMin;
    public TextMeshProUGUI timeTextDecSec;
    public TextMeshProUGUI timeTextSec;
    public Transform GoalPan;
    public Transform Egg;
    public Transform Goalarrow;
    public Transform Eggarrow;
    private RectTransform healthbar;
    GameObject[] Texts;

    // Start is called before the first frame update
    void Start()
    {
        health = healthMax;
        timer = 0f;
        healthText.text = Mathf.Round(health).ToString();
        //sceneVariable = GameObject.Find("SceneVariable").GetComponent<SceneVariable>();
        Texts = new GameObject[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
        {
            Texts[i] = transform.GetChild(i).gameObject; // GetChild()で子オブジェクトを取得
            //Debug.Log($"検索方法１： {i} 番目の子供は {Texts[i].name} です");
            Texts[i].SetActive(true);
        }
        healthbar = Texts[1].GetComponent<RectTransform>();
    }

    // Update is called once per frame
    void Update()
    {
        if (sceneVariable.n == 1 || sceneVariable.n == 3)
        {
            AllTrue();
            healthText.text = Mathf.Floor(health).ToString(); //healthTextの文字をhealth:healthの値にする
            healthbar.localScale = new Vector3(health / healthMax, 1f, 1f);
            healthbar.anchoredPosition = new Vector3(-0.205f + 0.075f * health / healthMax, 0.18f, 0f);

            timer += Time.deltaTime;
            timeTextMin.text = Mathf.Floor(timer / 60).ToString();
            timeTextDecSec.text = (Mathf.Floor(timer / 10) % 6).ToString();
            timeTextSec.text = (Mathf.Floor(timer) % 10).ToString();
            Goalarrow.LookAt(GoalPan);
            Eggarrow.LookAt(Egg);

            if (health < 0)
            {
                sceneVariable.n = 9;
            }

            if (timer > 10)
            {
                Texts[12].SetActive(false);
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
}
