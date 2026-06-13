using UnityEngine;

public class DayDirector : MonoBehaviour
{
    public static DayDirector Instance;
    public GameObject[] dayScenarios; // 0 = День 1, 1 = День 2...

    void Awake() => Instance = this;

    void Start()
    {
        // Выключаем всё при старте
        foreach (var s in dayScenarios) if (s != null) s.SetActive(false);
        
        // Включаем только то, что нужно
        int index = GameManager.Instance.currentDay - 1;
        if (index >= 0 && index < dayScenarios.Length && dayScenarios[index] != null)
        {
            dayScenarios[index].SetActive(true);
        }
    }
}