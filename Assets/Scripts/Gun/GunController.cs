
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

/// <summary>
/// 銃デバイスの入力を取得し、担当Playerへ通知する。
/// AimTrakとゲーム側の入力を仲介する。
/// </summary>
public class GunController : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private Player player1;
    [SerializeField] private Player player2;

    [Header("Gun Settings")]
    [SerializeField] private float sensitivity = 1.0f;
    [SerializeField] private Vector2 offset1 = Vector2.zero;
    [SerializeField] private Vector2 offset2 = Vector2.zero;

    private class GunDevice
    {
        public Joystick Device;
        public AxisControl X;
        public AxisControl Y;
        public ButtonControl Trigger;
    }

    private readonly List<GunDevice> guns = new List<GunDevice>();

    private void OnEnable()
    {
        InputSystem.onDeviceChange += OnDeviceChange;

        RefreshDevices();
    }

    private void Start()
    {
        // OnEnable時点で未登録だったデバイスを再確認する。
        RefreshDevices();
    }

    private void OnDisable()
    {
        InputSystem.onDeviceChange -= OnDeviceChange;
        guns.Clear();
    }

    private void Update()
    {
        UpdatePlayer(player1, 0, offset1);
        UpdatePlayer(player2, 1, offset2);
    }

    /// <summary>
    /// 接続デバイスの変更を検知する。
    /// </summary>
    private void OnDeviceChange(
        InputDevice device,
        InputDeviceChange change)
    {
        if (device is Joystick)
        {
            Debug.Log(
                $"GunController: Device Change - {device.name}, Change={change}");

            RefreshDevices();
        }
    }

    /// <summary>
    /// 接続されているAimTrakを取得する。
    /// </summary>
    private void RefreshDevices()
    {
        guns.Clear();

        Debug.Log(
            $"GunController: Joystick.all Count = {Joystick.all.Count}");

        foreach (Joystick joystick in Joystick.all)
        {
            Debug.Log(
                $"GunController: Found Joystick - " +
                $"Name={joystick.name}, Path={joystick.path}");

            // AimTrak以外のJoystickは対象外。
            if (!joystick.path.Contains(
                "ATRAK",
                StringComparison.OrdinalIgnoreCase))
            {
                Debug.Log(
                    $"GunController: ATRAK判定に失敗 - {joystick.path}");

                continue;
            }

            // 各入力Controlを取得する。
            AxisControl x =
                joystick.TryGetChildControl<AxisControl>("x");

            AxisControl y =
                joystick.TryGetChildControl<AxisControl>("y");

            ButtonControl trigger =
                joystick.TryGetChildControl<ButtonControl>("trigger");

            Debug.Log(
                $"GunController: Controls - " +
                $"X={x != null}, Y={y != null}, Trigger={trigger != null}");

            // 必要なControlが揃っていなければ対象外。
            if (x == null || y == null || trigger == null)
            {
                Debug.LogWarning(
                    $"GunController: 必要なControlを取得できません - " +
                    $"{joystick.path}");

                continue;
            }

            guns.Add(new GunDevice
            {
                Device = joystick,
                X = x,
                Y = y,
                Trigger = trigger
            });
        }

        // Path順に並べてPlayerとの対応を固定する。
        guns.Sort((a, b) =>
            string.Compare(
                a.Device.path,
                b.Device.path,
                StringComparison.OrdinalIgnoreCase));

        Debug.Log($"GunController: AimTrak Count = {guns.Count}");

        foreach (GunDevice gun in guns)
        {
            Debug.Log(
                $"GunController: AimTrak detected - " +
                $"ID={gun.Device.deviceId}, Path={gun.Device.path}");
        }
    }

    /// <summary>
    /// 指定した銃の入力を担当Playerへ通知する。
    /// </summary>
    private void UpdatePlayer(
        Player target,
        int deviceIndex,
        Vector2 offset)
    {
        if (target == null || deviceIndex >= guns.Count)
            return;

        GunDevice gun = guns[deviceIndex];

        if (!gun.Device.added)
            return;

        // -1～1の入力値を画面座標へ変換する。
        Vector2 rawPosition = new Vector2(
            Mathf.InverseLerp(-1f, 1f, gun.X.ReadValue())
                * Screen.width,

            Mathf.InverseLerp(-1f, 1f, gun.Y.ReadValue())
                * Screen.height
        );

        // 画面中央を基準に感度とオフセットを適用する。
        Vector2 screenCenter = new Vector2(
            Screen.width / 2f,
            Screen.height / 2f
        );

        Vector2 correctedPosition =
            (rawPosition - screenCenter) * sensitivity
            + screenCenter
            + offset;

        // 画面外への移動を防ぐ。
        correctedPosition.x = Mathf.Clamp(
            correctedPosition.x, 0, Screen.width);

        correctedPosition.y = Mathf.Clamp(
            correctedPosition.y, 0, Screen.height);

        // Playerへ照準位置を通知する。
        target.SetAimPosition(correctedPosition);

        // トリガーを押した瞬間に射撃する。
        if (gun.Trigger.wasPressedThisFrame)
        {
            target.Shoot();
        }
    }

    public void SetPlayer1(Player target)
    {
        player1 = target;
    }

    public void SetPlayer2(Player target)
    {
        player2 = target;
    }
}
