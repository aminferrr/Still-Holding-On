using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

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
        StartCoroutine(InitializeGame());
    }

    IEnumerator InitializeGame()
    {
        while (DatabaseManager.Instance == null)
            yield return null;

        bool loaded = false;

        DatabaseManager.Instance.LoadDay(day =>
        {
            currentDay = day;
            loaded = true;

            Debug.Log("[GM] День загружен: " + currentDay);
        });

        while (!loaded)
            yield return null;

        UpdateUI();

        if (DayDirector.Instance != null)
            DayDirector.Instance.StartCurrentDay();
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