
using UnityEngine;

/// <summary>
/// 銃デバイスの入力を取得し、担当Playerへ通知する。
/// </summary>
public class GunController : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private Player player;

    [Header("Gun Settings")]
    [SerializeField] private float sensitivity = 1.0f;
    [SerializeField] private Vector2 offset = Vector2.zero;

    private GunInputActions inputActions;

    private void Awake()
    {
        inputActions = new GunInputActions();
    }

    private void OnEnable()
    {
        inputActions.Gun.Enable();
    }

    private void OnDisable()
    {
        inputActions.Gun.Disable();
    }

    private void OnDestroy()
    {
        inputActions?.Dispose();
    }

    private void Update()
    {
        if (player == null)
            return;

        UpdateAimPosition();
        CheckShootInput();
    }

    /// <summary>
    /// 照準位置を取得してPlayerへ通知する。
    /// </summary>
    private void UpdateAimPosition()
    {
        Vector2 rawPosition =
            inputActions.Gun.AimPosition.ReadValue<Vector2>();

        // 画面中央を基準に感度を適用
        Vector2 screenCenter = new Vector2(
            Screen.width / 2f,
            Screen.height / 2f
        );

        Vector2 correctedPosition =
            (rawPosition - screenCenter) * sensitivity
            + screenCenter
            + offset;

        // 画面範囲内に補正
        correctedPosition.x = Mathf.Clamp(
            correctedPosition.x, 0, Screen.width
        );

        correctedPosition.y = Mathf.Clamp(
            correctedPosition.y, 0, Screen.height
        );

        player.SetAimPosition(correctedPosition);
    }

    /// <summary>
    /// 射撃入力を検知してPlayerへ通知する。
    /// </summary>
    private void CheckShootInput()
    {
        if (inputActions.Gun.Shoot.WasPressedThisFrame())
        {
            player.Shoot();
        }
    }

    /// <summary>
    /// 担当Playerを設定する。
    /// </summary>
    public void SetPlayer(Player target)
    {
        player = target;
    }
}
