using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PanelInterface : MonoBehaviour
{
    [SerializeField] private float transitionTime = .5f;
    [SerializeField] private Button primaryButton;

    private CanvasGroup canvasGroup;

    private Vector2 originalScale;

    private RectTransform rect;


    // Start is called before the first frame update
    void Awake()
    {
        TryGetComponent(out rect);
        TryGetComponent(out canvasGroup);

        originalScale = rect.localScale;
    }

    private void OnEnable()
    {
        primaryButton.Select();

        rect.localScale = Vector2.zero;

        canvasGroup.interactable = false;

        rect.LeanScale(originalScale, transitionTime)
            .setIgnoreTimeScale(true)
            .setEaseOutCubic()
            .setOnComplete(() => {
                canvasGroup.interactable = true;
            });
    }

    public void DeactivatePanel(bool unpauseAfter)
    {
        canvasGroup.interactable = false;

        rect.LeanScale(Vector2.zero, transitionTime)
            .setIgnoreTimeScale(true)
            .setEaseOutCubic()
            .setOnComplete(() => {
                 if (unpauseAfter)
                 {
                     GameController.Instance.PauseGame(false);
                 }
                 gameObject.SetActive(false);
             });
    }
}
