using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// すべての敵の共通処理を管理する基底クラス。
/// ステータス、移動、攻撃頻度、アニメーション、死亡処理を管理する。
/// HP管理はHealthComponentに委譲する。
/// </summary>


//[RequireComponent(typeof(HealthComponent))]
public abstract class EnemyBaseOld : MonoBehaviour
{
    /*
    [Header("References")]
    [SerializeField]
    private HealthComponent healthComponent;

    [SerializeField]
    private NavMeshAgent navMeshAgent;

    [SerializeField]
    private Animator animator;

    [Header("Enemy Status")]
    [SerializeField, Min(0.01f)]
    private float attackInterval = 1.0f;

    [SerializeField]
    private int killScore = 100;

    [SerializeField, Min(0.0f)]
    private float moveSpeed = 1.0f;

    [Header("Attack Settings")]
    [Tooltip("Playerに与えるダメージ")]
    [SerializeField, Min(0)]
    private int attackDamage = 1;

    [Tooltip("移動完了後、攻撃アニメーション開始からダメージ発生までの時間")]
    [SerializeField, Min(0.0f)]
    private float attackDelay = 0.5f;

    [Tooltip("攻撃対象を取得できなかった場合の再試行間隔")]
    [SerializeField, Min(0.01f)]
    private float targetRetryInterval = 0.5f;

    private CharacterManager characterManager;
    private GameObject targetObject;

    private float attackTimer;
    private bool isDead;
    private bool isMoving;
    private bool isAttacking;
    private Coroutine attackCoroutine;

    public event Action<EnemyBase> OnDied;

    public float AttackInterval => attackInterval;
    public int KillScore => killScore;
    public float MoveSpeed => moveSpeed;

    protected virtual void Awake()
    {
        if (healthComponent == null)
        {
            healthComponent = GetComponent<HealthComponent>();
        }

        if (navMeshAgent == null)
        {
            navMeshAgent = GetComponent<NavMeshAgent>();
        }

        attackTimer = 0f;
        isDead = false;
        isMoving = false;
        isAttacking = false;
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
    /// CharacterManagerから初期化情報を受け取り、行動を開始する。
    /// </summary>
    public void Initialize(CharacterManager manager)
    {
        if (manager == null)
        {
            Debug.LogError($"{gameObject.name}: CharacterManagerが設定されていません。");
            return;
        }

        if (navMeshAgent == null)
        {
            Debug.LogError($"{gameObject.name}: NavMeshAgentが設定されていません。");
            return;
        }

        if (!navMeshAgent.isOnNavMesh)
        {
            Debug.LogError($"{gameObject.name}: NavMesh上に配置されていません。");
            return;
        }

        characterManager = manager;
        navMeshAgent.speed = moveSpeed;
        navMeshAgent.isStopped = true;

        attackTimer = 0f;
    }

    /// <summary>
    /// 移動・攻撃の時間経過処理。
    /// 攻撃可能になったら対象を選び、その対象まで移動する。
    /// </summary>
    protected virtual void Tick(float deltaTime)
    {
        if (isMoving)
        {
            if (!IsTargetValid())
            {
                CancelApproach();
                return;
            }

            CheckMoveComplete();
            return;
        }

        if (isAttacking)
        {
            return;
        }

        attackTimer -= deltaTime;

        if (attackTimer <= 0f)
        {
            BeginAttackApproach();
        }
    }

    /// <summary>
    /// 攻撃対象をランダムに選択し、そのGameObjectの位置へ移動する。
    /// </summary>
    private void BeginAttackApproach()
    {
        if (characterManager == null)
        {
            Debug.LogError($"{gameObject.name}: CharacterManagerがありません。");
            attackTimer = targetRetryInterval;
            return;
        }

        targetObject = characterManager.GetRandomAttackTarget();

        if (!IsTargetValid())
        {
            targetObject = null;
            attackTimer = targetRetryInterval;
            return;
        }

        if (navMeshAgent == null || !navMeshAgent.isOnNavMesh)
        {
            Debug.LogError($"{gameObject.name}: NavMeshAgentがNavMesh上にありません。");
            targetObject = null;
            attackTimer = targetRetryInterval;
            return;
        }

        navMeshAgent.speed = moveSpeed;
        navMeshAgent.isStopped = false;

        bool destinationAccepted =
            navMeshAgent.SetDestination(targetObject.transform.position);

        if (!destinationAccepted)
        {
            targetObject = null;
            navMeshAgent.isStopped = true;
            attackTimer = targetRetryInterval;
            return;
        }

        isMoving = true;
    }

    /// <summary>
    /// 現在の攻撃対象が有効か確認する。
    /// </summary>
    private bool IsTargetValid()
    {
        if (targetObject == null || !targetObject.activeInHierarchy)
        {
            return false;
        }

        HealthComponent targetHealth =
            targetObject.GetComponent<HealthComponent>();

        return targetHealth != null && targetHealth.CurrentHealth > 0;
    }

    /// <summary>
    /// 対象が無効になった場合、移動を中断して再選択可能にする。
    /// </summary>
    private void CancelApproach()
    {
        if (navMeshAgent != null && navMeshAgent.isOnNavMesh)
        {
            navMeshAgent.isStopped = true;
            navMeshAgent.ResetPath();
        }

        isMoving = false;
        targetObject = null;
        attackTimer = targetRetryInterval;
    }

    /// <summary>
    /// NavMeshAgentの到着判定。
    /// </summary>
    private void CheckMoveComplete()
    {
        if (navMeshAgent == null || !navMeshAgent.isOnNavMesh)
        {
            return;
        }

        if (navMeshAgent.pathPending)
        {
            return;
        }

        if (navMeshAgent.pathStatus != NavMeshPathStatus.PathComplete)
        {
            return;
        }

        if (navMeshAgent.remainingDistance >
            navMeshAgent.stoppingDistance)
        {
            return;
        }

        MoveComplete();
    }

    /// <summary>
    /// 移動完了後、攻撃を開始できる状態にする。
    /// </summary>
    private void MoveComplete()
    {
        navMeshAgent.isStopped = true;
        isMoving = false;

        Attack();
    }

    /// <summary>
    /// 攻撃アニメーションを開始する。
    /// </summary>
    protected virtual void Attack()
    {
        if (isAttacking || isDead || !IsTargetValid())
        {
            CancelApproach();
            return;
        }

        Debug.Log($"{gameObject.name}: 攻撃開始 対象={targetObject.name}");

        isAttacking = true;

        if (animator != null)
        {
            animator.SetTrigger("Attack");
        }

        attackCoroutine = StartCoroutine(AttackSequence());

        navMeshAgent.isStopped = true;
        navMeshAgent.velocity = Vector3.zero;
    }

    /// <summary>
    /// 攻撃アニメーションに合わせて遅延後にダメージを与える。
    /// </summary>
    private IEnumerator AttackSequence()
    {
        yield return new WaitForSeconds(attackDelay);

        if (isDead)
        {
            yield break;
        }

        if (IsTargetValid())
        {
            HealthComponent targetHealth =
                targetObject.GetComponent<HealthComponent>();

            HitDamage hitDamage = new HitDamage
            {
                Damage = attackDamage,
                HitType = HitType.Normal,
                Attacker = gameObject,
                Owner = gameObject
            };

            targetHealth.TakeDamage(hitDamage);

            Debug.Log(
                $"{gameObject.name}: {targetObject.name} に{attackDamage}ダメージ");
        }
        else
        {
            Debug.Log($"{gameObject.name}: 攻撃対象が無効になったため空振り");
        }

        targetObject = null;
        attackTimer = attackInterval;
        isAttacking = false;
        attackCoroutine = null;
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

        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
        }

        isMoving = false;
        isAttacking = false;
        targetObject = null;

        if (navMeshAgent != null && navMeshAgent.isOnNavMesh)
        {
            navMeshAgent.isStopped = true;
            navMeshAgent.velocity = Vector3.zero;
            navMeshAgent.ResetPath();
        }

        if (animator != null)
        {
            animator.SetBool("IsDead", true);
        }
        else
        {
            Debug.LogWarning(
                $"{gameObject.name}: Animatorが設定されていないため、死亡アニメーションを再生できません。");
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
    */
}

