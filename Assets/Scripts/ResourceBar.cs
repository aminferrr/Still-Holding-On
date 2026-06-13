using UnityEngine;
using UnityEngine.UI;

public class ResourceBar : MonoBehaviour
{
    private Slider slider;

    void Awake()
    {
        slider = GetComponent<Slider>();
    }

    // Метод для обновления шкалы
    public void SetValue(float current, float max)
    {
        if (slider != null)
        {
            // Рассчитываем значение от 0 до 1 автоматически
            slider.value = current / max;
        }
    }
}