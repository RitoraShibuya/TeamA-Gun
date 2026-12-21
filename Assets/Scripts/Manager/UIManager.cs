
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// UIの生成・参照管理・破棄を担当するクラス。
/// </summary>
public class UIManager : MonoBehaviour
{
    // Singleton
    private static UIManager instance;

    public static UIManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<UIManager>();
            }

            return instance;
        }
    }

    [Header("UI Prefabs")]
    [SerializeField] private MainUI mainUIPrefab;
    [SerializeField] private PlayerUI playerUIPrefab;
    [SerializeField] private TitleUI titleUIPrefab;
    [SerializeField] private GameObject phaseStartUIPrefab;
    [SerializeField] private GameObject phaseEndUIPrefab;
    [SerializeField] private ClearUI clearUIPrefab;

    [Header("Enemy UI Prefabs")]
    [SerializeField] private EnemyUI enemyUIPrefab;
    [SerializeField] private EnemyAttackUI enemyAttackUIPrefab;

    // UIManagerが生成したUIの参照一覧
    private readonly List<GameObject> uiList = new List<GameObject>();

    // EnemyUIの参照
    private EnemyUI enemyUI;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }

    /// <summary>
    /// MainUIを生成する。
    /// </summary>
    public MainUI CreateMainUI()
    {
        if (mainUIPrefab == null)
        {
            Debug.LogError("MainUI Prefabが設定されていません。");
            return null;
        }

        MainUI mainUI = Instantiate(mainUIPrefab);
        uiList.Add(mainUI.gameObject);

        return mainUI;
    }

    /// <summary>
    /// PlayerUIを生成する。
    /// </summary>
    public PlayerUI CreatePlayerUI(int playerId)
    {
        if (playerUIPrefab == null)
        {
            Debug.LogError("PlayerUI Prefabが設定されていません。");
            return null;
        }

        PlayerUI playerUI = Instantiate(playerUIPrefab);
        uiList.Add(playerUI.gameObject);

        return playerUI;
    }

    /// <summary>
    /// TitleUIを生成する。
    /// </summary>
    public TitleUI CreateTitleUI()
    {
        if (titleUIPrefab == null)
        {
            Debug.LogError("TitleUI Prefabが設定されていません。");
            return null;
        }

        TitleUI ui = Instantiate(titleUIPrefab);
        uiList.Add(ui.gameObject);

        return ui;
    }

    /// <summary>
    /// PhaseStartUIを生成する。
    /// </summary>
    public GameObject CreatePhaseStartUI()
    {
        if (phaseStartUIPrefab == null)
        {
            Debug.LogError("PhaseStartUI Prefabが設定されていません。");
            return null;
        }

        GameObject ui = Instantiate(phaseStartUIPrefab);
        uiList.Add(ui);

        return ui;
    }

    /// <summary>
    /// PhaseEndUIを生成する。
    /// </summary>
    public GameObject CreatePhaseEndUI()
    {
        if (phaseEndUIPrefab == null)
        {
            Debug.LogError("PhaseEndUI Prefabが設定されていません。");
            return null;
        }

        GameObject ui = Instantiate(phaseEndUIPrefab);
        uiList.Add(ui);

        return ui;
    }

    /// <summary>
    /// ClearUIを生成する。
    /// </summary>
    public ClearUI CreateClearUI()
    {
        if (clearUIPrefab == null)
        {
            Debug.LogError("ClearUI Prefabが設定されていません。");
            return null;
        }

        ClearUI ui = Instantiate(clearUIPrefab);
        uiList.Add(ui.gameObject);

        return ui;
    }

    /// <summary>
    /// EnemyUIを生成する。
    /// </summary>
    public EnemyUI CreateEnemyUI()
    {
        if (enemyUIPrefab == null)
        {
            Debug.LogError("EnemyUI Prefabが設定されていません。");
            return null;
        }

        if (enemyUI != null)
        {
            Debug.LogWarning("EnemyUIは既に生成されています。");
            return enemyUI;
        }

        enemyUI = Instantiate(enemyUIPrefab);
        uiList.Add(enemyUI.gameObject);

        return enemyUI;
    }

    /// <summary>
    /// EnemyUIの子としてEnemyAttackUIを生成する。
    /// </summary>
    public EnemyAttackUI CreateEnemyAttackUI()
    {
        if (enemyUI == null)
        {
            Debug.LogError(
                "EnemyUIが生成されていません。先にCreateEnemyUIを呼び出してください。"
            );
            return null;
        }

        if (enemyAttackUIPrefab == null)
        {
            Debug.LogError("EnemyAttackUI Prefabが設定されていません。");
            return null;
        }

        EnemyAttackUI attackUI = Instantiate(
            enemyAttackUIPrefab,
            enemyUI.transform
        );

        uiList.Add(attackUI.gameObject);

        return attackUI;
    }

    /// <summary>
    /// 指定したUIを個別に破棄する。
    /// </summary>
    public void DestroyUI(GameObject uiObject)
    {
        if (uiObject == null)
        {
            return;
        }

        if (uiList.Remove(uiObject))
        {
            if (enemyUI != null && uiObject == enemyUI.gameObject)
            {
                enemyUI = null;
            }

            Destroy(uiObject);
        }
    }

    /// <summary>
    /// UIManagerが管理しているUIをすべて破棄する。
    /// </summary>
    public void DestroyAllUI()
    {
        foreach (GameObject uiObject in uiList)
        {
            if (uiObject != null)
            {
                Destroy(uiObject);
            }
        }

        uiList.Clear();
        enemyUI = null;
    }
}
