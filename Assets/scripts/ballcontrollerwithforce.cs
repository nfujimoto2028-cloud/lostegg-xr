using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class ballcontrollerwithforce : MonoBehaviour
{
    //システム
    public SceneVariable sceneVariable;
    private MeshRenderer renderer;

    //UI関連
    public HPcalculation HPcalculation;
    private const float interval = 0.1f;
    private float timer = 0;
    private bool timeron = false;

    //物理演算関連
    // Rigidbodyコンポーネントへの参照
    private Rigidbody rb;
    // 移動速度
    public float moveSpeed = 5f;
    public float jumpForce = 10f;         // ジャンプ力
    public float GroundedPower = 2f;
    public Transform groundCheck;         // 地面判定のための空のオブジェクト
    public LayerMask groundLayer;         // 地面のレイヤー
    private bool isGrounded;
    GameObject gameObject;
    GameVariable gameVariable;
    public GameObject FriedEgg;
    private bool Egged = false;

    public AudioClip JumpSe;
    public AudioClip MoveSe;
    public AudioClip CollisionSe;
    AudioSource audioSource;
    public AudioSource MoveAudioSource;
    public AudioSource CollisionAudioSource;
    private float Audiotimer = 0.0f;

    // 初期化
    void Start()
    {
        // Rigidbodyコンポーネントを取得
        rb = GetComponent<Rigidbody>();
        renderer = GetComponent<MeshRenderer>();
        gameObject = GameObject.Find("GameVariable");
        gameVariable = gameObject.GetComponent<GameVariable>();
        audioSource = GetComponent<AudioSource>();
    }

    // 更新処理
    void Update()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, 0.03f, groundLayer);      // 入力による移動

        if (sceneVariable.n == 1)
        {
            renderer.enabled = true;
            Egged = false;
            MoveEgg();
            if (sceneVariable.Inputs[8] && !sceneVariable.PastInputs[8])
            {
                sceneVariable.PastInputs[8] = true;
                sceneVariable.n = 3;
                PlaySe1();
            }
        }
        else if (sceneVariable.n == 2)
        {
            renderer.enabled = false;
        }
        else if (sceneVariable.n == 9)
        {
            renderer.enabled = false;
            if (Egged == false)
            {
                Instantiate(FriedEgg, transform.position, Quaternion.identity);
                Egged = true;
            }
        }

        if (sceneVariable.n != 1)
        {
            PlayMove(0.0f);
        }

        if (timeron)
        {
            timer += Time.deltaTime;
            if (timer > interval)
            {
                timeron = false;
                timer = 0;
            }
        }




    }
    void OnCollisionEnter(Collision collisionInfo)
    {
        Vector3 velocity = collisionInfo.relativeVelocity;
        //Debug.Log(collisionInfo.relativeVelocity);
        if (velocity.y > 0.5 && timeron == false)
        {
            HPcalculation.health -= velocity.y * velocity.y;
            HPcalculation.health += 0.5f;
            PlayCollision(velocity.y);
            timeron = true;
        }
    }

    void MoveEgg()
    {
        float thete = sceneVariable.CenterEye.eulerAngles.y * MathF.PI / 180;
        Vector3 moveDirection = new Vector3(sceneVariable.joystickInput.x * MathF.Cos(thete) + sceneVariable.joystickInput.y * MathF.Sin(thete), 0f, sceneVariable.joystickInput.y * MathF.Cos(thete) - sceneVariable.joystickInput.x * MathF.Sin(thete));
        if (isGrounded)
        {
            moveDirection *= GroundedPower;
        }
        // ボールを移動
        rb.AddForce(moveDirection * moveSpeed);

        if (isGrounded && sceneVariable.Inputs[4] && !sceneVariable.PastInputs[4])
        {
            sceneVariable.PastInputs[4] = true;
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            PlayJump();
        }
        if (isGrounded)
        {
            PlayMove(rb.velocity.magnitude);
        }
        else
        {
            PlayMove(0.0f);
        }
    }
    void PlaySe1()
    {
        audioSource.volume = gameVariable.SeVol / 10f;
        audioSource.Play();
    }
    void PlayJump()
    {
        audioSource.volume = gameVariable.SeVol / 10f;
        audioSource.PlayOneShot(JumpSe);
    }
    void PlayCollision(float x)
    {
        CollisionAudioSource.volume = gameVariable.SeVol * x / 40f;
        CollisionAudioSource.PlayOneShot(CollisionSe);
        //Debug.Log(x);
    }
    void PlayMove(float x)
    {
        MoveAudioSource.volume = gameVariable.SeVol * x / 50f;

    }
}


