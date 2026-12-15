using UnityEngine;

/// <summary>
/// Attach to an empty GameObject in the MainMenu scene.
/// Hook the UI Buttons' OnClick events to the public methods below.
/// </summary>
public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject mainPanel;          // Start / Level Select / Quit
    [SerializeField] private GameObject levelSelectPanel;   // Level 1 / Level 2 / Back

    private void Start()
    {
        Time.timeScale = 1f;

        // Gameplay may have locked/hidden the cursor; menus need it free.
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        ShowMainPanel();
    }

    // ---------- Main panel buttons ----------

    public void OnStartPressed() => GameSession.StartCampaign();
    public void OnLevelSelectPressed() => ShowLevelSelectPanel();

    public void OnQuitPressed()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // ---------- Level select panel buttons ----------

    public void OnLevel1Pressed() => GameSession.PlaySingleLevel(GameSession.Level1Scene);
    public void OnLevel2Pressed() => GameSession.PlaySingleLevel(GameSession.Level2Scene);
    public void OnBackPressed() => ShowMainPanel();

    // ---------- Panel switching ----------

    private void ShowMainPanel()
    {
        mainPanel.SetActive(true);
        levelSelectPanel.SetActive(false);
    }

    private void ShowLevelSelectPanel()
    {
        mainPanel.SetActive(false);
        levelSelectPanel.SetActive(true);
    }
}