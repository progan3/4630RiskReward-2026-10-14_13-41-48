using UnityEngine;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Put this on an object that is ALWAYS active (e.g. a pause Canvas root).
/// Drag the pause panel (the thing that gets shown/hidden) into pausePanel.
/// Esc toggles pause. Wire the buttons to Resume() and QuitToMenu().
/// </summary>
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;

    private bool isPaused;
    private CursorLockMode previousLockState;
    private bool previousCursorVisible;

    private void Start()
    {
        pausePanel.SetActive(false);
        isPaused = false;
    }

    private void Update()
    {
        if (!EscapePressed()) return;

        if (isPaused) Resume();
        else TryPause();
    }

    private void TryPause()
    {
        // Don't allow pausing during WIN / GAME OVER / LEVEL COMPLETE.
        if (GameManager.Instance != null && !GameManager.Instance.isPlaying) return;

        // Remember cursor state so we can restore it on resume.
        previousLockState = Cursor.lockState;
        previousCursorVisible = Cursor.visible;

        isPaused = true;
        pausePanel.SetActive(true);
        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Resume()
    {
        isPaused = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1f;

        Cursor.lockState = previousLockState;
        Cursor.visible = previousCursorVisible;
    }

    public void QuitToMenu()
    {
        Time.timeScale = 1f; // never carry a frozen game into the next scene
        SceneManager.LoadScene(GameSession.MenuScene);
    }

    private void OnDestroy()
    {
        // Safety: if this object is destroyed while paused, unfreeze the game.
        Time.timeScale = 1f;
    }

    private static bool EscapePressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }
}