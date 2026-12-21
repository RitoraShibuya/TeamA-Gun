using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ゲームクリア画面のUIを管理する。
/// タイトルへ戻るボタンのクリックイベントを公開する。
/// </summary>
public class ClearUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField]
    private Button titleButton;

    public event Action OnTitleButtonClicked;

    private void Awake()
    {
        if (titleButton == null)
        {
            Debug.LogError(
                "ClearUI: TitleButtonが設定されていません。"
            );
            return;
        }

        titleButton.onClick.AddListener(
            HandleTitleButtonClicked
        );
    }

    private void OnDestroy()
    {
        if (titleButton != null)
        {
            titleButton.onClick.RemoveListener(
                HandleTitleButtonClicked
            );
        }
    }

    /// <summary>
    /// タイトルボタンのクリックイベント。
    /// </summary>
    private void HandleTitleButtonClicked()
    {
        OnTitleButtonClicked?.Invoke();
    }
}