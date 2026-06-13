using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class CaptchaMiniGame : MonoBehaviour
{
    [Header("Настройки")]
    public PictureData[] pictures;   
    public Sprite[] rewardFragments; 
    public Transform gridParent;
    public GameObject successPanel;
    public BathroomScenario bathroom;

    [Header("Таймер")]
    public float timeLeft = 60000f; // Время в секундах
    private bool isGameOver = false;

    private int totalCells = 16;
    private List<int>[] cellOptions = new List<int>[16];
    private int[] currentOptionIndex = new int[16];
    private Image[] cellImages = new Image[16];
    
    // Новая логика: запоминаем уже собранные картинки
    private HashSet<int> solvedPictures = new HashSet<int>(); 
    private bool rewardStage = false;

    [System.Serializable]
    public class PictureData { public string pictureName; public Sprite[] fragments; }

    void Start()
    {
        for (int i = 0; i < totalCells; i++)
        {
            cellOptions[i] = new List<int> { 0, 1, 2, 3 }; // Теперь только 4 картинки
            currentOptionIndex[i] = Random.Range(0, cellOptions[i].Count);
        }
        SetupExistingCells();
        if (successPanel != null) successPanel.SetActive(false);
    }

    void Update()
    {
        if (rewardStage || isGameOver) return;

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0)
        {
            isGameOver = true;
            Debug.Log("[КАПЧА] Время вышло!");
            // Добавь здесь логику проигрыша, если нужно
        }
    }

    void OnCellClick(int cellIndex)
    {
        if (isGameOver) return;
        currentOptionIndex[cellIndex] = (currentOptionIndex[cellIndex] + 1) % cellOptions[cellIndex].Count;
        UpdateCellSprite(cellIndex);
        CheckGrid();
    }

    void CheckGrid()
    {
        int firstIndex = cellOptions[0][currentOptionIndex[0]];
        for (int i = 1; i < totalCells; i++)
            if (cellOptions[i][currentOptionIndex[i]] != firstIndex) return;

        // Если это победная картинка (индекс 4)
        if (firstIndex == 4 && rewardStage) 
        {
            StartCoroutine(FinalVictory());
        }
        // Если это обычная картинка и мы ее еще не собирали
        else if (firstIndex < 4 && !solvedPictures.Contains(firstIndex)) 
        {
            StartCoroutine(OnPictureSolved(firstIndex));
        }
    }

    IEnumerator OnPictureSolved(int picIndex)
    {
        solvedPictures.Add(picIndex); // Добавляем в список "собранных"
        Debug.Log($"[КАПЧА] Новая картинка {picIndex} собрана! Всего уникальных: {solvedPictures.Count}/4");

        if (solvedPictures.Count >= 4)
        {
            rewardStage = true;
            for (int i = 0; i < totalCells; i++) cellOptions[i].Add(4); // Добавляем победную
            Debug.Log("[КАПЧА] 4 картинки собрано! Открыта финальная.");
        }

        yield return new WaitForSeconds(0.5f);
        ShuffleGrid();
    }
    void ShuffleGrid()
    {
        for (int i = 0; i < totalCells; i++)
        {
            ShuffleList(cellOptions[i]);
            currentOptionIndex[i] = Random.Range(0, cellOptions[i].Count);
            UpdateCellSprite(i);
        }
    }

    void ShuffleList<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            T temp = list[i];
            int r = Random.Range(i, list.Count);
            list[i] = list[r];
            list[r] = temp;
        }
    }
     void SetupExistingCells()
    {
        Button[] buttons = gridParent.GetComponentsInChildren<Button>();
        for (int i = 0; i < totalCells && i < buttons.Length; i++)
        {
            int index = i;
            cellImages[i] = buttons[i].GetComponent<Image>();
            UpdateCellSprite(i);
            buttons[i].onClick.AddListener(() => OnCellClick(index));
        }
    }
        void UpdateCellSprite(int cellIndex)
    {
        int picIndex = cellOptions[cellIndex][currentOptionIndex[cellIndex]];

    
        if (picIndex == 4)
        {
            cellImages[cellIndex].sprite = rewardFragments[cellIndex];
        }

        else if (picIndex >= 0 && picIndex < pictures.Length)
        {
            cellImages[cellIndex].sprite = pictures[picIndex].fragments[cellIndex];
        }
        else
        {
            Debug.LogError($"[Ошибка] Недопустимый индекс картинки: {picIndex}");
        }
    }
    

    IEnumerator FinalVictory()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.IzmenitEnergiu(30f);
            GameManager.Instance.IzmenitTelo(20f);
        }

        if (successPanel != null) successPanel.SetActive(true);

        // Скрываем отражение в зеркале, так как капча пройдена
        if (bathroom != null)
        {
            bathroom.HideReflection();
        }

        yield return new WaitForSeconds(2f);

        if (successPanel != null) successPanel.SetActive(false);
        
       
        gameObject.SetActive(false); 

        if (DatabaseManager.Instance != null)
            DatabaseManager.Instance.SaveTaskStatus(true);

        Debug.Log("[КАПЧА] Победа! Возвращайся в комнату.");
    }

}

