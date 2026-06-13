using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.Video;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public VideoPlayer videoPlayer;
    public GameObject loadingPanel;

    [Header("Ресурсы")]
    public float telo = 100f;
    public float energia = 100f;
    public float maxTelo = 100f;
    public float maxEnergia = 100f;

    [Header("Прогресс")]
    public int currentDay = 1;
    public bool isFemale = true;

    [Header("Затемнение")]
    public GameObject fadePanel;

    private HUDManager hud;
    private bool isChangingDay = false;

    public bool isDataLoaded = false; 

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

        void Start()
        {
            if (loadingPanel != null) loadingPanel.SetActive(true);
            StartCoroutine(InitializeGame());
        
        }

        IEnumerator InitializeGame()
    {
        // 1. Включаем панель и видео
        if (loadingPanel != null) loadingPanel.SetActive(true);
        if (videoPlayer != null) videoPlayer.Play();

        // 2. Ждем 1 секунду
        yield return new WaitForSeconds(1.5f);

        // 3. Ждем базу
        while (DatabaseManager.Instance == null) yield return null;

        bool loaded = false;
        DatabaseManager.Instance.LoadDay(day =>
        {
            currentDay = day;
            loaded = true;
            isDataLoaded = true;
        });
        while (!loaded) yield return null;

        // 4. Сначала выключаем панель
        if (loadingPanel != null) loadingPanel.SetActive(false);
        
        // 5. ОБЯЗАТЕЛЬНО ОСТАНАВЛИВАЕМ ВИДЕО
        if (videoPlayer != null) videoPlayer.Stop();
        
        UpdateUI();   
    }

    public void NextDay()
    {
        if (isChangingDay) return;

        isChangingDay = true;
        StartCoroutine(NextDayRoutine());
    }

    IEnumerator NextDayRoutine()
    {
        yield return StartCoroutine(FadeOut());

        currentDay++;

        DatabaseManager.Instance.SaveDay(currentDay);
        DatabaseManager.Instance.SaveTaskStatus(false);
        DatabaseManager.Instance.SaveResources(telo, energia);

        Debug.Log($"[ДЕНЬ] Переход на день {currentDay}");

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name);
    }

    IEnumerator FadeOut()
    {
        if (fadePanel == null)
            yield break;

        fadePanel.SetActive(true);

        var img = fadePanel.GetComponent<UnityEngine.UI.Image>();

        float elapsed = 0f;

        while (elapsed < 1.5f)
        {
            elapsed += Time.deltaTime;

            img.color = new Color(
                0,
                0,
                0,
                elapsed / 1.5f);

            yield return null;
        }
    }

    public void IzmenitTelo(float value)
    {
        telo = Mathf.Clamp(
            telo + value,
            0f,
            maxTelo);

        UpdateUI();
    }

    public void IzmenitEnergiu(float value)
    {
        energia = Mathf.Clamp(
            energia + value,
            0f,
            maxEnergia);

        UpdateUI();
    }

    public void UpdateUI()
    {
        if (hud == null)
            return;

        hud.SetTelo(telo / maxTelo);
        hud.SetEnergia(energia / maxEnergia);
    }
}