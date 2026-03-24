using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;  // シーン管理に必要な名前空間

public class SceneSwitch : MonoBehaviour
{
    public SceneVariable sceneVariable;
    void Start()
    {
        
    }
    void Update()
    {
        // エンターキーが押されたかをチェック
        if (Input.GetKeyDown(KeyCode.Return))
        {
            // 新しいシーンに切り替える（シーン名を変更してください）
            SceneManager.LoadScene("EggJumping");
        }
    }
}
