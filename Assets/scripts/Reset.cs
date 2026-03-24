using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Reset : MonoBehaviour
{
    public SceneVariable sceneVariable;
    public Transform egg;
    public Transform GoalTexts;
    GameObject[] GTexts;
    public HPcalculation HPcalculation;
    public Transform EggBasket;

    // Start is called before the first frame update
    void Start()
    {
        //HPcalculation = GameObject.Find("HPcalculation").GetComponent<HPcalculation>();
        //sceneVariable = GameObject.Find("SceneVariable").GetComponent<SceneVariable>();
        GTexts = new GameObject[GoalTexts.transform.childCount];
        for (int i = 0; i < GoalTexts.transform.childCount; i++)
        {
            GTexts[i] = transform.GetChild(i).gameObject; // GetChild()で子オブジェクトを取得
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (sceneVariable.n == 8)
        {
            PlaceReset();
            sceneVariable.n = 1;
        }
        if (sceneVariable.n == 9)
        {
            //AllReset();
            //sceneVariable.n = 1;
        }
        if (sceneVariable.n == 7)
        {
            AllReset();
            sceneVariable.n = 1;
        }
    }

    void PlaceReset()
    {
        egg.position = EggBasket.position + new Vector3(0.0f, 0.162f, 0.0f);
    }
    void AllReset()
    {
        egg.position = EggBasket.position + new Vector3(0.0f, 0.162f, 0.0f);
        egg.GetComponent<MeshRenderer>().enabled = true;
        HPcalculation.health = HPcalculation.healthMax;
        HPcalculation.timer = 0f;
    }
}
