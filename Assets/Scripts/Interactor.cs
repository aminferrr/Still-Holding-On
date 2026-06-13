using UnityEngine;

public class Interactor : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            TryInteract();
        }
    }

    void TryInteract()
    {
        // 1. Поиск кровати (Bed)
        GameObject bed = GameObject.FindWithTag("Bed");
        if (bed != null && isPlayerInRange) // isPlayerInRange нужно будет установить в Bed при входе/выходе из триггера
        {
            // Здесь мы вызываем логику сна, которую мы обсуждали
            if (DatabaseManager.Instance.isTaskCompleted)
            {
                // Debug.Log("[ИГРОК] Ложусь спать...");
                // GameManager.Instance.NextDay();

                if (!Input.GetKeyDown(KeyCode.E)) return;
                Debug.Log($"[КРОВАТЬ] Нажата E. Статус задачи: {DatabaseManager.Instance.isTaskCompleted}");
                if (DatabaseManager.Instance.isTaskCompleted)
                {
                    Debug.Log("[КРОВАТЬ] Условие выполнено, вызываю NextDay...");
                    GameManager.Instance.NextDay();
                }
                else
                {
                    Debug.Log("[КРОВАТЬ] ОШИБКА: isTaskCompleted == false. Проверь ScenarioController!");
                }
            }
            else
            {
                Debug.Log("[ИГРОК] Еще не время спать, нужно доделать дела.");
            }
        }

        // 2. Сюда же можно добавить проверку для других объектов
        // GameObject mirror = GameObject.FindWithTag("Mirror");
        // и т.д.
    }
    public bool isPlayerInRange = false;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("BedTrigger"))
        {
            // Debug.Log("Игрок вошел в зону кровати!");
            isPlayerInRange = true;

            // Здесь можно добавить логику для начала сценария или диалога
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("BedTrigger"))
        {
            // Debug.Log("Игрок вышел из зоны кровати!");
            isPlayerInRange = false;

            // Здесь можно добавить логику для завершения сценария или диалога
        }
    }
}