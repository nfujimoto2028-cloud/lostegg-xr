using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoalChecker : MonoBehaviour
{
    public SceneVariable sceneVariable;

    private bool isGoal = false;
    private bool PastisGoal = false;
    public Transform groundCheck;         // 地面判定のための空のオブジェクト
    public LayerMask GoalLayer;
    // Start is called before the first frame update
    void Start()
    {
        //sceneVariable = GameObject.Find("SceneVariable").GetComponent<SceneVariable>();
    }

    // Update is called once per frame
    void Update()
    {
        PastisGoal = isGoal;
        isGoal = Physics.CheckSphere(groundCheck.position, 0.03f, GoalLayer);
        if (isGoal && !PastisGoal)
        {
            sceneVariable.n = 2;
        }
    }
}
