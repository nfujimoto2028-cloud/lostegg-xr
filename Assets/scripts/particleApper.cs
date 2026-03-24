using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class particleApper : MonoBehaviour
{
    public SceneVariable sceneVariable;
    public ParticleSystem particleSystem;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (sceneVariable.n == 2)
        {
            if (!particleSystem.isPlaying)
            {
                particleSystem.Play();
            }
        }
        else
        {
            if (particleSystem.isPlaying)
            {
                particleSystem.Stop();
            }
        }
    }
}
