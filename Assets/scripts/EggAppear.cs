using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EggAppear : MonoBehaviour
{
    public SceneVariable sceneVariable;
    private MeshRenderer renderer;
    // Start is called before the first frame update
    void Start()
    {
        sceneVariable = GameObject.Find("SceneVariable").GetComponent<SceneVariable>();
        renderer = GetComponent<MeshRenderer>();
        renderer.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (sceneVariable.n == 2)
        {
            renderer.enabled = true;
        }
        else
        {
            renderer.enabled = false;
        }
    }
}
