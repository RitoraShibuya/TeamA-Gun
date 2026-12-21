using UnityEngine;

/// <summary>
/// プレイヤーのゲーム処理を管理する。
/// GunControllerから入力を受け取り、照準・射撃・命中判定を行う。
/// PlayerUIの生成はUIManagerに依頼する。
/// ScoreInterfaceを実装し、撃破スコアを受け取る。
/// </summary>
public class Player : MonoBehaviour, ScoreInterface
{
    [Header("Player Settings")]
    [SerializeField]
    private int playerId;

    [Header("References")]
    [SerializeField]
    private Camera targetCamera;

    [Header("Shooting Settings")]
    [Tooltip("1発あたりの基本ダメージ")]
    [SerializeField, Min(0)]
    private int damage = 1;

    [SerializeField]
    private float maxShootDistance = 1000f;

    [SerializeField]
    private LayerMask hitLayers = ~0;

    // PlayerUI
    private PlayerUI playerUI;

    // 照準位置（Screen座標）
    private Vector2 aimPosition;

    // スコア
    private int score;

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

        if (playerUI != null)
        {
            UpdateScoreUI();
            playerUI.UpdateCrosshair(aimPosition);
        }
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

        if (playerUI != null)
        {
            playerUI.UpdateCrosshair(aimPosition);
        }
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

        RaycastHit2D hit = Physics2D.GetRayIntersection(
            ray,
            maxShootDistance,
            hitLayers
        );

        if (hit.collider == null)
        {
            return;
        }

        ProcessHit(hit);
    }

    /// <summary>
    /// 命中したオブジェクトのタグを判定する。
    /// </summary>
    private void ProcessHit(RaycastHit2D hit)
    {
        GameObject hitObject = hit.collider.gameObject;

        if (hitObject.CompareTag("WeakPoint"))
        {
            ApplyDamage(hit, HitType.WeakPoint);
            return;
        }

        if (hitObject.CompareTag("Enemy"))
        {
            ApplyDamage(hit, HitType.Normal);
            return;
        }

        Debug.Log($"Player: {hitObject.name} に命中しました。");
    }

    /// <summary>
    /// 命中対象にダメージを与える。
    /// </summary>
    private void ApplyDamage(RaycastHit2D hit, HitType hitType)
    {
        HealthComponent targetHealth =
            hit.collider.GetComponentInParent<HealthComponent>();

        if (targetHealth == null)
        {
            Debug.LogWarning(
                $"Player: {hit.collider.name} にHealthComponentがありません。"
            );
            return;
        }

        HitDamage hitDamage = new HitDamage
        {
            Damage = damage,
            HitType = hitType,
            Attacker = gameObject,
            Owner = gameObject
        };

        targetHealth.TakeDamage(hitDamage);

        Debug.Log(
            $"Player {playerId}: {hit.collider.name} に命中。HitType: {hitType}"
        );
    }

    /// <summary>
    /// ScoreInterface。
    /// 外部から撃破スコアを加算する。
    /// </summary>
    public void AddScore(int addScore)
    {
        score += addScore;

        UpdateScoreUI();
    }

    /// <summary>
    /// PlayerUIのスコア表示を更新する。
    /// </summary>
    private void UpdateScoreUI()
    {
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