using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject victoryUI;
    public GameObject gameOverUI;
    public TextMeshProUGUI statusText;

    private bool gameEnded = false;

    void Awake()
    {
        Instance = this;
    }

    public void Victory()
    {
        if (gameEnded) return;
        gameEnded = true;
        victoryUI.SetActive(true);
        statusText.text = "MISSION ACCOMPLISHED";
    }

    public void GameOver()
    {
        if (gameEnded) return;
        gameEnded = true;
        gameOverUI.SetActive(true);
        statusText.text = "YOU DIED";
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
