using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TitleBgm : MonoBehaviour
{
    GameObject gameObject;
    GameVariable gameVariable;
    // Start is called before the first frame update
    void Start()
    {
        gameObject = GameObject.Find("GameVariable");
        gameVariable = gameObject.GetComponent<GameVariable>();
    }

    // Update is called once per frame
    void Update()
    {
        GetComponent<AudioSource>().volume = gameVariable.BgmVol / 90f;
    }
}
