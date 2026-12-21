
using System;
using UnityEngine;

/// <summary>
/// すべての敵の共通処理を管理する基底クラス。
/// ステート管理、スポーン演出、攻撃チャージ、攻撃、死亡処理を管理する。
/// HP管理はHealthComponentに委譲する。
/// </summary>
[RequireComponent(typeof(HealthComponent))]
public abstract class EnemyBase : MonoBehaviour
{
    public enum EnemyState
    {
        Spawn,
        Idle,
        Attack,
        Dead
    }

    [Header("References")]
    [SerializeField]
    private HealthComponent healthComponent;

    [SerializeField]
    private Animator animator;

    [Header("Enemy Status")]
    [SerializeField, Min(0.01f)]
    private float spawnDuration = 1.0f;

    [SerializeField, Min(0.01f)]
    private float attackInterval = 3.0f;

    [SerializeField]
    private int killScore = 100;

    [Header("Attack Settings")]
    [SerializeField, Min(0)]
    private int attackDamage = 1;

    [SerializeField, Min(0.01f)]
    private float attackDuration = 1.0f;

    private HealthComponent targetHealth;

    private EnemyState currentState;
    private float stateTimer;

    private Vector3 initialScale;

    private bool isDead;

    // 攻撃予兆UIの参照
    private EnemyAttackUI attackUI;

    public event Action<EnemyBase> OnDied;

    public EnemyState CurrentState => currentState;
    public float AttackInterval => attackInterval;
    public int KillScore => killScore;

    protected virtual void Awake()
    {
        if (healthComponent == null)
        {
            healthComponent = GetComponent<HealthComponent>();
        }

        initialScale = transform.localScale;

        currentState = EnemyState.Spawn;
        stateTimer = 0f;
        isDead = false;

        transform.localScale = Vector3.zero;
    }

    protected virtual void OnEnable()
    {
        if (healthComponent != null)
        {
            healthComponent.OnDeath += HandleDeath;
        }
    }

    protected virtual void OnDisable()
    {
        if (healthComponent != null)
        {
            healthComponent.OnDeath -= HandleDeath;
        }
    }

    private void Update()
    {
        if (isDead)
        {
            return;
        }

        Tick(Time.deltaTime);
    }

    /// <summary>
    /// 攻撃対象のHealthComponentを受け取り、
    /// Enemyの行動対象を設定する。
    /// </summary>
    public void Initialize(HealthComponent target)
    {
        if (target == null)
        {
            Debug.LogError(
                $"{gameObject.name}: 攻撃対象のHealthComponentがありません。");
            return;
        }

        targetHealth = target;
    }

    /// <summary>
    /// 現在の状態に応じた時間経過処理。
    /// </summary>
    protected virtual void Tick(float deltaTime)
    {
        switch (currentState)
        {
            case EnemyState.Spawn:
                TickSpawn(deltaTime);
                break;

            case EnemyState.Idle:
                TickIdle(deltaTime);
                break;

            case EnemyState.Attack:
                TickAttack(deltaTime);
                break;

            case EnemyState.Dead:
                break;
        }
    }

    /// <summary>
    /// スポーン処理。
    /// 0からPrefab本来のScaleまで拡大する。
    /// </summary>
    private void TickSpawn(float deltaTime)
    {
        stateTimer += deltaTime;

        float progress = Mathf.Clamp01(
            stateTimer / spawnDuration
        );

        transform.localScale = initialScale * progress;

        if (progress >= 1.0f)
        {
            transform.localScale = initialScale;

            CreateAttackUI();
            SetAttackUIPosition();

            ChangeState(EnemyState.Idle);
        }
    }

    /// <summary>
    /// アイドル処理。
    /// 攻撃チャージを進行させ、UIに時間を通知する。
    /// </summary>
    private void TickIdle(float deltaTime)
    {
        stateTimer += deltaTime;

        if (attackUI != null)
        {
            attackUI.SetProgress(stateTimer, attackInterval);
        }

        if (stateTimer >= attackInterval)
        {
            ChangeState(EnemyState.Attack);
        }
    }

    /// <summary>
    /// 攻撃処理。
    /// 一定時間経過後にダメージを与え、Idleに戻る。
    /// </summary>
    private void TickAttack(float deltaTime)
    {
        stateTimer += deltaTime;

        if (stateTimer < attackDuration)
        {
            return;
        }

        ApplyAttackDamage();

        ChangeState(EnemyState.Idle);
    }

    /// <summary>
    /// 攻撃ダメージを対象に与える。
    /// </summary>
    private void ApplyAttackDamage()
    {
        if (targetHealth == null ||
            targetHealth.CurrentHealth <= 0)
        {
            Debug.LogWarning(
                $"{gameObject.name}: 攻撃対象が無効です。");
            return;
        }

        HitDamage hitDamage = new HitDamage
        {
            Damage = attackDamage,
            HitType = HitType.Normal,
            Attacker = gameObject,
            Owner = gameObject
        };

        targetHealth.TakeDamage(hitDamage);

        Debug.Log(
            $"{gameObject.name}: 攻撃対象に{attackDamage}ダメージ");
    }

    /// <summary>
    /// 状態を変更する。
    /// </summary>
    private void ChangeState(EnemyState nextState)
    {
        if (isDead)
        {
            return;
        }

        ExitState(currentState);

        currentState = nextState;
        stateTimer = 0f;

        EnterState(nextState);
    }

    /// <summary>
    /// 状態開始時の処理。
    /// </summary>
    private void EnterState(EnemyState state)
    {
        switch (state)
        {
            case EnemyState.Spawn:
                stateTimer = 0f;
                break;

            case EnemyState.Idle:
                stateTimer = 0f;

                if (attackUI != null)
                {
                    attackUI.SetPrepareProgress();
                }
                break;

            case EnemyState.Attack:
                stateTimer = 0f;

                if (animator != null)
                {
                    animator.SetTrigger("Attack");
                }

                if (attackUI != null)
                {
                    attackUI.SetAttackProgress();
                }
                break;

            case EnemyState.Dead:
                break;
        }
    }

    /// <summary>
    /// 状態終了時の処理。
    /// </summary>
    private void ExitState(EnemyState state)
    {
        // 現時点では特別な終了処理なし。
    }

    /// <summary>
    /// 攻撃予兆UIを生成する。
    /// </summary>
    private void CreateAttackUI()
    {
        if (UIManager.Instance == null)
        {
            Debug.LogError(
                $"{gameObject.name}: UIManagerが見つかりません。");
            return;
        }

        attackUI = UIManager.Instance.CreateEnemyAttackUI();

        if (attackUI == null)
        {
            Debug.LogError(
                $"{gameObject.name}: EnemyAttackUIの生成に失敗しました。");
        }
    }

    /// <summary>
    /// 攻撃予兆UIにEnemyの画面座標を渡す。
    /// Spawn終了時に一度だけ実行する。
    /// </summary>
    private void SetAttackUIPosition()
    {
        if (attackUI == null)
        {
            return;
        }

        Camera mainCamera = Camera.main;

        if (mainCamera == null)
        {
            Debug.LogWarning(
                $"{gameObject.name}: MainCameraが見つかりません。");
            return;
        }

        Vector3 screenPosition =
            mainCamera.WorldToScreenPoint(transform.position);

        attackUI.SetPosition(
            new Vector2(screenPosition.x, screenPosition.y)
        );
    }

    /// <summary>
    /// Enemy破棄時に攻撃予兆UIも破棄する。
    /// </summary>
    private void OnDestroy()
    {
        if (attackUI != null && UIManager.Instance != null)
        {
            UIManager.Instance.DestroyUI(attackUI.gameObject);
            attackUI = null;
        }
    }

    /// <summary>
    /// HealthComponentから死亡通知を受け取る。
    /// </summary>
    private void HandleDeath(HitDamage lastHit)
    {
        if (isDead)
        {
            return;
        }

        isDead = true;

        ExitState(currentState);
        currentState = EnemyState.Dead;

        stateTimer = 0f;

        if (animator != null)
        {
            animator.SetBool("IsDead", true);
        }
        else
        {
            Debug.LogWarning(
                $"{gameObject.name}: Animatorが設定されていません。");
        }

        if (lastHit.Owner != null)
        {
            ScoreInterface scoreInterface =
                lastHit.Owner.GetComponent<ScoreInterface>();

            if (scoreInterface != null)
            {
                scoreInterface.AddScore(killScore);
            }
        }

        OnDied?.Invoke(this);

        Destroy(gameObject, 2.0f);
    }
}
