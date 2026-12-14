using System;
using UnityEngine;
using UnityEngine.UI;

public class TitleUI : MonoBehaviour
{
    [SerializeField]
    private Button startButton;

    public event Action OnStartButtonClicked;

    private void Awake()
    {
        startButton.onClick.AddListener(
            () => OnStartButtonClicked?.Invoke()
        );
    }

    private void OnDestroy()
    {
        startButton.onClick.RemoveAllListeners();
    }
}