
using System;
using UnityEngine;

/// <summary>
/// すべての敵の共通処理を管理する基底クラス。
/// ステータス、攻撃頻度、死亡処理を管理する。
/// HP管理はHealthComponentに委譲する。
/// </summary>
[RequireComponent(typeof(HealthComponent))]
public abstract class EnemyBase : MonoBehaviour
{
    [Header("Enemy Status")]
    [SerializeField, Min(0.01f)]
    private float attackInterval = 1.0f;

    [SerializeField]
    private int killScore = 100;

    [SerializeField, Min(0.0f)]
    private float moveSpeed = 1.0f;

    private HealthComponent healthComponent;

    // 次の攻撃までの残り時間
    private float attackTimer;

    // 死亡済みかどうか
    private bool isDead;

    /// <summary>
    /// 敵の死亡時に通知するイベント。
    /// </summary>
    public event Action<EnemyBase> OnDied;

    public float AttackInterval => attackInterval;
    public int KillScore => killScore;
    public float MoveSpeed => moveSpeed;

    protected virtual void Awake()
    {
        healthComponent = GetComponent<HealthComponent>();

        // 初回Tickで攻撃できるようにする
        attackTimer = 0.0f;
        isDead = false;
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
    /// 敵の時間経過に応じた処理。
    /// </summary>
    /// <param name="deltaTime">前フレームからの経過時間</param>
    protected virtual void Tick(float deltaTime)
    {
        attackTimer -= deltaTime;

        if (attackTimer <= 0.0f)
        {
            Attack();

            // 次の攻撃までの時間をリセット
            attackTimer = attackInterval;
        }
    }

    /// <summary>
    /// 敵の攻撃処理。
    /// 敵ごとの攻撃内容は派生クラスで実装する。
    /// </summary>
    protected virtual void Attack()
    {
    }

    /// <summary>
    /// HealthComponentから死亡通知を受け取る。
    /// </summary>
    /// <param name="lastHit">最後に受けたダメージ情報</param>
    private void HandleDeath(HitDamage lastHit)
    {
        if (isDead)
        {
            return;
        }

        isDead = true;

        // 最後にダメージを与えたプレイヤーへスコアを加算
        if (lastHit.Owner != null)
        {
            ScoreInterface scoreInterface =
                lastHit.Owner.GetComponent<ScoreInterface>();

            if (scoreInterface != null)
            {
                scoreInterface.AddScore(killScore);
            }
        }

        // Spawnerなどへ死亡を通知
        OnDied?.Invoke(this);

        // 一定時間後にオブジェクトを破棄
        Destroy(gameObject, 2.0f);
    }
}
