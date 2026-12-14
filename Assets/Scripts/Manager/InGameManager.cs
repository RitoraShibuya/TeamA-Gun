
using System.Collections;
using UnityEngine;

/// <summary>
/// ゲーム中のPhase進行を管理する。
/// Phase開始・終了演出のUI生成と待機時間を制御し、
/// EnemySpawnerにPhase開始を指示する。
/// </summary>
public class InGameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private EnemySpawner enemySpawner;

    [Header("Delay Settings")]
    [Tooltip("シーン開始直後のFade演出待機時間")]
    [SerializeField, Min(0f)]
    private float gameStartDelay = 1.0f;

    [Tooltip("Phase開始演出の待機時間")]
    [SerializeField, Min(0f)]
    private float phaseStartDelay = 2.0f;

    [Tooltip("Phase終了演出の待機時間")]
    [SerializeField, Min(0f)]
    private float phaseEndDelay = 2.0f;

    // 現在のPhase番号
    private int currentPhase = 0;

    // Phase遷移中か
    private bool isTransitioning = false;

    // ゲームクリア済みか
    private bool isGameCleared = false;

    // 現在実行中のCoroutine
    private Coroutine transitionCoroutine;

    /// <summary>
    /// シーン開始時の初期化。
    /// </summary>
    private void Start()
    {
        if (enemySpawner == null)
        {
            Debug.LogError("InGameManager: EnemySpawnerが設定されていません。");
            enabled = false;
            return;
        }

        if (ResourceManager.Instance == null ||
            !ResourceManager.Instance.IsLoaded)
        {
            Debug.LogError("InGameManager: ResourceManagerのデータが読み込まれていません。");
            enabled = false;
            return;
        }

        // Phase終了イベントを購読
        enemySpawner.OnPhaseCleared += HandlePhaseCleared;

        // シーン開始処理
        transitionCoroutine = StartCoroutine(GameStartSequence());
    }

    /// <summary>
    /// シーン開始時の処理。
    /// Fade演出待機後、Phase開始演出を行う。
    /// </summary>
    private IEnumerator GameStartSequence()
    {
        // シーン開始直後のFade演出待機
        yield return new WaitForSeconds(gameStartDelay);

        // Phase 1開始
        yield return StartPhaseSequence(1);

        transitionCoroutine = null;
    }

    /// <summary>
    /// Phase開始演出からPhase開始までの処理。
    /// </summary>
    private IEnumerator StartPhaseSequence(int phaseNum)
    {
        // Phase開始UIを生成
        GameObject phaseStartUI =
            UIManager.Instance.CreatePhaseStartUI();

        // Phase開始演出待機
        yield return new WaitForSeconds(phaseStartDelay);

        // Phase開始UIを破棄
        if (phaseStartUI != null)
        {
            UIManager.Instance.DestroyUI(phaseStartUI);
        }

        // Phase開始
        PhaseStart(phaseNum);
    }

    /// <summary>
    /// 指定されたPhaseを開始する。
    /// </summary>
    public void PhaseStart(int phaseNum)
    {
        if (isGameCleared)
        {
            return;
        }

        // Phaseデータの存在確認
        ResourceManager.PhaseData phaseData =
            ResourceManager.Instance.GetPhaseData(phaseNum);

        if (phaseData == null)
        {
            Debug.LogError(
                $"InGameManager: Phase {phaseNum} のデータが存在しません。");
            return;
        }

        currentPhase = phaseNum;

        // SpawnerにPhase開始を依頼
        enemySpawner.StartSpawner(phaseNum);

        Debug.Log($"Phase {currentPhase} Start");
    }

    /// <summary>
    /// EnemySpawnerからPhase終了通知を受け取る。
    /// </summary>
    private void HandlePhaseCleared(int phaseNum)
    {
        // 現在のPhase以外の通知は無視
        if (phaseNum != currentPhase)
        {
            return;
        }

        // すでに遷移中、またはクリア済みなら無視
        if (isTransitioning || isGameCleared)
        {
            return;
        }

        isTransitioning = true;

        // Phase終了処理を開始
        transitionCoroutine = StartCoroutine(PhaseEndSequence());
    }

    /// <summary>
    /// Phase終了演出から次のPhaseへの遷移処理。
    /// 最終Phaseの場合はClearUIを表示する。
    /// </summary>
    private IEnumerator PhaseEndSequence()
    {
        // Phase終了UIを生成
        GameObject phaseEndUI =
            UIManager.Instance.CreatePhaseEndUI();

        // Phase終了演出待機
        yield return new WaitForSeconds(phaseEndDelay);

        // Phase終了UIを破棄
        if (phaseEndUI != null)
        {
            UIManager.Instance.DestroyUI(phaseEndUI);
        }

        // 次のPhase番号
        int nextPhase = currentPhase + 1;

        // 次のPhaseデータの存在確認
        ResourceManager.PhaseData nextPhaseData =
            ResourceManager.Instance.GetPhaseData(nextPhase);

        if (nextPhaseData == null)
        {
            // 全Phase終了
            GameClear();
            transitionCoroutine = null;
            yield break;
        }

        // 次のPhase開始演出と開始処理
        yield return StartPhaseSequence(nextPhase);

        isTransitioning = false;
        transitionCoroutine = null;
    }

    /// <summary>
    /// 全Phase終了時のゲームクリア処理。
    /// </summary>
    private void GameClear()
    {
        if (isGameCleared)
        {
            return;
        }

        isGameCleared = true;

        // ゲームクリアUIを生成
        ClearUI clearUI = UIManager.Instance.CreateClearUI();

        Debug.Log("Game Clear");
    }

    /// <summary>
    /// オブジェクト破棄時の後始末。
    /// </summary>
    private void OnDestroy()
    {
        if (enemySpawner != null)
        {
            enemySpawner.OnPhaseCleared -= HandlePhaseCleared;
        }

        if (transitionCoroutine != null)
        {
            StopCoroutine(transitionCoroutine);
            transitionCoroutine = null;
        }
    }
}
