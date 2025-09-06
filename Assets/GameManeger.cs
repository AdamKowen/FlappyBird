using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject gameOverCanvas;

    private void Start()
    {
        Time.timeScale = 1f;

        if (gameOverCanvas != null)
            gameOverCanvas.SetActive(false);
    }

    public void GameOver()
    {
        if (gameOverCanvas != null)
            gameOverCanvas.SetActive(true);
        
        Time.timeScale = 0f;
    }
}