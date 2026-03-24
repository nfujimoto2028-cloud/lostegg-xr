using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FieldBgm : MonoBehaviour
{
    GameObject gameObject;
    GameVariable gameVariable;
    public SceneVariable sceneVariable;
    public int Pastn = 1;
    // Start is called before the first frame update
    void Start()
    {
        gameObject = GameObject.Find("GameVariable");
        gameVariable = gameObject.GetComponent<GameVariable>();

    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log(sceneVariable.n.ToString()+"/"+Pastn.ToString());
        if ((Pastn == 7 || Pastn == 9) && sceneVariable.n == 1){
            GetComponent<AudioSource>().Play();
        }
        if (sceneVariable.n == 2 || sceneVariable.n == 9){
            GetComponent<AudioSource>().Stop();
        }
        GetComponent<AudioSource>().volume = gameVariable.BgmVol / 90f;
        Pastn = sceneVariable.n;
    }
}
