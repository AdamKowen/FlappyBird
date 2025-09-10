using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject gameOverCanvas; 
	private bool isGameOver = false; 
	public static bool WasRestart = false;

    private void Start()
    {
        Time.timeScale = 1f;

        if (gameOverCanvas != null) gameOverCanvas.SetActive(false);
		 isGameOver = false;
    }

    private void Update()          
    {
       if (!isGameOver) return;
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
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
        Score.score = 0;
    }
}

