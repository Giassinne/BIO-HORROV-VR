using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class VRSimpleGameManager : MonoBehaviour
{
    public static VRSimpleGameManager Instance;

    public GameObject startMenuUI;
    public GameObject victoryUI;
    public GameObject gameOverUI;
    public GameObject hudCanvas;
    public TextMeshProUGUI statusText;

    private bool gameStarted = false;
    private bool gameEnded = false;

    void Awake()
    {
        Instance = this;
    }

    public bool IsGameStarted => gameStarted;

    void Start()
    {
        if (victoryUI != null) victoryUI.SetActive(false);
        if (gameOverUI != null) gameOverUI.SetActive(false);
        
        // Start the game immediately
        StartGame();
    }

    public void StartGame()
    {
        gameStarted = true;
        if (startMenuUI != null) startMenuUI.SetActive(false);
        if (hudCanvas != null) hudCanvas.SetActive(true);
        
        // Hide cursor if not in VR
        if (!UnityEngine.XR.XRSettings.enabled)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void EndGame(bool victory)
    {
        if (gameEnded) return;
        gameEnded = true;

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (hudCanvas != null) hudCanvas.SetActive(false);

        if (victory)
        {
            if (victoryUI != null) victoryUI.SetActive(true);
            if (statusText != null) statusText.text = "BOSS DEFEATED!";
        }
        else
        {
            if (gameOverUI != null) gameOverUI.SetActive(true);
            if (statusText != null) statusText.text = "YOU DIED!";
        }
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
