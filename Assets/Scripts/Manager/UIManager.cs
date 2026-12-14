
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

    // UIManagerが生成したUIの参照一覧
    private readonly List<GameObject> uiList = new List<GameObject>();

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

    public TitleUI CreateTitleUI()
    {
        TitleUI ui = Instantiate(titleUIPrefab);
        uiList.Add(ui.gameObject);
        return ui;
    }

    public GameObject CreatePhaseStartUI()
    {
        GameObject ui = Instantiate(phaseStartUIPrefab);
        uiList.Add(ui.gameObject);
        return ui;
    }

    public GameObject CreatePhaseEndUI()
    {
        GameObject ui = Instantiate(phaseEndUIPrefab);
        uiList.Add(ui.gameObject);
        return ui;
    }

    public ClearUI CreateClearUI()
    {
        ClearUI ui = Instantiate(clearUIPrefab);
        uiList.Add(ui.gameObject);
        return ui;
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
    }
}
