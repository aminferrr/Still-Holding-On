using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BathroomScenario : MonoBehaviour
{
    public GameObject reflectionImage;
    public GameObject captchaPanel;
    public List<string> bathroomSentences;
    public List<Sprite> bathroomPortraits;

    private bool isPlayed = false; // Защита от повторного запуска

    // Вызывается DayDirector при активации контейнера дня
        public void StartBathroomScenario()
    {
        // Убираем здесь setactive(true)
        Debug.Log("[ВАННАЯ] Сценарий дня 2 готов (отражение пока скрыто).");
        if (reflectionImage != null) reflectionImage.SetActive(false); // Убеждаемся, что оно выключено
        if (captchaPanel != null) captchaPanel.SetActive(false);
    }

    // Вызывается из MirrorTrigger, когда игрок подходит к зеркалу
    public void TriggerInteraction()
    {
        if (isPlayed) return;
        
        // Включаем отражение ТОЛЬКО когда подошли к зеркалу
        if (reflectionImage != null) reflectionImage.SetActive(true);
        
        GameManager.Instance.StartCoroutine(ScenarioRoutine());
    }



    IEnumerator ScenarioRoutine()
    {
        Debug.Log("Корутина ScenarioRoutine стартовала!");
        isPlayed = true;

        isPlayed = true; // Блокируем повторный запуск

        bool dialogueDone = false;
        RoomDialogueManager.Instance.StartDialogue(
            bathroomSentences, 
            bathroomPortraits, 
            () => dialogueDone = true
        );
        
        yield return new WaitUntil(() => dialogueDone);

        // Открываем капчу после диалога
        if (captchaPanel != null)
        {
            captchaPanel.SetActive(true);
            Debug.Log("[ВАННАЯ] Панель капчи открыта!");
        }
    }
    public void HideReflection()
{
    if (reflectionImage != null)
    {
        reflectionImage.SetActive(false);
        Debug.Log("[ВАННАЯ] Отражение скрыто.");
    }
}
}