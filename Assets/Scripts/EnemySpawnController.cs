using System;
using UnityEngine;

/// <summary>
/// 敵の生成タイミング・頻度とPhase進行を制御する。
/// 敵の実体生成・登録・管理はCharacterManagerに委譲する。
/// </summary>
public class EnemySpawnController : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private CharacterManager characterManager;

    private ResourceManager.PhaseData currentPhase;
    private int currentEnemyIndex;
    private float spawnTimer;
    private int spawnedCount;
    private int defeatedCount;
    private bool isRunning;

    /// <summary>
    /// Phaseクリア時に通知する。引数はクリアしたPhase番号。
    /// </summary>
    public event Action<int> OnPhaseCleared;

    private void Update()
    {
        if (!isRunning || currentPhase == null ||
            currentPhase.Enemies == null || currentPhase.Enemies.Count == 0)
        {
            return;
        }

        if (spawnedCount >= currentPhase.ClearRequiredCount)
        {
            return;
        }

        spawnTimer -= Time.deltaTime;

        if (spawnTimer > 0f)
        {
            return;
        }

        SpawnCurrentGroup();

        if (spawnedCount >= currentPhase.ClearRequiredCount)
        {
            return;
        }

        currentEnemyIndex++;

        if (currentEnemyIndex >= currentPhase.Enemies.Count)
        {
            currentEnemyIndex = 0;
        }

        spawnTimer =
            currentPhase.Enemies[currentEnemyIndex].SpawnInterval;
    }

    private void OnDisable()
    {
        StopSpawn();
    }

    /// <summary>
    /// 指定Phaseの敵生成スケジュールを開始する。
    /// </summary>
    public void StartSpawn(int phaseNum)
    {
        if (isRunning)
        {
            Debug.LogWarning("EnemySpawnControllerはすでに稼働しています。");
            return;
        }

        if (characterManager == null)
        {
            Debug.LogError("EnemySpawnController: CharacterManagerが設定されていません。");
            return;
        }

        if (ResourceManager.Instance == null ||
            !ResourceManager.Instance.IsLoaded)
        {
            Debug.LogError("EnemySpawnController: ResourceManagerが利用できません。");
            return;
        }

        ResourceManager.PhaseData targetPhase =
            ResourceManager.Instance.GetPhaseData(phaseNum);

        if (targetPhase == null ||
            targetPhase.Enemies == null ||
            targetPhase.Enemies.Count == 0)
        {
            Debug.LogError(
                $"EnemySpawnController: Phase {phaseNum} の敵生成データがありません。");
            return;
        }

        currentPhase = targetPhase;
        currentEnemyIndex = 0;
        spawnTimer = 0f;
        spawnedCount = 0;
        defeatedCount = 0;

        characterManager.OnEnemyDied += HandleEnemyDied;
        isRunning = true;
    }

    /// <summary>
    /// 新しい敵の生成スケジュールを停止する。
    /// 生成済みEnemyの破棄・管理には関与しない。
    /// </summary>
    public void StopSpawn()
    {
        isRunning = false;

        if (characterManager != null)
        {
            characterManager.OnEnemyDied -= HandleEnemyDied;
        }
    }

    /// <summary>
    /// 現在のPhaseEnemy設定をCharacterManagerへ渡して生成を依頼する。
    /// </summary>
    private void SpawnCurrentGroup()
    {
        ResourceManager.PhaseEnemyData phaseEnemy =
            currentPhase.Enemies[currentEnemyIndex];

        int remainingCount =
            currentPhase.ClearRequiredCount - spawnedCount;

        int requestedCount = Mathf.Min(
            phaseEnemy.SpawnCount,
            remainingCount);

        int actualSpawnCount = characterManager.SpawnEnemies(
            phaseEnemy.EnemyID,
            requestedCount);

        spawnedCount += actualSpawnCount;

        if (actualSpawnCount < requestedCount)
        {
            Debug.LogWarning(
                $"EnemySpawnController: {phaseEnemy.EnemyID} の生成数が不足しました。"
                + $" 要求={requestedCount}, 成功={actualSpawnCount}");
        }
    }

    /// <summary>
    /// CharacterManagerからEnemy死亡通知を受け取る。
    /// </summary>
    private void HandleEnemyDied(EnemyBase enemy)
    {
        if (!isRunning || currentPhase == null)
        {
            return;
        }

        defeatedCount++;

        if (defeatedCount >= currentPhase.ClearRequiredCount)
        {
            HandlePhaseCleared();
        }
    }

    private void HandlePhaseCleared()
    {
        int clearedPhaseNum = currentPhase.PhaseNum;

        StopSpawn();
        OnPhaseCleared?.Invoke(clearedPhaseNum);
    }
}
