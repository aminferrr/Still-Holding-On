using UnityEngine;
using System.Collections;

public class Day1Handler : MonoBehaviour
{
    public ScenarioController controller;

    void Start() 
    {
        StartCoroutine(WaitForDataAndStart());
    }

    IEnumerator WaitForDataAndStart()
    {
        // Ждем, пока DatabaseManager не скажет, что загрузка завершена
        // Предполагаем, что Firebase загрузится в первые секунды
        yield return new WaitForSeconds(0.5f); 

        // Теперь проверяем день
        if (GameManager.Instance != null && GameManager.Instance.currentDay == 1)
        {
            controller.StartDay1Scenario();
        }
        else
        {
            Debug.Log("[Day1Handler] Пропуск: сегодня не День 1 (или день еще загружается).");
            gameObject.SetActive(false);
        }
    }
}