using UnityEngine;
using UnityEngine.SceneManagement; // Потрібно для перезавантаження гри
using TMPro;

public class MenuManager : MonoBehaviour
{
    public GameObject startMenu;
    public GameObject gameOverMenu;
    public TextMeshProUGUI endStatusText;
    public TextMeshProUGUI finalScoreText;

    void Start()
    {
        Time.timeScale = 0f;
        startMenu.SetActive(true);
        gameOverMenu.SetActive(false);
    }

    public void StartGame()
    {
        Time.timeScale = 1f; 
        startMenu.SetActive(false);
    }

    public void ShowEndMenu(bool won, int score)
    {
        Time.timeScale = 0f; 
        gameOverMenu.SetActive(true);

        if (won)
        {
            endStatusText.text = "YOU WIN!";
            endStatusText.color = Color.green;
        }
        else
        {
            endStatusText.text = "GAME OVER";
            endStatusText.color = Color.red;
        }

        finalScoreText.text = "Final Score: " + score.ToString();
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}