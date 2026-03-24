using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class BouncingBallController : MonoBehaviour
{
    public float moveSpeed = 1f; // ボールの移動速度
    public float jumpForce = 20f; // ボールが跳ね返る力
    private Rigidbody rb;

    void Start()
    {
        // Rigidbodyコンポーネントを取得
        rb = GetComponent<Rigidbody>();

        // ボールに跳ね返りを与えるため、物理マテリアルを設定
        // ここではボールが跳ねるようにBounciness（反発係数）を設定
        PhysicMaterial material = new PhysicMaterial();
        material.bounciness = 1f; // 高い反発を設定（0が反発なし、1が完全に跳ね返る）
        material.dynamicFriction = 0f;  // 摩擦をゼロにして、跳ね返りが自然になるように調整
        material.staticFriction = 0f;   // 静的摩擦をゼロに
        GetComponent<Collider>().material = material;
    }

    void Update()
    {
        // キーボードの矢印キーの入力を取得
        float horizontal = Input.GetAxisRaw("Horizontal"); // 左右の矢印キー
        float vertical = Input.GetAxisRaw("Vertical");     // 上下の矢印キー

        // 入力方向にベクトルを設定
        Vector3 moveDirection = new Vector3(horizontal, 0f, vertical);

        // 入力がある場合、ボールに力を加える
        if (moveDirection != Vector3.zero)
        {
            // 矢印キーの方向に力を加える
            rb.AddForce(moveDirection.normalized * moveSpeed, ForceMode.VelocityChange);
        }

        // ボールが地面にいる時にジャンプ（跳ね返り）を加える
        if (IsGrounded() && Input.GetKeyDown(KeyCode.Space))
        {
            // ジャンプ力を加える
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    // ボールが地面に接触しているかどうかを判定するメソッド
    bool IsGrounded()
    {
        // ボールの下にRayを飛ばして、地面との接触を確認
        return Physics.Raycast(transform.position, Vector3.down, 0.1f);
    }
}
