using UnityEngine;
using UnityEngine.UI;

public class DayCounter : MonoBehaviour
{
    public Sprite[] daySprites; 
    public Image dayImage;      

    // Start удаляем, так как логика переезжает в Update
    
    void Update()
    {
        if (GameManager.Instance == null) return;

        // Получаем индекс текущего спрайта, который сейчас на экране
        int currentSpriteIndex = -1;
        for(int i = 0; i < daySprites.Length; i++) 
        {
            if(dayImage.sprite == daySprites[i]) 
            {
                currentSpriteIndex = i + 1;
                break;
            }
        }

        // Если день в GameManager не совпадает с тем, что нарисовано — обновляем
        if (GameManager.Instance.currentDay != currentSpriteIndex)
        {
            UpdateDisplay();
        }
    }

    public void UpdateDisplay()
    {
        int day = GameManager.Instance.currentDay;
        if (day > 0 && day <= daySprites.Length)
        {
            dayImage.sprite = daySprites[day - 1];
        }
    }
}