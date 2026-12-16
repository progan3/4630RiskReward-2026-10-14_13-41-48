using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int targetScore = 10;
    public int startingLives = 3;

    public TMP_Text scoreText;
    public TMP_Text livesText;
    public TMP_Text statusText;

    private int currentScore = 0;
    private int currentLives;

    public bool isPlaying = true;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        currentLives = startingLives;
        UpdateUI();
        statusText.text = "";
    }

    public void AddScore(int amount)
    {
        if (!isPlaying) return;

        currentScore += amount;
        UpdateUI();

        if (currentScore >= targetScore)
            WinGame();
    }

    public void LoseLife()
    {
        if (!isPlaying) return;

        currentLives--;
        UpdateUI();

        if (currentLives <= 0)
            LoseGame();
    }

    void UpdateUI()
    {
        scoreText.text = "Score: " + currentScore + " / " + targetScore;
        livesText.text = "Lives: " + currentLives;
    }

    void WinGame()
    {
        isPlaying = false;
        statusText.text = "YOU WIN!";
        StopPlayer();
    }

    void LoseGame()
    {
        isPlaying = false;
        statusText.text = "GAME OVER";
        StopPlayer();
    }

    void StopPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        foreach (MonoBehaviour script in player.GetComponents<MonoBehaviour>())
        {
            script.enabled = false;
        }

        Rigidbody rb = player.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }
    }
}