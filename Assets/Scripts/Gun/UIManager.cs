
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
