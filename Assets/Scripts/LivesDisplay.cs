using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Put on an empty UI object with a Horizontal Layout Group.
/// Spawns one heart per life and greys out the ones that are lost.
/// GameManager calls SetLives(currentLives) whenever lives change.
/// </summary>
public class LivesDisplay : MonoBehaviour
{
    [Tooltip("A prefab with a single UI Image using your heart sprite.")]
    [SerializeField] private Image heartPrefab;

    [Tooltip("Optional: a different sprite for lost hearts (e.g. an empty outline). If empty, lost hearts are just dimmed.")]
    [SerializeField] private Sprite emptyHeartSprite;

    [SerializeField] private Color fullColor = Color.white;
    [SerializeField] private Color emptyColor = new Color(1f, 1f, 1f, 0.25f);

    private readonly List<Image> hearts = new List<Image>();
    private Sprite fullSprite;

    private void Awake()
    {
        fullSprite = heartPrefab.sprite;
    }

    public void SetLives(int lives)
    {
        int total = Mathf.Max(GameSession.StartingLives, lives);

        // Make sure we have enough hearts.
        while (hearts.Count < total)
            hearts.Add(Instantiate(heartPrefab, transform));

        for (int i = 0; i < hearts.Count; i++)
        {
            bool shown = i < total;
            hearts[i].gameObject.SetActive(shown);
            if (!shown) continue;

            bool isFull = i < lives;
            hearts[i].sprite = isFull || emptyHeartSprite == null ? fullSprite : emptyHeartSprite;
            hearts[i].color = isFull ? fullColor : emptyColor;
        }
    }
}