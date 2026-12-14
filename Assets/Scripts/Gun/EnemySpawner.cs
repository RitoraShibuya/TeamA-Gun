
using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 敵の生成とPhase進行を管理する。
/// PhaseデータはResourceManagerから取得する。
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    // =========================================================
    // Enemy Prefab Settings
    // =========================================================

    /// <summary>
    /// EnemyIDと敵Prefabの対応設定。
    /// Inspectorから設定する。
    /// </summary>
    [Serializable]
    private class EnemyPrefabEntry
    {
        public string EnemyID;
        public EnemyBase EnemyPrefab;
    }

    // =========================================================
    // Inspector Settings
    // =========================================================

    [Header("Enemy Prefabs")]
    [SerializeField]
    private EnemyPrefabEntry[] enemyPrefabs;

    [Header("Spawn Points")]
    [SerializeField]
    private Transform[] spawnPoints;

    // =========================================================
    // Runtime Data
    // =========================================================

    // 現在実行中のPhase
    private ResourceManager.PhaseData currentPhase;

    // 現在生成対象となっているPhaseEnemyの番号
    private int currentEnemyIndex;

    // 次の生成までの残り時間
    private float spawnTimer;

    // 現在のPhaseで生成した敵の数
    private int spawnedCount;

    // 現在のPhaseで撃破された敵の数
    private int defeatedCount;

    // Spawnerが稼働中かどうか
    private bool isRunning;

    // 生成済みで、まだ死亡通知を受け取っていない敵
    private readonly List<EnemyBase> activeEnemies =
        new List<EnemyBase>();

    // =========================================================
    // Events
    // =========================================================

    /// <summary>
    /// Phaseクリア時に通知する。
    /// 引数はクリアしたPhase番号。
    /// </summary>
    public event Action<int> OnPhaseCleared;

    // =========================================================
    // Unity Lifecycle
    // =========================================================

    private void Update()
    {
        if (!isRunning)
        {
            return;
        }

        if (currentPhase == null || currentPhase.Enemies.Count == 0)
        {
            return;
        }

        // 生成上限に達している場合は生成しない
        if (spawnedCount >= currentPhase.ClearRequiredCount)
        {
            return;
        }

        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0.0f)
        {
            SpawnEnemies();

            // 生成上限に達した場合はタイマー更新不要
            if (spawnedCount >= currentPhase.ClearRequiredCount)
            {
                return;
            }

            // 次の生成対象へ進む
            currentEnemyIndex++;

            // 最後まで進んだら先頭に戻る
            if (currentEnemyIndex >= currentPhase.Enemies.Count)
            {
                currentEnemyIndex = 0;
            }

            // 次に生成する敵のSpawnIntervalを設定
            spawnTimer =
                currentPhase.Enemies[currentEnemyIndex].SpawnInterval;
        }
    }

    private void OnDisable()
    {
        UnsubscribeAllEnemies();
        isRunning = false;
    }

    // =========================================================
    // Public Methods
    // =========================================================

    /// <summary>
    /// 指定されたPhaseの敵生成を開始する。
    /// PhaseデータはResourceManagerから取得する。
    /// </summary>
    /// <param name="phaseNum">開始するPhase番号</param>
    public void StartSpawner(int phaseNum)
    {
        if (isRunning)
        {
            Debug.LogWarning("EnemySpawnerはすでに稼働しています。");
            return;
        }

        // ResourceManagerの存在確認
        if (ResourceManager.Instance == null)
        {
            Debug.LogError("ResourceManagerが存在しません。");
            return;
        }

        // リソース読み込み完了確認
        if (!ResourceManager.Instance.IsLoaded)
        {
            Debug.LogError(
                "ResourceManagerのリソース読み込みが完了していません。"
            );
            return;
        }

        // ResourceManagerからPhaseデータを取得
        ResourceManager.PhaseData targetPhase =
            ResourceManager.Instance.GetPhaseData(phaseNum);

        if (targetPhase == null)
        {
            Debug.LogError(
                $"Phase {phaseNum} のデータが見つかりません。"
            );
            return;
        }

        if (targetPhase.Enemies == null ||
            targetPhase.Enemies.Count == 0)
        {
            Debug.LogError(
                $"Phase {phaseNum} に敵生成データがありません。"
            );
            return;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("SpawnPointが設定されていません。");
            return;
        }

        currentPhase = targetPhase;
        currentEnemyIndex = 0;
        spawnTimer = 0.0f;
        spawnedCount = 0;
        defeatedCount = 0;

        isRunning = true;
    }

    /// <summary>
    /// 敵の生成を停止する。
    /// すでに生成された敵は破棄しない。
    /// </summary>
    public void StopSpawner()
    {
        isRunning = false;
        UnsubscribeAllEnemies();
    }

    // =========================================================
    // Enemy Spawning
    // =========================================================

    /// <summary>
    /// 現在のPhaseEnemy設定に従って敵を生成する。
    /// Phaseの生成上限を超えないように制御する。
    /// </summary>
    private void SpawnEnemies()
    {
        ResourceManager.PhaseEnemyData phaseEnemy =
            currentPhase.Enemies[currentEnemyIndex];

        EnemyBase enemyPrefab = GetEnemyPrefab(phaseEnemy.EnemyID);

        if (enemyPrefab == null)
        {
            Debug.LogError(
                $"EnemyID {phaseEnemy.EnemyID} のPrefabが見つかりません。"
            );
            return;
        }

        // 残り生成可能数
        int remainingCount =
            currentPhase.ClearRequiredCount - spawnedCount;

        // 生成上限を超えないように生成数を調整
        int spawnCount = Mathf.Min(
            phaseEnemy.SpawnCount,
            remainingCount
        );

        // 同一生成グループ内で使用するSpawnPoint候補
        List<Transform> availablePoints =
            new List<Transform>(spawnPoints);

        for (int i = 0; i < spawnCount; i++)
        {
            // 全地点を一度使い切ったら再利用可能にする
            if (availablePoints.Count == 0)
            {
                availablePoints.AddRange(spawnPoints);
            }

            int randomIndex = UnityEngine.Random.Range(
                0,
                availablePoints.Count
            );

            Transform spawnPoint = availablePoints[randomIndex];

            // 今回の生成グループ内では同じ地点を再利用しない
            availablePoints.RemoveAt(randomIndex);

            GameObject enemyObject = Instantiate(
                enemyPrefab.gameObject,
                spawnPoint.position,
                spawnPoint.rotation
            );

            EnemyBase enemy = enemyObject.GetComponent<EnemyBase>();

            if (enemy == null)
            {
                Debug.LogError(
                    $"生成した敵にEnemyBaseがありません: {enemyObject.name}"
                );

                Destroy(enemyObject);
                continue;
            }

            enemy.OnDied += HandleEnemyDied;
            activeEnemies.Add(enemy);

            // 生成成功時のみカウント
            spawnedCount++;
        }
    }

    /// <summary>
    /// EnemyIDから対応するPrefabを取得する。
    /// </summary>
    private EnemyBase GetEnemyPrefab(string enemyID)
    {
        foreach (EnemyPrefabEntry entry in enemyPrefabs)
        {
            if (entry.EnemyID == enemyID)
            {
                return entry.EnemyPrefab;
            }
        }

        return null;
    }

    // =========================================================
    // Enemy Death
    // =========================================================

    /// <summary>
    /// 敵の死亡イベントを受け取る。
    /// </summary>
    private void HandleEnemyDied(EnemyBase enemy)
    {
        if (enemy != null)
        {
            enemy.OnDied -= HandleEnemyDied;
        }

        activeEnemies.Remove(enemy);

        if (!isRunning)
        {
            return;
        }

        defeatedCount++;

        if (defeatedCount >= currentPhase.ClearRequiredCount)
        {
            HandlePhaseCleared();
        }
    }

    /// <summary>
    /// Phaseクリア処理。
    /// </summary>
    private void HandlePhaseCleared()
    {
        int clearedPhaseNum = currentPhase.PhaseNum;

        StopSpawner();

        OnPhaseCleared?.Invoke(clearedPhaseNum);
    }

    /// <summary>
    /// 生成済み敵の死亡イベント購読を解除する。
    /// </summary>
    private void UnsubscribeAllEnemies()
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
