using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject settingsPanel;

    void Start()
    {
        // Показать какой день сохранён
        if (DatabaseManager.Instance != null)
            DatabaseManager.Instance.LoadDay(day =>
                Debug.Log($"[МЕНЮ] Сохранённый день: {day}"));
    }


    public void ResetAndStart()
    {
        // Сбрасываем прогресс
        GameManager.Instance.currentDay = 1;
        DatabaseManager.Instance.SaveDay(1);
        DatabaseManager.Instance.SaveTaskStatus(false);
        DatabaseManager.Instance.SaveResources(100f, 100f);

        // Загружаем сцену сна (так как это 1-й день)
        SceneManager.LoadScene("Dream"); 
    }

    public void ContinueGame()
    {
        // Проверяем, существует ли вообще DatabaseManager
        if (DatabaseManager.Instance == null)
        {
            Debug.LogError("DatabaseManager не найден! Проверь, есть ли он в сцене.");
            return;
        }

        // Проверяем, существует ли GameManager
        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager не найден!");
            return;
        }

        // Теперь безопасно вызываем загрузку
        DatabaseManager.Instance.LoadDay(day => 
        {
            GameManager.Instance.currentDay = day;
            SceneManager.LoadScene(day == 1 ? "Dream" : "MyRoom");
        });
    }
System.Collections.IEnumerator LoadAfterReset()
{
    yield return new WaitForSeconds(0.5f);
    SceneManager.LoadScene("MyRoom");
}

    public void OpenSettings() { if (settingsPanel != null) settingsPanel.SetActive(true); }
    public void CloseSettings() { if (settingsPanel != null) settingsPanel.SetActive(false); }
    public void QuitGame() { Application.Quit(); }
}