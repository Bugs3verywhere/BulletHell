using UnityEngine;
using UnityEngine.SceneManagement;

public class GameEnd : MonoBehaviour
{
    [SerializeField] private Player player;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private Health enemyHealth;

    private bool gameLost;
    private bool gameWon;

    void Awake()
    {
        playerHealth.Died += GameLose;
        enemyHealth.Died += GameWin;
    }

    private void GameLose()
    {
        Time.timeScale = 0;
        gameLost = true;
    }

    private void GameWin()
    {
        Time.timeScale = 0;
        gameWon = true;
    }

    void Update()
    {
        if (player.hasReset && (gameWon || gameLost))
        {
            Time.timeScale = 1;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
