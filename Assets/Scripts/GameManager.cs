using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Монеты")]
    public int totalCoins = 5;
    private int coinsCollected = 0;

    [Header("UI")]
    public TMP_Text coinText;
    public GameObject winPanel;
    public GameObject deathPanel;
    public GameObject exitDoor;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        coinsCollected = 0;
        winPanel.SetActive(false);
        deathPanel.SetActive(false);

        if (exitDoor != null)
            exitDoor.SetActive(false);

        Time.timeScale = 1f;
        UpdateUI();
    }

    public void AddCoin()
    {
        coinsCollected++;
        UpdateUI();

        if (coinsCollected >= totalCoins)
        {
            ShowExit();
        }
    }

    void ShowExit()
    {
        if (exitDoor != null)
        {
            exitDoor.SetActive(true);
        }
    }

    void UpdateUI()
    {
        if (coinText != null)
            coinText.text = "Монеты: " + coinsCollected + " / " + totalCoins;
    }

    public void PlayerDied()
    {
        deathPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void PlayerReachedExit()
    {
        winPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;
        int index = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = index + 1;

        if (nextIndex < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(nextIndex);
        else
            SceneManager.LoadScene("MainMenu");
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}