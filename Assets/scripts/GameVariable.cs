using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameVariable : MonoBehaviour
{
    public int BgmVol = 10;
    public int SeVol = 10;
    public int eggcolor = 0;
    public Vector3 BasketPosition = new Vector3(0f,1f,0f);
    public Vector3 BasketAngle = new Vector3(0f,0f,0f);
    public Vector3 PanPosition = new Vector3(0f,1f,0.3f);
    public Vector3 PanAngle = new Vector3(0f,0f,0f);
    // Start is called before the first frame update
    void Start()
    {
        DontDestroyOnLoad (this);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
