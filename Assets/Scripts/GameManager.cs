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
    public TextMeshProUGUI coinText;
    public GameObject winPanel;
    public GameObject deathPanel;
    public GameObject exitDoor;

    [Header("Звуки")]
    public AudioClip coinSound;
    private AudioSource audioSource;

    void Awake()
    {
        Instance = this;
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    void Start()
    {
        coinsCollected = 0;
        
        if (winPanel != null) winPanel.SetActive(false);
        if (deathPanel != null) deathPanel.SetActive(false);
        if (exitDoor != null) exitDoor.SetActive(false);

        Time.timeScale = 1f;
        UpdateUI();
    }

    public void AddCoin()
    {
        coinsCollected++;
        UpdateUI();
        Debug.Log("Монета собрана! Всего: " + coinsCollected);

        if (coinsCollected >= totalCoins)
        {
            ShowExit();
        }
    }

    public void PlayCoinSound()
    {
        if (coinSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(coinSound);
            Debug.Log("Звук монеты проигран");
        }
        else
        {
            Debug.Log("Звук не проигран: coinSound=" + coinSound + ", audioSource=" + audioSource);
        }
    }

    void ShowExit()
    {
        if (exitDoor != null)
        {
            exitDoor.SetActive(true);
            Debug.Log("Выход открыт!");
        }
    }

    void UpdateUI()
    {
        if (coinText != null)
            coinText.text = "Монеты: " + coinsCollected + " / " + totalCoins;
    }

    public void PlayerDied()
    {
        if (deathPanel != null) deathPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void PlayerReachedExit()
    {
        if (winPanel != null) winPanel.SetActive(true);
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