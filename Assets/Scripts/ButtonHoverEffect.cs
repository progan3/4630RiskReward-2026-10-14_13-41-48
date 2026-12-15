using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Add to any UI Button. Smoothly scales up on hover and down slightly on press.
/// Uses unscaled time so it still works if Time.timeScale is 0.
/// </summary>
public class ButtonHoverEffect : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private float hoverScale = 1.08f;
    [SerializeField] private float pressScale = 0.96f;
    [SerializeField] private float speed = 12f;

    private Vector3 baseScale;
    private float targetScale = 1f;
    private bool hovering;

    private void Awake() => baseScale = transform.localScale;
    private void OnEnable() { transform.localScale = baseScale; targetScale = 1f; hovering = false; }

    private void Update()
    {
        Vector3 goal = baseScale * targetScale;
        transform.localScale = Vector3.Lerp(transform.localScale, goal, Time.unscaledDeltaTime * speed);
    }

    public void OnPointerEnter(PointerEventData e) { hovering = true; targetScale = hoverScale; }
    public void OnPointerExit(PointerEventData e) { hovering = false; targetScale = 1f; }
    public void OnPointerDown(PointerEventData e) { targetScale = pressScale; }
    public void OnPointerUp(PointerEventData e) { targetScale = hovering ? hoverScale : 1f; }
}