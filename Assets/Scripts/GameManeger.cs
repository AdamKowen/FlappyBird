using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject gameOverCanvas;

    private bool isGameOver = false;
    public static bool WasRestart = false; // (kept as-is; currently unused)

    private void Start()
    {
        Time.timeScale = 1f;

        if (gameOverCanvas != null) gameOverCanvas.SetActive(false);
        isGameOver = false;
    }

    private void Update()
    {
        if (!isGameOver) return;

        // Allow restart via Space/Click while in Game Over.
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            Restart();
    }

    public void GameOver()
    {
        if (gameOverCanvas != null) gameOverCanvas.SetActive(true);
        Time.timeScale = 0f;
        isGameOver = true;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
        Score.score = 0;
    }
}