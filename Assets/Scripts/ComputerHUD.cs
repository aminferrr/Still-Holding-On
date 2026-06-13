using UnityEngine;
using UnityEngine.UI; // Нужен для работы с Image

public class ComputerHUD : MonoBehaviour
{
    // Ссылки на картинки, которые мы перетащим в инспекторе
    public Image fillImage;        
    public Image backgroundImage; 

    [Header("Параметры шкалы")]
    [Range(0, 1)] public float currentValue = 1f; // Текущее значение
    public float targetValue = 1f;               // То, к чему стремимся
    public float animationSpeed = 5f;            // Скорость анимации

    [Header("Цвета")]
    public Color fullColor = new Color(0f, 1f, 0.8f);   // Бирюзовый
    public Color warningColor = new Color(1f, 0.5f, 0f); // Оранжевый
    public Color criticalColor = new Color(1f, 0f, 0.3f); // Красный

    private float blinkTimer;

    void Update()
    {
        // 1. Плавное движение ползунка к цели
        currentValue = Mathf.MoveTowards(currentValue, targetValue, animationSpeed * Time.deltaTime);
        fillImage.fillAmount = currentValue;

        // 2. Смена цвета в зависимости от заполнения
        if (currentValue > 0.5f)
        {
            // От 1.0 до 0.5 — переход от бирюзы к оранжевому
            fillImage.color = Color.Lerp(warningColor, fullColor, (currentValue - 0.5f) * 2f);
        }
        else
        {
            // От 0.5 до 0.0 — переход от оранжевого к красному
            fillImage.color = Color.Lerp(criticalColor, warningColor, currentValue * 2f);
        }

        // 3. Электронное мигание, если здоровья мало
        if (currentValue <= 0.2f && currentValue > 0)
        {
            blinkTimer += Time.deltaTime * 10f;
            float alpha = Mathf.PingPong(blinkTimer, 1f) > 0.5f ? 1f : 0.3f;
            fillImage.color = new Color(fillImage.color.r, fillImage.color.g, fillImage.color.b, alpha);
        }
    }

    // Этот метод будем вызывать из скрипта игрока
    public void UpdateValue(float newValue)
    {
        targetValue = Mathf.Clamp01(newValue);
    }
}