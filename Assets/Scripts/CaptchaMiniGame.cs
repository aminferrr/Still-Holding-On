using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class CaptchaMiniGame : MonoBehaviour
{
    [Header("Настройки")]
    public PictureData[] pictures;   // 7 обычных (0-6)
    public Sprite[] rewardFragments; // 16 фрагментов 8-й картинки (индекс 7)
    public Transform gridParent;
    public GameObject successPanel;
    
    // Кнопка выхода, которую нужно перетащить из иерархии в инспекторе
    public GameObject exitButton; 

    private int totalCells = 16;
    private List<int>[] cellOptions = new List<int>[16];
    private int[] currentOptionIndex = new int[16];
    private Image[] cellImages = new Image[16];
    
    private int solvedCount = 0; // Считаем собранные картинки (0-7)
    private bool rewardStage = false; // Открыта ли 8-я картинка

    [System.Serializable]
    public class PictureData
    {
        public string pictureName;
        public Sprite[] fragments;
    }

    void Start()
    {
        for (int i = 0; i < totalCells; i++)
        {
            cellOptions[i] = new List<int> { 0, 1, 2, 3, 4, 5, 6 };
            currentOptionIndex[i] = Random.Range(0, cellOptions[i].Count);
        }
        SetupExistingCells();
        
        if (successPanel != null) successPanel.SetActive(false);
        // Кнопка должна быть скрыта до победы
        if (exitButton != null) exitButton.SetActive(false);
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

    void OnCellClick(int cellIndex)
    {
        currentOptionIndex[cellIndex] = (currentOptionIndex[cellIndex] + 1) % cellOptions[cellIndex].Count;
        UpdateCellSprite(cellIndex);
        CheckGrid();
    }

    void UpdateCellSprite(int cellIndex)
    {
        int picIndex = cellOptions[cellIndex][currentOptionIndex[cellIndex]];
        if (picIndex == 7)
            cellImages[cellIndex].sprite = rewardFragments[cellIndex];
        else
            cellImages[cellIndex].sprite = pictures[picIndex].fragments[cellIndex];
    }
    

    void CheckGrid()
    {
        int firstIndex = cellOptions[0][currentOptionIndex[0]];
        for (int i = 1; i < totalCells; i++)
            if (cellOptions[i][currentOptionIndex[i]] != firstIndex) return;

        if (firstIndex == 7 && rewardStage) 
        {
            StartCoroutine(FinalVictory());
        }
        else if (firstIndex != 7) 
        {
            StartCoroutine(OnPictureSolved(firstIndex));
        }
    }

    IEnumerator OnPictureSolved(int picIndex)
    {
        solvedCount++;
        Debug.Log($"[КАПЧА] Собрана картинка {picIndex}. Всего: {solvedCount}/7");

        if (solvedCount >= 7)
        {
            rewardStage = true;
            for (int i = 0; i < totalCells; i++) cellOptions[i].Add(7);
            Debug.Log("[КАПЧА] 7 картинок собрано! Доступна финальная.");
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

        IEnumerator FinalVictory()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.IzmenitEnergiu(30f);
            GameManager.Instance.IzmenitTelo(20f);
        }

        if (successPanel != null) successPanel.SetActive(true);

        yield return new WaitForSeconds(2f);

        if (successPanel != null) successPanel.SetActive(false);
        gameObject.SetActive(false);

        if (DatabaseManager.Instance != null)
            DatabaseManager.Instance.SaveTaskStatus(true);

        Debug.Log("[КАПЧА] Победа! Возвращайся в комнату.");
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
}