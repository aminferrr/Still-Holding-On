using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BathroomScenario : MonoBehaviour
{
    [Header("Настройки сцены")]
    public GameObject reflectionImage;

    [Header("Капча")]
    public GameObject captchaPanel;

    [Header("Диалог")]
    public List<string> bathroomSentences;
    public List<Sprite> bathroomPortraits;

    private bool isPlayed = false;

    IEnumerator Start()
    {
        yield return new WaitForSeconds(1f);

        if (GameManager.Instance.currentDay == 2)
        {
            Debug.Log("[ВАННАЯ] День 2");

            yield return new WaitForSeconds(10f);

            StartBathroomScenario();
        }
    }

    public void StartBathroomScenario()
    {
        if (isPlayed)
            return;

        StartCoroutine(ScenarioRoutine());
    }

    IEnumerator ScenarioRoutine()
    {
        isPlayed = true;

        if (reflectionImage != null)
            reflectionImage.SetActive(true);

        yield return new WaitForSeconds(0.5f);

        bool dialogueDone = false;

        RoomDialogueManager.Instance.StartDialogue(
            bathroomSentences,
            bathroomPortraits,
            () => dialogueDone = true);

        yield return new WaitUntil(() => dialogueDone);

        if (captchaPanel != null)
        {
            captchaPanel.SetActive(true);

            Debug.Log(
                "[ВАННАЯ] Панель капчи открыта");
        }
    }
}