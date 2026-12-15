using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int targetScore = 10;

    [Header("Level Progression")]
    [Tooltip("Scene to load after this level in a full playthrough. Leave empty on the last level.")]
    public string nextSceneName = "Level2";
    [Tooltip("Seconds to show the 'Level Complete' message before loading the next level.")]
    public float nextLevelDelay = 1.5f;
    [Tooltip("Seconds to show YOU WIN / GAME OVER before returning to the main menu.")]
    public float returnToMenuDelay = 2.5f;

    public TMP_Text scoreText;
    public TMP_Text livesText;          // optional now; leave empty if you use hearts
    public LivesDisplay livesDisplay;   // the hearts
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
        // Lives come from the menu / previous level, so they carry over.
        currentLives = GameSession.Lives;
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
        GameSession.Lives = currentLives; // keep the carrier in sync
        UpdateUI();

        if (currentLives <= 0)
            LoseGame();
    }

    void UpdateUI()
    {
        scoreText.text = "Score: " + currentScore + " / " + targetScore;
        if (livesText != null) livesText.text = "Lives: " + currentLives;
        if (livesDisplay != null) livesDisplay.SetLives(currentLives);
    }

    void WinGame()
    {
        isPlaying = false;
        StopPlayer();

        // Only continue to the next level during a full playthrough.
        bool continueToNext = GameSession.CampaignMode && !string.IsNullOrEmpty(nextSceneName);

        if (continueToNext)
        {
            statusText.text = "LEVEL COMPLETE!";
            StartCoroutine(LoadSceneAfter(nextSceneName, nextLevelDelay));
        }
        else
        {
            statusText.text = "YOU WIN!";
            StartCoroutine(LoadSceneAfter(GameSession.MenuScene, returnToMenuDelay));
        }
    }

    void LoseGame()
    {
        isPlaying = false;
        statusText.text = "GAME OVER";
        StopPlayer();
        StartCoroutine(LoadSceneAfter(GameSession.MenuScene, returnToMenuDelay));
    }

    IEnumerator LoadSceneAfter(string sceneName, float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        SceneManager.LoadScene(sceneName);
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