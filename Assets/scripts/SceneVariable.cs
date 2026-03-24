using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

/// <summary>
/// 【ゲーム画面】
/// n=1:プレイ画面
/// n=2:ゴール画面
/// n=3:メニュー画面
/// n=4:設定
/// n=5:ステージ設定
/// n=7:リトライ
/// n=8:スタートから
/// n=9:ゲームオーバー
/// 
/// 【タイトル】
/// n=1,3:タイトル
/// n=2:クレジット
/// n=4:設定
/// </summary>

//配列:[上 下 右 左 A B R1 R2 X Y L1 L2]

public class SceneVariable : MonoBehaviour
{
    // Start is called before the first frame update
    public int n = 1;

    public Vector2 joystickInput;
    public bool[] Inputs = { false, false, false, false, false, false, false, false, false, false, false, false };
    public bool[] PastInputs = { false, false, false, false, false, false, false, false, false, false, false, false };
    public Transform CenterEye;
    public Transform rightHand;
    public Transform leftHand;
    void Start()
    {
        n = 1;
    }

    // Update is called once per frame
    void Update()
    {
        GetInput();
    }
    void GetInput()
    {
        Inputs.CopyTo(PastInputs, 0);
        // 左手のスティック入力を取得
        InputDevice leftController = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        InputDevice rightController = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
        if (leftController.isValid)
        {
            leftController.TryGetFeatureValue(CommonUsages.primary2DAxis, out joystickInput);
        }
        if (joystickInput.y > 0.8)
        {
            Inputs[0] = true;
        }
        else
        {
            Inputs[0] = false;
        }
        if (joystickInput.y < -0.8)
        {
            Inputs[1] = true;
        }
        else
        {
            Inputs[1] = false;
        }
        if (joystickInput.x > 0.8)
        {
            Inputs[2] = true;
        }
        else
        {
            Inputs[2] = false;
        }
        if (joystickInput.x < -0.8)
        {
            Inputs[3] = true;
        }
        else
        {
            Inputs[3] = false;
        }
        if (rightController.TryGetFeatureValue(CommonUsages.primaryButton, out bool AisPressed) && AisPressed)
        {
            if (!Inputs[4])  // ボタンが押されるたびに1回だけ処理
            {
                Inputs[4] = true;
            }
        }
        else
        {
            Inputs[4] = false; // ボタンが離されたら再度押されたときに処理
        }
        if (rightController.TryGetFeatureValue(CommonUsages.secondaryButton, out bool BisPressed) && BisPressed)
        {
            if (!Inputs[5])  // ボタンが押されるたびに1回だけ処理
            {
                Inputs[5] = true;
            }
        }
        else
        {
            Inputs[5] = false; // ボタンが離されたら再度押されたときに処理
        }
        if (rightController.TryGetFeatureValue(CommonUsages.triggerButton, out bool R1isPressed) && R1isPressed)
        {
            if (!Inputs[6])  // ボタンが押されるたびに1回だけ処理
            {
                Inputs[6] = true;
            }
        }
        else
        {
            Inputs[6] = false; // ボタンが離されたら再度押されたときに処理
        }
        if (rightController.TryGetFeatureValue(CommonUsages.gripButton, out bool R2isPressed) && R2isPressed)
        {
            if (!Inputs[7])  // ボタンが押されるたびに1回だけ処理
            {
                Inputs[7] = true;
            }
        }
        else
        {
            Inputs[7] = false; // ボタンが離されたら再度押されたときに処理
        }

        if (leftController.TryGetFeatureValue(CommonUsages.primaryButton, out bool XisPressed) && XisPressed)
        {
            if (!Inputs[8])  // ボタンが押されるたびに1回だけ処理
            {
                Inputs[8] = true;
            }
        }
        else
        {
            Inputs[8] = false; // ボタンが離されたら再度押されたときに処理
        }
        if (leftController.TryGetFeatureValue(CommonUsages.secondaryButton, out bool YisPressed) && YisPressed)
        {
            if (!Inputs[9])  // ボタンが押されるたびに1回だけ処理
            {
                Inputs[9] = true;
            }
        }
        else
        {
            Inputs[9] = false; // ボタンが離されたら再度押されたときに処理
        }
        if (leftController.TryGetFeatureValue(CommonUsages.triggerButton, out bool L1isPressed) && L1isPressed)
        {
            if (!Inputs[10])  // ボタンが押されるたびに1回だけ処理
            {
                Inputs[10] = true;
            }
        }
        else
        {
            Inputs[10] = false; // ボタンが離されたら再度押されたときに処理
        }
        if (leftController.TryGetFeatureValue(CommonUsages.gripButton, out bool L2isPressed) && L2isPressed)
        {
            if (!Inputs[11])  // ボタンが押されるたびに1回だけ処理
            {
                Inputs[11] = true;
            }
        }
        else
        {
            Inputs[11] = false; // ボタンが離されたら再度押されたときに処理
        }
    }
}
