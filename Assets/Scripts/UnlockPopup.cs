using System.Collections;
using UnityEngine;
using TMPro;

/// <summary>
/// Put on a TMP text object in the level's Canvas (e.g. Level 2).
/// Shows the message at level start, holds it, then fades out.
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class UnlockPopup : MonoBehaviour
{
    [SerializeField] private string message = "DOUBLE JUMP UNLOCKED!";
    [SerializeField] private float startDelay = 0.5f;   // wait after the level loads
    [SerializeField] private float fadeInTime = 0.4f;
    [SerializeField] private float holdTime = 2.5f;
    [SerializeField] private float fadeOutTime = 0.8f;

    private CanvasGroup group;
    private TMP_Text label;

    private void Awake()
    {
        group = GetComponent<CanvasGroup>();
        label = GetComponent<TMP_Text>();
        group.alpha = 0f;
        group.blocksRaycasts = false;
        group.interactable = false;
    }

    private void Start()
    {
        label.text = message;
        StartCoroutine(PlayPopup());
    }

    private IEnumerator PlayPopup()
    {
        yield return new WaitForSeconds(startDelay);
        yield return Fade(0f, 1f, fadeInTime);
        yield return new WaitForSeconds(holdTime);
        yield return Fade(1f, 0f, fadeOutTime);
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            group.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }
        group.alpha = to;
    }
}