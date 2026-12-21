
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// タイトル画面の進行を管理する。
/// TitleUIの生成、イベント購読、リソース読み込み、
/// ゲームシーンへの遷移を担当する。
/// </summary>
public class TitleManager : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField]
    private string gameSceneName = "GameScene";

    [Header("Start Settings")]
    [SerializeField, Min(0.0f)]
    private float startDelay = 1.0f;

    private TitleUI titleUI;
    private ResourceManager resourceManager;

    private bool isStarting;

    // =========================================================
    // Unity Lifecycle
    // =========================================================

    private void Start()
    {
        // ResourceManagerの取得
        resourceManager = ResourceManager.Instance;

        if (resourceManager == null)
        {
            Debug.LogError(
                "TitleManager: ResourceManagerが見つかりません。"
            );
            return;
        }

        // TitleUIの生成
        titleUI = UIManager.Instance.CreateTitleUI();

        if (titleUI == null)
        {
            Debug.LogError(
                "TitleManager: TitleUIの生成に失敗しました。"
            );
            return;
        }

        // TitleUIのイベント購読
        titleUI.OnStartButtonClicked +=
            () => HandleStartButtonClicked(startDelay);
    }

    private void OnDestroy()
    {
        // イベント購読解除
        if (titleUI != null)
        {
            titleUI.OnStartButtonClicked -=
                () => HandleStartButtonClicked(startDelay);
        }

        if (resourceManager != null)
        {
            resourceManager.OnLoadCompleted -= HandleLoadCompleted;
            resourceManager.OnLoadFailed -= HandleLoadFailed;
        }
    }

    // =========================================================
    // Title UI Event
    // =========================================================

    /// <summary>
    /// スタートボタンのクリックイベント。
    /// 引数で指定された時間だけ待機してから読み込みを開始する。
    /// </summary>
    private void HandleStartButtonClicked(float delay)
    {
        if (isStarting)
        {
            return;
        }

        isStarting = true;

        StartCoroutine(StartGameCoroutine(delay));
    }

    // =========================================================
    // Game Start
    // =========================================================

    /// <summary>
    /// 遅延後にリソース読み込みを開始する。
    /// </summary>
    private IEnumerator StartGameCoroutine(float delay)
    {
        yield return new WaitForSeconds(delay);

        // 読み込みイベント購読
        resourceManager.OnLoadCompleted += HandleLoadCompleted;
        resourceManager.OnLoadFailed += HandleLoadFailed;

        // リソース読み込み開始
        resourceManager.StartLoading();
    }

    /// <summary>
    /// リソース読み込み完了イベント。
    /// </summary>
    private void HandleLoadCompleted()
    {
        resourceManager.OnLoadCompleted -= HandleLoadCompleted;
        resourceManager.OnLoadFailed -= HandleLoadFailed;

        // ゲームシーンへ遷移
        SceneManager.LoadScene(gameSceneName);
    }

    /// <summary>
    /// リソース読み込み失敗イベント。
    /// </summary>
    private void HandleLoadFailed(string message)
    {
        resourceManager.OnLoadCompleted -= HandleLoadCompleted;
        resourceManager.OnLoadFailed -= HandleLoadFailed;

        isStarting = false;

        Debug.LogError(
            $"TitleManager: ゲーム開始に失敗しました。\n{message}"
        );
    }
}
