using UnityEngine;
using TMPro;
using System.Collections; // Обязательно для IEnumerator
using System.Collections.Generic; // Для List

public class SimpleDialogueManager : MonoBehaviour
{
    public static SimpleDialogueManager Instance;

    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;
    
    private System.Action onComplete;

    void Awake() 
    { 
        Instance = this; 
        if (dialoguePanel != null) dialoguePanel.SetActive(false); 
    }

    public void ShowDialogue(List<string> sentences, System.Action callback)
    {
        onComplete = callback;
        if (dialoguePanel != null) dialoguePanel.SetActive(true);
        StartCoroutine(DisplayLines(sentences));
    }

    // ИСПРАВЛЕННЫЙ МЕТОД: здесь была ошибка, теперь он использует IEnumerator
    IEnumerator DisplayLines(List<string> sentences)
    {
        foreach (string s in sentences)
        {
            dialogueText.text = s;
            
            // Ждем клика мышкой
            bool clicked = false;
            while (!clicked)
            {
                if (Input.GetMouseButtonDown(0)) clicked = true;
                yield return null; 
            }
        }
        
        if (dialoguePanel != null) dialoguePanel.SetActive(false);
        onComplete?.Invoke();
    }
}