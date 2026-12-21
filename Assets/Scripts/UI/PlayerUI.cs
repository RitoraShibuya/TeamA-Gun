
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// プレイヤー個別のUIを管理するクラス。
/// HP・スコア・照準を表示する。
/// </summary>
public class PlayerUI : MonoBehaviour
{
    [Header("HP")]
    [SerializeField] private TextMeshProUGUI healthText;

    [Header("Score")]
    [SerializeField] private TextMeshProUGUI scoreText;

    [Header("Crosshair")]
    [SerializeField] private Image crosshairImage;

    /// <summary>
    /// HP表示を更新する。
    /// </summary>
    public void UpdateHealth(int currentHealth)
    {
        if (healthText == null)
        {
            return;
        }

        healthText.text = currentHealth.ToString();
    }

    /// <summary>
    /// スコア表示を更新する。
    /// </summary>
    public void UpdateScore(int score)
    {
        if (scoreText == null)
        {
            return;
        }

        scoreText.text = score.ToString();
    }

    /// <summary>
    /// 照準の位置を更新する。
    /// Screen座標を使用する。
    /// </summary>
    public void UpdateCrosshair(Vector2 screenPosition)
    {
        if (crosshairImage == null)
        {
            return;
        }

        crosshairImage.rectTransform.position = screenPosition;
    }
}
