using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GoalAppear : MonoBehaviour
{
    GameObject gameObject;
    GameVariable gameVariable;
    public SceneVariable sceneVariable;
    public HPcalculation HPcalculation;
    public float timer = 0;
    private bool timeron = false;
    public GameObject[] Texts;

    public TextMeshProUGUI TimeText;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI evaluationText;

    private bool isfast = false;
    private bool isgreat = false;
    private bool isfinished = false;
    private string[] evaluations = { "B", "A", "S" };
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
        if (sceneVariable.n == 2)
        {
            timeron = true;
            if (isfinished == false)
            {
                TimeText.text = HPcalculation.timeTextMin.text + ":" + HPcalculation.timeTextDecSec.text + HPcalculation.timeTextSec.text;
                healthText.text = Mathf.Floor(100f * HPcalculation.health / HPcalculation.healthMax).ToString() + "%";
                isfast = HPcalculation.timer < 60;
                isgreat = HPcalculation.health / HPcalculation.healthMax > 0.5;
                int i = 0;
                if (isfast)
                {
                    i++;
                }
                if (isgreat)
                {
                    i++;
                }
                evaluationText.text = evaluations[i];
                isfinished = true;
            }
        }
        else
        {
            timeron = false;
            isfinished = false;
            num = -1;
        }

        Timer();

        if (timer == 0)
        {
            AllFalse();
        }
        if (timer > 0)
        {
            for (int i = 0; i < 7; i++)
            {
                Texts[i].SetActive(true);
            }
        }
        if (timer > 0.5)
        {
            Texts[7].SetActive(true);
        }
        if (timer > 1)
        {
            Texts[8].SetActive(true);
        }
        if (timer > 1.5)
        {
            if (isfast)
            {
                Texts[9].SetActive(true);
            }
        }
        if (timer > 2)
        {
            if (isgreat)
            {
                Texts[10].SetActive(true);
            }
        }
        if (timer > 2.5)
        {
            Texts[11].SetActive(true);
        }
        if (timer > 3)
        {
            Texts[12].SetActive(true);
            Texts[13].SetActive(true);
            for (int i = 12; i < 14; i++)
            {
                Texts[i].GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
            }
            if (num != -1)
            {
                Texts[num + 12].GetComponent<Image>().color = new Color(0f, 1f, 1f, 1f);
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

    void AllFalse()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            Texts[i].SetActive(false);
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
    void PlaySe1()
    {
        GetComponent<AudioSource>().volume = gameVariable.SeVol / 10f;
        GetComponent<AudioSource>().Play();
    }
}
