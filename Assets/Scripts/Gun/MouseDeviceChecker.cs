
using UnityEngine;
using UnityEngine.InputSystem;

public class MouseDeviceChecker : MonoBehaviour
{
    private void Start()
    {
        Debug.Log("===== Input Device Check =====");

        foreach (var device in InputSystem.devices)
        {
            Debug.Log(
                $"Name={device.displayName}, " +
                $"Type={device.GetType().Name}, " +
                $"ID={device.deviceId}, " +
                $"Path={device.path}"
            );
        }

        Debug.Log("==============================");
    }

    private void Update()
    {
        foreach (var device in InputSystem.devices)
        {
            // Mouseとして認識されるデバイスを確認
            if (device is Mouse mouse)
            {
                Debug.Log(
                    $"Mouse ID={mouse.deviceId}, " +
                    $"Position={mouse.position.ReadValue()}"
                );
            }
        }
    }
}
