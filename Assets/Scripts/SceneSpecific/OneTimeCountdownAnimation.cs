using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OneTimeCountdownAnimation : MonoBehaviour
{
    [SerializeField] private RectTransform timeObject;
    [SerializeField] private float animationTime;

    [SerializeField] private float delayToStartAnimation;

    private void Start()
    {
        if (PlayerPrefs.HasKey("OneTimeCountdownAnimation"))
        {
            return;
        }
        StartCoroutine(StartAnimation());
    }

    private IEnumerator StartAnimation()
    {
        PlayerPrefs.SetInt("OneTimeCountdownAnimation", 1);
        GameInterface.Instance.StartStageOnSceneTransitionEnd = false;

        var originalScale = timeObject.localScale;
        timeObject.localScale = Vector2.zero;

        yield return new WaitForSeconds(delayToStartAnimation);

        timeObject.LeanScale(originalScale, animationTime)
            .setIgnoreTimeScale(true)
            .setEaseOutBack()
            .setOnComplete(() =>
            {
                GameController.Instance.StartStage();
            });
    }
}
