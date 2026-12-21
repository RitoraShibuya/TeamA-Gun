using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// ゲーム中のPhase進行を管理する。
/// UIの生成・破棄と待機時間を制御し、
/// EnemySpawnControllerにPhase開始を指示する。
/// </summary>
public class InGameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private EnemySpawnController enemySpawnController;

    [Header("Scene Settings")]
    [SerializeField]
    private string titleSceneName = "TitleScene";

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

    private int currentPhase;
    private bool isTransitioning;
    private bool isGameCleared;

    private Coroutine transitionCoroutine;
    private ClearUI clearUI;

    // =========================================================
    // Unity Lifecycle
    // =========================================================

    private void Start()
    {
        if (enemySpawnController == null)
        {
            Debug.LogError(
                "InGameManager: EnemySpawnControllerが設定されていません。"
            );
            enabled = false;
            return;
        }

        if (ResourceManager.Instance == null ||
            !ResourceManager.Instance.IsLoaded)
        {
            Debug.LogError(
                "InGameManager: ResourceManagerのデータが読み込まれていません。"
            );
            enabled = false;
            return;
        }

        if (UIManager.Instance == null)
        {
            Debug.LogError(
                "InGameManager: UIManagerが存在しません。"
            );
            enabled = false;
            return;
        }

        // MainUI生成
        UIManager.Instance.CreateMainUI();

        enemySpawnController.OnPhaseCleared += HandlePhaseCleared;

        transitionCoroutine =
            StartCoroutine(GameStartSequence());
    }

    private void OnDestroy()
    {
        if (enemySpawnController != null)
        {
            enemySpawnController.OnPhaseCleared -= HandlePhaseCleared;
        }

        if (clearUI != null)
        {
            clearUI.OnTitleButtonClicked -= HandleTitleButtonClicked;
        }

        if (transitionCoroutine != null)
        {
            StopCoroutine(transitionCoroutine);
            transitionCoroutine = null;
        }
    }

    // =========================================================
    // Game Start
    // =========================================================

    private IEnumerator GameStartSequence()
    {
        yield return new WaitForSeconds(gameStartDelay);

        yield return StartPhaseSequence(1);

        transitionCoroutine = null;
    }

    private IEnumerator StartPhaseSequence(int phaseNum)
    {
        GameObject phaseStartUI =
            UIManager.Instance.CreatePhaseStartUI();

        yield return new WaitForSeconds(phaseStartDelay);

        if (phaseStartUI != null)
        {
            UIManager.Instance.DestroyUI(phaseStartUI);
        }

        PhaseStart(phaseNum);
    }

    // =========================================================
    // Phase Management
    // =========================================================

    /// <summary>
    /// 指定されたPhaseを開始する。
    /// </summary>
    public void PhaseStart(int phaseNum)
    {
        if (isGameCleared)
        {
            return;
        }

        ResourceManager.PhaseData phaseData =
            ResourceManager.Instance.GetPhaseData(phaseNum);

        if (phaseData == null)
        {
            Debug.LogError(
                $"InGameManager: Phase {phaseNum} のデータが存在しません。"
            );
            return;
        }

        currentPhase = phaseNum;

        enemySpawnController.StartSpawn(phaseNum);

        Debug.Log($"Phase {currentPhase} Start");
    }

    private void HandlePhaseCleared(int phaseNum)
    {
        if (phaseNum != currentPhase ||
            isTransitioning ||
            isGameCleared)
        {
            return;
        }

        isTransitioning = true;

        transitionCoroutine =
            StartCoroutine(PhaseEndSequence());
    }

    private IEnumerator PhaseEndSequence()
    {
        GameObject phaseEndUI =
            UIManager.Instance.CreatePhaseEndUI();

        yield return new WaitForSeconds(phaseEndDelay);

        if (phaseEndUI != null)
        {
            UIManager.Instance.DestroyUI(phaseEndUI);
        }

        int nextPhase = currentPhase + 1;

        ResourceManager.PhaseData nextPhaseData =
            ResourceManager.Instance.GetPhaseData(nextPhase);

        if (nextPhaseData == null)
        {
            GameClear();
            transitionCoroutine = null;
            yield break;
        }

        yield return StartPhaseSequence(nextPhase);

        isTransitioning = false;
        transitionCoroutine = null;
    }

    // =========================================================
    // Game Clear
    // =========================================================

    private void GameClear()
    {
        if (isGameCleared)
        {
            return;
        }

        isGameCleared = true;

        // ClearUI生成
        clearUI = UIManager.Instance.CreateClearUI();

        if (clearUI == null)
        {
            Debug.LogError(
                "InGameManager: ClearUIの生成に失敗しました。"
            );
            return;
        }

        // イベント購読
        clearUI.OnTitleButtonClicked += HandleTitleButtonClicked;

        Debug.Log("Game Clear");
    }

    /// <summary>
    /// タイトルへ戻るボタンのクリックイベント。
    /// </summary>
    private void HandleTitleButtonClicked()
    {
        if (!isGameCleared)
        {
            return;
        }

        // イベント購読解除
        if (clearUI != null)
        {
            clearUI.OnTitleButtonClicked -= HandleTitleButtonClicked;
        }

        // タイトルシーンへ遷移
        SceneManager.LoadScene(titleSceneName);
    }
}