using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using Cinemachine; 

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [Header("UI")]
    public GameObject dialoguePanel; 
    public CanvasGroup panelCanvasGroup; 
    public TextMeshProUGUI dialogueText;
    public Image portraitImage;

    [Header("Монстр")]
    public Animator monsterAnimator;
    public GameObject sceneDestructionEffect;

    [Header("Настройки тряски")]
    public CinemachineImpulseSource impulseSource; 
    private bool isShaking = false;

    [Header("Диалоги")]
    public List<string> calmSentences;
    public List<Sprite> calmPortraits;
    public List<string> panicSentences;
    public List<Sprite> panicPortraits;

    private List<string> currentSentences;
    private List<Sprite> currentPortraits;
    private int index = 0;
    private bool isTyping = false;
    private bool isPanicMode = false;
    private bool isWaitingForMonster = false;

    void Awake()
    {
        Instance = this;
      
        if (panelCanvasGroup != null) panelCanvasGroup.alpha = 0;
        if (monsterAnimator != null) monsterAnimator.gameObject.SetActive(false);
        if (sceneDestructionEffect != null) sceneDestructionEffect.SetActive(false);
    }

    public void StartCalmDialogue()
    {
        currentSentences = calmSentences;
        currentPortraits = calmPortraits;
        index = 0;
        isPanicMode = false;
        SetPanelVisible(true);
        StartCoroutine(TypeSentence(currentSentences[index]));
    }

    // --- УПРАВЛЕНИЕ ТРЯСКОЙ ---
    IEnumerator ContinuousShake(float duration)
    {
        isShaking = true;
        float elapsed = 0f;
        while (elapsed < duration && isShaking)
        {
            // Нарастание силы тряски от 0.5 до 3.0
            impulseSource.m_ImpulseDefinition.m_AmplitudeGain = Mathf.Lerp(0.5f, 3.0f, elapsed / duration);
            impulseSource.GenerateImpulse();
            elapsed += 0.1f;
            yield return new WaitForSeconds(0.1f);
        }
        isShaking = false;
    }

    // --- ОСНОВНАЯ ЛОГИКА ---
    public void OnClickContinue()
    {
        if (isTyping || isWaitingForMonster) return;

        index++;

        if (index < currentSentences.Count)
        {
            StartCoroutine(TypeSentence(currentSentences[index]));
        }
        else
        {
            SetPanelVisible(false);
            
            if (!isPanicMode) StartCoroutine(MonsterArrivalSequence());
            else StartCoroutine(FinalDestruction());
        }
    }

    IEnumerator TypeSentence(string text)
    {
        isTyping = true;
        dialogueText.text = "";
        
        if (portraitImage != null && currentPortraits != null && index < currentPortraits.Count)
            portraitImage.sprite = currentPortraits[index];

        foreach (char c in text)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(0.05f);
        }
        isTyping = false;
    }

    void SetPanelVisible(bool visible)
    {
        if (panelCanvasGroup != null)
        {
            panelCanvasGroup.alpha = visible ? 1 : 0;
            panelCanvasGroup.blocksRaycasts = visible;
        }
    }

    IEnumerator MonsterArrivalSequence()
    {
        isWaitingForMonster = true;
        
        // Запускаем тряску на 5 секунд перед появлением
        StartCoroutine(ContinuousShake(5.0f));
        yield return new WaitForSeconds(5.0f);

        // Появление монстра
        if (monsterAnimator != null)
        {
            monsterAnimator.gameObject.SetActive(true);
            monsterAnimator.SetBool("isRising", true);
            
            yield return new WaitForSeconds(1.0f);
            monsterAnimator.SetBool("isRising", false);
        }
        
        // Переход к панике
        isPanicMode = true;
        currentSentences = panicSentences;
        currentPortraits = panicPortraits;
        index = 0;
        
        SetPanelVisible(true);
        isWaitingForMonster = false;
        StartCoroutine(TypeSentence(currentSentences[index]));
    }

    IEnumerator FinalDestruction()
    {
        // Финальный мощный импульс
        isShaking = true;
        if (impulseSource != null)
        {
            impulseSource.m_ImpulseDefinition.m_AmplitudeGain = 5.0f;
            impulseSource.GenerateImpulse();
        }

        if (sceneDestructionEffect != null) 
        {
            sceneDestructionEffect.SetActive(true);
            Animator anim = sceneDestructionEffect.GetComponent<Animator>();
            if (anim != null) anim.SetTrigger("PlayFade");
        }
        
        yield return new WaitForSeconds(2f); 
        
        isShaking = false;
        SceneManager.LoadScene("MyRoom");
    }
}