using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Player用の攻撃対象オブジェクトとEnemyの生成・管理を担当する。
/// Playerクラスには依存せず、攻撃対象はGameObjectとして扱う。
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

    [Header("Player Attack Targets")]
    [Tooltip("P1～P4に対応する攻撃対象GameObject。テスト時は必要な枠だけ設定する。")]
    [SerializeField]
    private GameObject[] attackTargets;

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

    /// <summary>
    /// 登録されている有効な攻撃対象からランダムに1つ選択する。
    /// </summary>
    public GameObject GetRandomAttackTarget()
    {
        List<GameObject> availableTargets = new List<GameObject>();

        if (attackTargets == null)
        {
            return null;
        }

        foreach (GameObject target in attackTargets)
        {
            if (target == null || !target.activeInHierarchy)
            {
                continue;
            }

            HealthComponent health =
                target.GetComponent<HealthComponent>();

            if (health == null || health.CurrentHealth <= 0)
            {
                continue;
            }

            availableTargets.Add(target);
        }

        if (availableTargets.Count == 0)
        {
            return null;
        }

        int index = UnityEngine.Random.Range(0, availableTargets.Count);
        return availableTargets[index];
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

        EnemyBase prefab = GetEnemyPrefab(enemyID);

        if (prefab == null)
        {
            Debug.LogError(
                $"CharacterManager: EnemyID {enemyID} のPrefabが見つかりません。");
            return 0;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("CharacterManager: SpawnPointが設定されていません。");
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
                Debug.LogError("CharacterManager: 有効なSpawnPointがありません。");
                break;
            }

            int randomIndex =
                UnityEngine.Random.Range(0, availablePoints.Count);

            Transform spawnPoint = availablePoints[randomIndex];
            availablePoints.RemoveAt(randomIndex);

            EnemyBase enemy = Instantiate(
                prefab,
                spawnPoint.position,
                spawnPoint.rotation);

            if (enemy == null)
            {
                continue;
            }

            enemy.OnDied += HandleEnemyDied;
            activeEnemies.Add(enemy);

            enemy.Initialize(this);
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
