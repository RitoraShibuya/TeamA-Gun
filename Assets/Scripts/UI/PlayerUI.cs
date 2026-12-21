
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// プレイヤー個別のUIを管理するクラス。
/// HP・スコア・照準を表示する。
/// </summary>
public class PlayerUI : MonoBehaviour
{ 
    [Header("Crosshair")]
    [SerializeField] private Image crosshairImage;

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
