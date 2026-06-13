using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class DoorAccess : MonoBehaviour
{
    [Header("Настройки двери")]
    public string sceneName;        // название сцены куда ведёт дверь
    public int requiredDay = 1;     // с какого дня доступна
    public GameObject lockedPrompt; // объект "заперто" (необязательно)
    public TextMeshProUGUI hintText; // подсказка

    private bool isPlayerInRange = false;

    void Start()
    {
        UpdateDoorState();
    }

    void UpdateDoorState()
    {
        bool isOpen = GameManager.Instance.currentDay >= requiredDay;
        if (lockedPrompt != null) lockedPrompt.SetActive(!isOpen);
    }

    void Update()
    {
        if (!isPlayerInRange) return;
        if (!Input.GetKeyDown(KeyCode.E)) return;

        if (GameManager.Instance.currentDay >= requiredDay)
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            if (hintText != null)
                hintText.text = $"Доступно с дня {requiredDay}";
            Debug.Log($"Дверь заперта. Нужен день {requiredDay}.");
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            isPlayerInRange = true;
            if (GameManager.Instance.currentDay >= requiredDay)
            {
                if (hintText != null)
                    hintText.text = "Нажми E, чтобы войти";
                Debug.Log("Игрок рядом с дверью — нажми E");
            }
            else
            {
                if (hintText != null)
                    hintText.text = $"Доступно с дня {requiredDay}";
                Debug.Log($"Дверь заперта. Нужен день {requiredDay}.");
            }
        }
    }

    void OnTriggerExit2D(Collider2D col)
    {
        if (col.CompareTag("Player")) isPlayerInRange = false;
    }
}