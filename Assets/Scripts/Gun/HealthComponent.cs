
using System;
using UnityEngine;

/// <summary>
/// 攻撃の命中箇所を表す列挙型。
/// </summary>
public enum HitType
{
    Normal,
    WeakPoint
}

/// <summary>
/// ダメージ情報を保持する構造体。
/// </summary>
[Serializable]
public struct HitDamage
{
    public int Damage;
    public HitType HitType;
    public GameObject Attacker;
    public GameObject Owner;
}

/// <summary>
/// HP管理を担当するコンポーネント。
/// </summary>
public class HealthComponent : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 100;

    [Header("Damage Settings")]
    [SerializeField] private float weakPointMultiplier = 2.0f;

    private int currentHealth;
    private bool isDead;

    /// <summary>
    /// 最大HP。
    /// </summary>
    public int MaxHealth => maxHealth;

    /// <summary>
    /// 現在HP。
    /// </summary>
    public int CurrentHealth => currentHealth;

    /// <summary>
    /// 死亡状態。
    /// </summary>
    public bool IsDead => isDead;

    /// <summary>
    /// 死亡時に最後のダメージ情報を通知する。
    /// </summary>
    public event Action<HitDamage> OnDeath;

    private void Awake()
    {
        currentHealth = maxHealth;
        isDead = false;
    }

    /// <summary>
    /// ダメージを受ける。
    /// </summary>
    public void TakeDamage(HitDamage hitDamage)
    {
        if (isDead)
        {
            return;
        }

        float multiplier = hitDamage.HitType == HitType.WeakPoint
            ? weakPointMultiplier
            : 1.0f;

        int finalDamage = Mathf.RoundToInt(
            hitDamage.Damage * multiplier
        );

        currentHealth = Mathf.Max(0, currentHealth - finalDamage);

        // 死亡判定
        if (currentHealth <= 0)
        {
            isDead = true;
            OnDeath?.Invoke(hitDamage);
        }
    }
}
