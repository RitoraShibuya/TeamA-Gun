
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

/// <summary>
/// 接続されているAimTrak（Joystick）の入力状態を確認する。
/// 各デバイスの軸・ボタンの値を取得し、変化したときにログを出す。
/// </summary>
public class MouseDeviceChecker : MonoBehaviour
{
    private const float AxisChangeThreshold = 0.01f;

    private readonly Dictionary<string, float> previousValues = new();

    private void Start()
    {
        Debug.Log("===== AimTrak Device Check =====");

        foreach (var device in InputSystem.devices)
        {
            if (device is not Joystick joystick)
                continue;

            Debug.Log(
                $"Device: {joystick.displayName}, " +
                $"ID={joystick.deviceId}, " +
                $"Path={joystick.path}"
            );

            foreach (var control in joystick.allControls)
            {
                Debug.Log(
                    $"  Control: {control.name}, " +
                    $"Type={control.GetType().Name}"
                );
            }
        }

        Debug.Log("================================");
    }

    private void Update()
    {
        foreach (var device in InputSystem.devices)
        {
            if (device is not Joystick joystick)
                continue;

            foreach (var control in joystick.allControls)
            {
                float value;
                bool isAxis = false;

                if (control is AxisControl axis)
                {
                    value = axis.ReadValue();
                    isAxis = true;
                }
                else if (control is ButtonControl button)
                {
                    value = button.ReadValue();
                }
                else
                {
                    continue;
                }

                string key = $"{joystick.deviceId}_{control.name}";

                if (!previousValues.TryGetValue(key, out float previous))
                {
                    previousValues[key] = value;
                    continue;
                }

                float threshold = isAxis ? AxisChangeThreshold : 0.5f;

                if (Mathf.Abs(value - previous) > threshold)
                {
                    Debug.Log(
                        $"Device ID={joystick.deviceId} | " +
                        $"{control.name} = {value:F3}"
                    );

                    previousValues[key] = value;
                }
            }
        }
    }
}
