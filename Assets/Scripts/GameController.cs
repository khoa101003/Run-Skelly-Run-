using UnityEngine;
using UnityEngine.Rendering;

public class GameController : MonoBehaviour
{
    private static GameController instance;
    [SerializeField]
    private int level = 1;

    private GameObject currentUI = null;

    [SerializeField]
    private GameObject levelCompleteUI = null;

    [SerializeField]
    private GameObject allLevelsCompleteUI = null;
    [SerializeField]
    private GameObject startGameUI = null;
    [SerializeField]
    private GameObject failLevelUI = null;
    [SerializeField]
    private GameObject ingameUI = null;
    [SerializeField]
    private GameObject mainCamera = null;

    [SerializeField]
    private float levelDuration = 100f; // seconds per level
    [SerializeField]
    private AudioSource backgroundMusic;
    [SerializeField]
    private AudioSource soundEffects;
    [SerializeField]
    private AudioClip levelFailSound;
    [SerializeField]
    private AudioClip levelCompleteSound;
    [SerializeField]
    private AudioClip allLevelsCompleteSound;
    [SerializeField]
    private AudioClip startGameSound;
    private float currentLevelTime;
    private bool levelActive = false;
    private float score = 0;
    private float highScore = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static GameController GetInstance()
    {
        if (instance == null)
        {
            instance = Object.FindFirstObjectByType<GameController>();
            if (instance == null)
            {
                GameObject obj = new GameObject("GameController");
                instance = obj.AddComponent<GameController>();
            }
        }
        return instance;
    }
    void Start()
    {
        backgroundMusic.clip = startGameSound;
        backgroundMusic.loop = true;
        backgroundMusic.Play();
        highScore = PlayerPrefs.GetFloat("HighScore", 0);
        currentUI = startGameUI;
        currentUI?.SetActive(true);
    }

    public void MainMenu()
    {
        currentUI?.SetActive(false);
        currentUI = startGameUI;
        currentUI?.SetActive(true);
    }
    public void RestartGame()
    {
        score = 0;
        level = 1;
        currentUI?.SetActive(false);
        StartLevel();
    }
    public void StartLevel()
    {
        Time.timeScale = 1;
        currentUI?.SetActive(false);
        currentUI = ingameUI;
        currentUI?.SetActive(true);
        MapController.GetInstance().UpdateMap(level);
        mainCamera.GetComponent<CameraController>().FitPerspectiveCameraToMap(level / 2 + 5, level / 2 + 5);
        currentLevelTime = levelDuration;
        levelActive = true;
    }
    public void LevelCompleted()
    {

        Time.timeScale = 0;
        levelActive = false;
        score += currentLevelTime * 10f + level * 100f;
        highScore = Mathf.Max(highScore, score);
        PlayerPrefs.SetFloat("HighScore", highScore);
        PlayerPrefs.Save();
        if (level < 20)
        {
            soundEffects.PlayOneShot(levelCompleteSound);
            level++;
            ShowUI(levelCompleteUI);
        }
        else
        {
            soundEffects.PlayOneShot(allLevelsCompleteSound);
            ShowUI(allLevelsCompleteUI);
        }
    }
    public void LevelFailed()
    {
        soundEffects.PlayOneShot(levelFailSound);
        Time.timeScale = 0;
        levelActive = false;
        ShowUI(failLevelUI);
    }
    private void ShowUI(GameObject ui = null)
    {
        if (ui == null) return;
        currentUI?.SetActive(false);
        currentUI = ui;
        currentUI?.SetActive(true);
    }
    void Update()
    {
        if (levelActive)
        {
            currentLevelTime -= Time.deltaTime;
            if (currentLevelTime <= 0f)
            {
                LevelFailed();
                levelActive = false;
            }
        }
    }
    public float GetCurrentLevelTime()
    {
        return currentLevelTime;
    }
    public float GetScore()
    {
        return score;
    }
    public float GetHighScore()
    {
        return highScore;
    }
    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}