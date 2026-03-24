using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameOverSe : MonoBehaviour
{
    // Start is called before the first frame update
    GameObject gameObject;
    GameVariable gameVariable;
    public SceneVariable sceneVariable;
    public int Pastn = 1;
    void Start()
    {
        gameObject = GameObject.Find("GameVariable");
        gameVariable = gameObject.GetComponent<GameVariable>();
    }

    // Update is called once per frame
    void Update()
    {
        if ((Pastn == 1 || Pastn == 3) && sceneVariable.n == 9)
        {
            GetComponent<AudioSource>().Play();
        }
        if (sceneVariable.n != 9)
        {
            GetComponent<AudioSource>().Stop();
        }
        GetComponent<AudioSource>().volume = gameVariable.SeVol / 90f;
        Pastn = sceneVariable.n;
    }
}
