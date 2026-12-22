
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

/// <summary>
/// 接続されているAimTrakを検出し、各デバイスの入力を管理する。
/// 現段階ではUnity Input System経由で取得できる軸とトリガーを確認する。
/// </summary>
public class AimTrakInputManager : MonoBehaviour
{
    [Header("Debug")]
    [SerializeField]
    private bool logInputChanges = true;

    [SerializeField]
    private float axisChangeThreshold = 0.01f;

    /// <summary>
    /// AimTrak一台分の入力状態。
    /// </summary>
    public class AimTrakInputState
    {
        public int DeviceId { get; internal set; }
        public string DevicePath { get; internal set; }

        // 現段階では照準座標とは断定せず、軸の値として扱う。
        public Vector2 Axes { get; internal set; }

        public bool TriggerPressed { get; internal set; }
        public bool IsConnected { get; internal set; }
    }

    private class DeviceEntry
    {
        public Joystick Device;
        public AxisControl XAxis;
        public AxisControl YAxis;
        public ButtonControl Trigger;

        public AimTrakInputState State;
    }

    private readonly List<DeviceEntry> devices = new();

    private readonly List<AimTrakInputState> states = new();

    /// <summary>
    /// 検出されたAimTrakの入力状態一覧。
    /// </summary>
    public IReadOnlyList<AimTrakInputState> Devices => states;

    private void OnEnable()
    {
        InputSystem.onDeviceChange += OnDeviceChange;

        RefreshDevices();
    }

    private void OnDisable()
    {
        InputSystem.onDeviceChange -= OnDeviceChange;
    }

    private void Update()
    {
        UpdateInputs();
    }

    /// <summary>
    /// デバイスの接続状態が変化したときに再検索する。
    /// </summary>
    private void OnDeviceChange(
        InputDevice device,
        InputDeviceChange change)
    {
        if (device is Joystick)
        {
            RefreshDevices();
        }
    }

    /// <summary>
    /// 接続されているAimTrakを検索する。
    /// </summary>
    private void RefreshDevices()
    {
        devices.Clear();
        states.Clear();

        var aimTraks = InputSystem.devices
            .OfType<Joystick>()
            .Where(device =>
                device.path.IndexOf(
                    "ATRAK",
                    StringComparison.OrdinalIgnoreCase
                ) >= 0
            )
            .OrderBy(device => device.path)
            .ToList();

        foreach (var joystick in aimTraks)
        {
            var xAxis = joystick.allControls
                .OfType<AxisControl>()
                .FirstOrDefault(control => control.name == "x");

            var yAxis = joystick.allControls
                .OfType<AxisControl>()
                .FirstOrDefault(control => control.name == "y");

            var trigger = joystick.allControls
                .OfType<ButtonControl>()
                .FirstOrDefault(control => control.name == "trigger");

            var state = new AimTrakInputState
            {
                DeviceId = joystick.deviceId,
                DevicePath = joystick.path,
                Axes = Vector2.zero,
                TriggerPressed = false,
                IsConnected = true
            };

            var entry = new DeviceEntry
            {
                Device = joystick,
                XAxis = xAxis,
                YAxis = yAxis,
                Trigger = trigger,
                State = state
            };

            devices.Add(entry);
            states.Add(state);

            Debug.Log(
                $"AimTrak detected: " +
                $"ID={joystick.deviceId}, " +
                $"Path={joystick.path}, " +
                $"X={(xAxis != null)}, " +
                $"Y={(yAxis != null)}, " +
                $"Trigger={(trigger != null)}"
            );
        }

        Debug.Log($"AimTrak Count: {devices.Count}");
    }

    /// <summary>
    /// 各AimTrakの入力値を更新する。
    /// </summary>
    private void UpdateInputs()
    {
        foreach (var entry in devices)
        {
            if (entry.Device == null || !entry.Device.added)
                continue;

            float x = entry.XAxis != null
                ? entry.XAxis.ReadValue()
                : 0f;

            float y = entry.YAxis != null
                ? entry.YAxis.ReadValue()
                : 0f;

            bool triggerPressed = entry.Trigger != null &&
                                  entry.Trigger.isPressed;

            Vector2 newAxes = new Vector2(x, y);

            bool axisChanged =
                Vector2.Distance(entry.State.Axes, newAxes)
                > axisChangeThreshold;

            bool triggerChanged =
                entry.State.TriggerPressed != triggerPressed;

            entry.State.Axes = newAxes;
            entry.State.TriggerPressed = triggerPressed;

            if (logInputChanges && (axisChanged || triggerChanged))
            {
                Debug.Log(
                    $"[AimTrak ID={entry.State.DeviceId}] " +
                    $"X={x:F3}, Y={y:F3}, " +
                    $"Trigger={triggerPressed}"
                );
            }
        }
    }

    /// <summary>
    /// 番号を指定してAimTrakの入力状態を取得する。
    /// indexは0始まり。
    /// </summary>
    public AimTrakInputState GetDeviceState(int index)
    {
        if (index < 0 || index >= states.Count)
            return null;

        return states[index];
    }
}
