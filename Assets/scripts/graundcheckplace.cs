using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class graundcheckplace : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {

    }
    // 追従させたいオブジェクト
    public Transform targetObject;

    // 位置調整のオフセット（必要に応じて調整）
    public Vector3 offset;

    void Update()
    {
        // 対象オブジェクトの位置の真下に配置
        if (targetObject != null)
        {
            // targetObjectの位置のY座標を保ちつつ、X、Z座標を合わせる
            Vector3 targetPosition = new Vector3(targetObject.position.x, targetObject.position.y, targetObject.position.z);

            // オフセットがあれば適用
            transform.position = targetPosition + offset;
        }
    }
}

