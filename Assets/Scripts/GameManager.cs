using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public enum Difficulty
{
    Easy,
    Normal,
    Hard
}

public class GameManager : MonoBehaviour
{
    // Singleton
    public static GameManager Instance { get; private set; }
    
    // Difficulty System
    public Difficulty currentDifficulty = Difficulty.Normal;
    
    // Score System
    private int currentScore = 0;
    private int killStreak = 0;
    private float lastKillTime = 0f;
    private float comboResetTime = 3f;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI comboText;
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI gameOverScoreText;
    
    private int currentEnergy;
    [SerializeField] private int energyThreshold = 3;
    [SerializeField] private GameObject boss;
    [SerializeField] private GameObject enemySpawner;
    private bool bossCalled = false;
    [SerializeField] private Image energyBar;
    [SerializeField] private GameObject energyBarUi;

    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject gameOverMenu;
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject winMenu;
    [SerializeField] private GameObject danger;
    [SerializeField] private AudioManager audioManager;
    [SerializeField] private CinemachineCamera camer;


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        currentEnergy = 0;
        currentScore = 0;
        killStreak = 0;
        UpdateEnergyBar();
        UpdateScoreUI();
        boss.SetActive(false);
        ShowMainMenu();
        audioManager.StopAllAudio();
        camer.Lens.OrthographicSize = 3.5f;
        danger.SetActive(false);
    }
    
    void Update()
    {
        // Reset combo nếu không kill trong thời gian nhất định
        if (killStreak > 0 && Time.time - lastKillTime > comboResetTime)
        {
            killStreak = 0;
            UpdateComboUI();
        }
    }

    public void AddEnergy()
    {
        if (bossCalled) return;
        currentEnergy += 1;
        UpdateEnergyBar();
        if (currentEnergy == energyThreshold)
        {
            CallBoss();
        }
    }
    private void CallBoss()
    {
        bossCalled = true;
        boss.SetActive(true);
        enemySpawner.SetActive(false);
        energyBarUi.SetActive(false);
        audioManager.PlayBossAudio();
        camer.Lens.OrthographicSize = 8f;
        danger.SetActive(true);
    }
    private void UpdateEnergyBar()
    {
        if (energyBar != null)
        {
            float fillAmount = Mathf.Clamp01((float)currentEnergy / (float)energyThreshold);
            energyBar.fillAmount = fillAmount;
        }
    }

    public void ShowMainMenu()
    {
        mainMenu.SetActive(true);
        gameOverMenu.SetActive(false);
        pauseMenu.SetActive(false);
        winMenu.SetActive(false);
        danger.SetActive(false);
        Time.timeScale = 0f;
    }
    public void ShowGameOverMenu()
    {
        mainMenu.SetActive(false);
        gameOverMenu.SetActive(true);
        pauseMenu.SetActive(false);
        winMenu.SetActive(false);
        danger.SetActive(false);
        Time.timeScale = 0f;
        
        // Hiển thị điểm cuối
        if (gameOverScoreText != null)
        {
            gameOverScoreText.text = "Score: " + currentScore.ToString();
        }
    }
    public void ShowPauseMenu()
    {
        mainMenu.SetActive(false);
        gameOverMenu.SetActive(false);
        pauseMenu.SetActive(true);
        winMenu.SetActive(false);
        danger.SetActive(false);
        Time.timeScale = 0f;
    }
    public void ResumeGame()
    {
        mainMenu.SetActive(false);
        gameOverMenu.SetActive(false);
        pauseMenu.SetActive(false);
        winMenu.SetActive(false);
        Time.timeScale = 1f;
    }
    public void StartGame()
    {
        mainMenu.SetActive(false);
        gameOverMenu.SetActive(false);
        pauseMenu.SetActive(false);
        winMenu.SetActive(false);
        danger.SetActive(false);
        Time.timeScale = 1f;
        audioManager.PlayDefaultAudio();
    }
    public void ShowWinMenu()
    {
        mainMenu.SetActive(false);
        gameOverMenu.SetActive(false);
        pauseMenu.SetActive(false);
        winMenu.SetActive(true);
        danger.SetActive(false);
        Time.timeScale = 0f;
        
        if (finalScoreText != null)
        {
            finalScoreText.text = "Final Score: " + currentScore.ToString();
        }
    }
    
    public void SetDifficulty(int difficultyIndex)
    {
        currentDifficulty = (Difficulty)difficultyIndex;
        Debug.Log("Difficulty set to: " + currentDifficulty);
    }
    
    public float GetDifficultyMultiplier(string type)
    {
        switch (type)
        {
            case "EnemyHealth":
                return currentDifficulty == Difficulty.Easy ? 0.7f : 
                       currentDifficulty == Difficulty.Normal ? 1f : 1.5f;
            
            case "EnemyDamage":
                return currentDifficulty == Difficulty.Easy ? 0.5f : 
                       currentDifficulty == Difficulty.Normal ? 1f : 1.5f;
            
            case "SpawnRate":
                return currentDifficulty == Difficulty.Easy ? 1.5f : 
                       currentDifficulty == Difficulty.Normal ? 1f : 0.7f;
            
            case "PlayerHealth":
                return currentDifficulty == Difficulty.Easy ? 1.5f : 
                       currentDifficulty == Difficulty.Normal ? 1f : 0.8f;
            
            default:
                return 1f;
        }
    }
    
    public void AddScore(int baseScore)
    {
        killStreak++;
        lastKillTime = Time.time;
        
        float comboMultiplier = 1f + (killStreak - 1) * 0.1f;
        comboMultiplier = Mathf.Min(comboMultiplier, 3f);
        
        int earnedScore = Mathf.RoundToInt(baseScore * comboMultiplier);
        currentScore += earnedScore;
        
        UpdateScoreUI();
        UpdateComboUI();
    }
    
    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + currentScore.ToString();
        }
    }
    
    private void UpdateComboUI()
    {
        if (comboText != null)
        {
            if (killStreak > 1)
            {
                float multiplier = 1f + (killStreak - 1) * 0.1f;
                multiplier = Mathf.Min(multiplier, 3f);
                comboText.text = string.Format("{0} Kill Streak! x{1:F1}", killStreak, multiplier);
                comboText.gameObject.SetActive(true);
            }
            else
            {
                comboText.gameObject.SetActive(false);
            }
        }
    }
    
    public int GetCurrentScore()
    {
        return currentScore;
    }
}
