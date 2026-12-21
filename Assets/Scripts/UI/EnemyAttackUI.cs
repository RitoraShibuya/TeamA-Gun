
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 敵の攻撃予告UIを管理する。
/// EnemyBaseから受け取った時間をもとに表示スケールと回転を更新し、
/// 攻撃状態に応じてスプライトを切り替える。
/// </summary>
public class EnemyAttackUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private RectTransform imageRectTransform;

    [SerializeField]
    private Image image;

    [SerializeField]
    private Image stateImage;

    [Header("Sprites")]
    [SerializeField]
    private Sprite prepareSprite;

    [SerializeField]
    private Sprite attackSprite;

    [Header("Display Settings")]
    [SerializeField]
    private float maxScale = 1.0f;

    /// <summary>
    /// 攻撃までの進行度を受け取り、UIのスケールと回転を更新する。
    /// currentTime: 現在の経過時間
    /// maxTime: 攻撃までに必要な時間
    /// </summary>
    public void SetProgress(float currentTime, float maxTime)
    {
        if (imageRectTransform == null || maxTime <= 0.0f)
        {
            return;
        }

        float progress = Mathf.Clamp01(currentTime / maxTime);

        // サイズを100%から0%へ縮小
        float scale = 1.0f - progress;
        imageRectTransform.localScale = Vector3.one * (scale * maxScale);

        // 0度から360度まで回転
        float rotation = progress * 360.0f;
        imageRectTransform.localRotation = Quaternion.Euler(0.0f, 0.0f, rotation);
    }

    /// <summary>
    /// 攻撃中のスプライトに変更する。
    /// </summary>
    public void SetAttackProgress()
    {
        if (stateImage != null)
        {
            stateImage.sprite = attackSprite;
        }
    }

    /// <summary>
    /// 攻撃準備中のスプライトに戻す。
    /// </summary>
    public void SetPrepareProgress()
    {
        if (stateImage != null)
        {
            stateImage.sprite = prepareSprite;
        }
    }

    /// <summary>
    /// 画面座標を受け取り、UIの表示位置を更新する。
    /// CanvasはScreen Space - Overlayを想定。
    /// </summary>
    public void SetPosition(Vector2 screenPosition)
    {
        RectTransform canvasRect = transform.parent as RectTransform;

        if (canvasRect == null)
        {
            return;
        }

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            screenPosition,
            null,
            out Vector2 localPosition
        );

        RectTransform rectTransform = transform as RectTransform;

        if (rectTransform != null)
        {
            rectTransform.anchoredPosition = localPosition;
        }
    }

    private void Awake()
    {
        if (imageRectTransform == null && image != null)
        {
            imageRectTransform = image.rectTransform;
        }

        if (imageRectTransform != null)
        {
            imageRectTransform.localScale = Vector3.one * maxScale;
            imageRectTransform.localRotation = Quaternion.identity;
        }

        SetPrepareProgress();
    }
}
