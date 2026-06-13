using UnityEngine;
using UnityEngine.UI;

public class DayCounter : MonoBehaviour
{
    public Sprite[] daySprites; // 14 спрайтов — день1, день2... день14
    public Image dayImage;      // Image компонент на Canvas (не SpriteRenderer)

    void Start()
    {
        UpdateDisplay();
    }

    public void UpdateDisplay()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager.Instance == NULL");
            return;
        }

        if (dayImage == null)
        {
            Debug.LogError("dayImage не назначен");
            return;
        }

        if (daySprites == null || daySprites.Length == 0)
        {
            Debug.LogError("daySprites пуст");
            return;
        }

        int day = GameManager.Instance.currentDay;

        if (day > 0 && day <= daySprites.Length)
            dayImage.sprite = daySprites[day - 1];
    }
    
}