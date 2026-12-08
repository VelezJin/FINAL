
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;

    public GameObject winScreen;

    private int totalItems;
    private int collectedItems;

    void Awake()
    {
        instance = this;

        totalItems = GameObject.FindGameObjectsWithTag("Collectible").Length;

        Debug.Log("Total coins in level: " + totalItems);
    }

    void Start()
    {
        if (winScreen != null)
        {
            winScreen.SetActive(false);
        }
    }

    public void CollectItem()
    {
        collectedItems++;

        Debug.Log("Coins collected: " + collectedItems + "/" + totalItems);

        if (collectedItems >= totalItems)
        {
            NextLevel();
        }
    }

    void NextLevel()
    {
        int nextScene = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextScene < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextScene);
        }
        else
        {
            WinGame();
        }
    }

    void WinGame()
    {
        if (winScreen != null)
        {
            winScreen.SetActive(true);
            Time.timeScale = 0f;
        }
        else
        {
            Debug.LogError("Win Screen is not assigned!");
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}
