
using UnityEngine;

/// <summary>
/// プレイヤーのゲーム処理を管理する。
/// GunControllerから入力を受け取り、照準・射撃・命中判定を行う。
/// PlayerUIの生成はUIManagerに依頼する。
/// </summary>
public class Player : MonoBehaviour
{
    [Header("Player Settings")]
    [SerializeField] private int playerId;

    [Header("References")]
    [SerializeField] private Camera targetCamera;

    [Header("Shooting Settings")]
    [SerializeField] private float maxShootDistance = 1000f;
    [SerializeField] private LayerMask hitLayers = ~0;

    [Header("Score Settings")]
    [SerializeField] private int normalHitScore = 100;
    [SerializeField] private int weakPointHitScore = 200;

    // PlayerUI
    private PlayerUI playerUI;

    // 照準位置（Screen座標）
    private Vector2 aimPosition;

    // スコア
    private int score;

    // 最後に命中したオブジェクト
    private GameObject lastHitObject;

    public int PlayerId => playerId;
    public int Score => score;
    public Vector2 AimPosition => aimPosition;

    private void Awake()
    {
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }
    }

    private void Start()
    {
        CreatePlayerUI();
        UpdateScoreUI();
    }

    private void OnDestroy()
    {
        if (playerUI != null && UIManager.Instance != null)
        {
            UIManager.Instance.DestroyUI(playerUI.gameObject);
            playerUI = null;
        }
    }

    /// <summary>
    /// UIManagerにPlayerUIの生成を依頼する。
    /// </summary>
    private void CreatePlayerUI()
    {
        if (UIManager.Instance == null)
        {
            Debug.LogError("Player: UIManagerが存在しません。");
            return;
        }

        playerUI = UIManager.Instance.CreatePlayerUI(playerId);

        if (playerUI == null)
        {
            Debug.LogError("Player: PlayerUIの生成に失敗しました。");
        }
    }

    /// <summary>
    /// GunControllerから照準位置を受け取る。
    /// Screen座標で統一する。
    /// </summary>
    public void SetAimPosition(Vector2 position)
    {
        aimPosition = position;
    }

    /// <summary>
    /// GunControllerから射撃通知を受け取る。
    /// </summary>
    public void Shoot()
    {
        if (targetCamera == null)
        {
            Debug.LogWarning("Player: Cameraが設定されていません。");
            return;
        }

        Ray ray = targetCamera.ScreenPointToRay(aimPosition);

        if (!Physics.Raycast(
            ray,
            out RaycastHit hit,
            maxShootDistance,
            hitLayers))
        {
            lastHitObject = null;
            return;
        }

        lastHitObject = hit.collider.gameObject;

        ProcessHit(hit);
    }

    /// <summary>
    /// 命中したオブジェクトのタグを判定する。
    /// </summary>
    private void ProcessHit(RaycastHit hit)
    {
        GameObject hitObject = hit.collider.gameObject;

        if (hitObject.CompareTag("WeakPoint"))
        {
            ApplyHit(hit, HitType.WeakPoint);
            return;
        }

        if (hitObject.CompareTag("Enemy"))
        {
            ApplyHit(hit, HitType.Normal);
            return;
        }

        Debug.Log($"Player: {hitObject.name} に命中しました。");
    }

    /// <summary>
    /// 命中対象にダメージを与える。
    /// </summary>
    private void ApplyHit(RaycastHit hit, HitType hitType)
    {
        HealthInterface health =
            hit.collider.GetComponentInParent<HealthInterface>();

        if (health != null)
        {
            health.TakeDamage(1, hitType);
        }

        AddScore(hitType);

        Debug.Log(
            $"Player {playerId}: {hit.collider.name} に命中。HitType: {hitType}"
        );
    }

    /// <summary>
    /// スコアを加算する。
    /// </summary>
    private void AddScore(HitType hitType)
    {
        int addScore = hitType == HitType.WeakPoint
            ? weakPointHitScore
            : normalHitScore;

        score += addScore;

        UpdateScoreUI();
    }

    /// <summary>
    /// PlayerUIのスコア表示を更新する。
    /// </summary>
    private void UpdateScoreUI()
    {
        if (playerUI != null)
        {
            playerUI.UpdateScore(score);
        }
    }

    /// <summary>
    /// スコアをリセットする。
    /// </summary>
    public void ResetScore()
    {
        score = 0;
        UpdateScoreUI();
    }
}
