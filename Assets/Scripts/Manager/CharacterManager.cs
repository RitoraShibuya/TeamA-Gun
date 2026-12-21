
using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Enemyの生成・管理を担当するクラス。
/// Playerの共通HealthComponentをEnemyに渡す。
/// </summary>
public class CharacterManager : MonoBehaviour
{
    [Serializable]
    private class EnemyPrefabEntry
    {
        [Tooltip("PhaseDataで使用するEnemyID")]
        public string EnemyID;

        [Tooltip("対応するEnemyのPrefab")]
        public EnemyBase EnemyPrefab;
    }

    [Header("Player Health")]
    [Tooltip("全Enemyが攻撃する共通のPlayer HealthComponent")]
    [SerializeField]
    private HealthComponent playerHealth;

    [Header("Enemy Prefabs")]
    [SerializeField]
    private EnemyPrefabEntry[] enemyPrefabs;

    [Header("Enemy Spawn Points")]
    [SerializeField]
    private Transform[] spawnPoints;

    private readonly List<EnemyBase> activeEnemies =
        new List<EnemyBase>();

    /// <summary>
    /// Enemyが死亡したときに通知する。
    /// </summary>
    public event Action<EnemyBase> OnEnemyDied;



    private void Start()
    {
        if (UIManager.Instance == null)
        {
            Debug.LogError(
                "CharacterManager: UIManagerが見つかりません。");
            return;
        }

        UIManager.Instance.CreateEnemyUI();
    }

    /// <summary>
    /// 指定EnemyIDのPrefabを、指定数だけ生成する。
    /// 成功した生成数を返す。
    /// </summary>
    public int SpawnEnemies(string enemyID, int count)
    {
        if (count <= 0)
        {
            return 0;
        }

        if (playerHealth == null)
        {
            Debug.LogError(
                "CharacterManager: Player Healthが設定されていません。");
            return 0;
        }

        EnemyBase prefab = GetEnemyPrefab(enemyID);

        if (prefab == null)
        {
            Debug.LogError(
                $"CharacterManager: EnemyID {enemyID} のPrefabが見つかりません。");
            return 0;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError(
                "CharacterManager: SpawnPointが設定されていません。");
            return 0;
        }

        List<Transform> availablePoints =
            new List<Transform>(spawnPoints);

        int successCount = 0;

        for (int i = 0; i < count; i++)
        {
            availablePoints.RemoveAll(point => point == null);

            if (availablePoints.Count == 0)
            {
                availablePoints.AddRange(spawnPoints);
                availablePoints.RemoveAll(point => point == null);
            }

            if (availablePoints.Count == 0)
            {
                Debug.LogError(
                    "CharacterManager: 有効なSpawnPointがありません。");
                break;
            }

            int randomIndex =
                UnityEngine.Random.Range(0, availablePoints.Count);

            Transform spawnPoint = availablePoints[randomIndex];
            availablePoints.RemoveAt(randomIndex);

            EnemyBase enemy = Instantiate(
                prefab,
                spawnPoint.position,
                spawnPoint.rotation
            );

            if (enemy == null)
            {
                continue;
            }

            enemy.OnDied += HandleEnemyDied;
            activeEnemies.Add(enemy);

            // 共通のPlayer HealthComponentをEnemyに渡す。
            enemy.Initialize(playerHealth);

            successCount++;
        }

        return successCount;
    }

    /// <summary>
    /// Enemyの死亡通知を受け取り、管理リストから除外する。
    /// </summary>
    private void HandleEnemyDied(EnemyBase enemy)
    {
        if (enemy == null)
        {
            return;
        }

        enemy.OnDied -= HandleEnemyDied;
        activeEnemies.Remove(enemy);

        OnEnemyDied?.Invoke(enemy);
    }

    /// <summary>
    /// EnemyIDに対応するPrefabを取得する。
    /// </summary>
    private EnemyBase GetEnemyPrefab(string enemyID)
    {
        if (enemyPrefabs == null)
        {
            return null;
        }

        foreach (EnemyPrefabEntry entry in enemyPrefabs)
        {
            if (entry != null &&
                entry.EnemyID == enemyID)
            {
                return entry.EnemyPrefab;
            }
        }

        return null;
    }

    /// <summary>
    /// 破棄時にEnemyとのイベント購読を解除する。
    /// </summary>
    private void OnDestroy()
    {
        foreach (EnemyBase enemy in activeEnemies)
        {
            if (enemy != null)
            {
                enemy.OnDied -= HandleEnemyDied;
            }
        }

        activeEnemies.Clear();
    }
}
