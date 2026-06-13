using UnityEngine;

public class Bed : MonoBehaviour
{
    private bool isPlayerInRange = false;

    void Update()
    {
        // if (!isPlayerInRange) return;
        // if (!Input.GetKeyDown(KeyCode.E)) return;

        // Debug.Log($"[КРОВАТЬ] Нажата E. Статус задачи: {DatabaseManager.Instance.isTaskCompleted}");

        // if (DatabaseManager.Instance.isTaskCompleted)
        // {
        //     Debug.Log("[КРОВАТЬ] Условие выполнено, вызываю NextDay...");
        //     GameManager.Instance.NextDay(); 
        // }
        // else
        // {
        //     Debug.Log("[КРОВАТЬ] ОШИБКА: isTaskCompleted == false. Проверь ScenarioController!");
        // }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = true;
            Debug.Log("[КРОВАТЬ] Игрок рядом — нажми E");
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            isPlayerInRange = false;
    }
}