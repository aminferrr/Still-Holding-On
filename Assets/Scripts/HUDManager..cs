using UnityEngine;
using UnityEngine.UI; // Обязательно для работы со Slider

public class HUDManager : MonoBehaviour
{
    [Header("Ссылки на слайдеры")]
    public Slider teloSlider;    // Сюда перетащи TeloBar
    public Slider energiaSlider; // Сюда перетащи EnergiaBar

    [Header("Настройки анимации")]
    public float lerpSpeed = 5f;

    private float targetTelo;
    private float targetEnergia;

    void Start()
    {
        // Устанавливаем начальные значения
        if (teloSlider != null) targetTelo = teloSlider.value;
        if (energiaSlider != null) targetEnergia = energiaSlider.value;
    }

    void Update()
    {
        // Плавно двигаем ползунки к цели (для красоты)
        if (teloSlider != null)
            teloSlider.value = Mathf.Lerp(teloSlider.value, targetTelo, Time.deltaTime * lerpSpeed);
        
        if (energiaSlider != null)
            energiaSlider.value = Mathf.Lerp(energiaSlider.value, targetEnergia, Time.deltaTime * lerpSpeed);
    }

    // Методы, которые можно вызывать из других скриптов
    public void SetTelo(float value) { targetTelo = value; }
    public void SetEnergia(float value) { targetEnergia = value; }
}