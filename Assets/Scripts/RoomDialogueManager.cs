using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class RoomDialogueManager : MonoBehaviour
{
    public static RoomDialogueManager Instance;

    [Header("UI References")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;
    public Image portraitImage;
    public Button continueButton;

    private List<string> currentSentences;
    private List<Sprite> currentPortraits;
    private int index = 0;
    private bool isTyping = false;

    private System.Action onDialogueComplete;

    public bool IsDialogueActive => dialoguePanel != null && dialoguePanel.activeSelf;

    void Awake()
    {
        Instance = this;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        if (continueButton != null)
            continueButton.onClick.AddListener(OnClickContinue);
    }

    public void StartDialogue(
        List<string> sentences,
        List<Sprite> portraits,
        System.Action callback = null)
    {
        if (sentences == null || sentences.Count == 0)
        {
            callback?.Invoke();
            return;
        }

        currentSentences = sentences;
        currentPortraits = portraits;
        index = 0;
        onDialogueComplete = callback;

        dialoguePanel.SetActive(true);

        StopAllCoroutines();
        StartCoroutine(TypeSentence(currentSentences[index]));
    }

    public void OnClickContinue()
    {
        if (isTyping)
            return;

        index++;

        if (index < currentSentences.Count)
        {
            StartCoroutine(TypeSentence(currentSentences[index]));
        }
        else
        {
            EndDialogue();
        }
    }

    void EndDialogue()
    {
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        onDialogueComplete?.Invoke();
    }

    IEnumerator TypeSentence(string text)
    {
        isTyping = true;

        if (dialogueText != null)
            dialogueText.text = "";

        if (portraitImage != null)
        {
            if (currentPortraits != null &&
                index < currentPortraits.Count &&
                currentPortraits[index] != null)
            {
                portraitImage.sprite = currentPortraits[index];
                portraitImage.gameObject.SetActive(true);
            }
            else
            {
                portraitImage.gameObject.SetActive(false);
            }
        }

        foreach (char c in text)
        {
            if (dialogueText != null)
                dialogueText.text += c;

            yield return new WaitForSeconds(0.04f);
        }

        isTyping = false;
    }
}