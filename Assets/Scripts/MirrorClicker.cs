using UnityEngine;

public class MirrorClicker : MonoBehaviour
{
    private bool isPlayerInRange = false;
    private BathroomScenario scenario;

    void Start()
    {
        scenario = GetComponent<BathroomScenario>();
        if (scenario == null)
            Debug.LogError("BathroomScenario не найден на mirror!");
    }

        void Update()
    {
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("[ЗЕРКАЛО] E нажата!");
            if (scenario != null)
            {
                Debug.Log("[ЗЕРКАЛО] Запускаю сценарий");
                scenario.StartBathroomScenario();
            }
            else
                Debug.LogError("[ЗЕРКАЛО] scenario == null!");
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            isPlayerInRange = true;
            Debug.Log("[ЗЕРКАЛО] Игрок рядом — нажми E");
        }
    }

    void OnTriggerExit2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
            isPlayerInRange = false;
    }
}