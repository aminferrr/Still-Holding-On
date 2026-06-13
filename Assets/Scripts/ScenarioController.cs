using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ScenarioController : MonoBehaviour
{
    public GameObject monster;
    public GameObject cat;
    public GameObject monsterIdle;
    public GameObject monsterWithCat;

    [Header("Battle")]
    public GameObject battleUI;

    [Header("Мусор")]
    public List<GameObject> trashObjects;

    [Header("Before Monster Dialogue")]
    public List<string> beforeMonsterSentences;
    public List<Sprite> beforeMonsterPortraits;

    [Header("Battle Dialogue")]
    public List<string> battleSentences;
    public List<Sprite> battlePortraits;

    [Header("Victory Dialogue")]
    public List<string> victorySentences;
    public List<Sprite> victoryPortraits;

    [Header("Settings")]
    public float monsterSpawnDelay = 5f;

    [Header("Кот")]
    public Transform catStartPosition;

    [Header("Фоны")]
    public GameObject dayBackground;
    public GameObject nightBackground;

    [Header("Кровать")]
    public GameObject bedPrompt;

    void Start()
    {
        if (battleUI != null)
            battleUI.SetActive(false);

        if (GameManager.Instance.currentDay == 1)
        {
            if (monster != null)
                monster.SetActive(false);

            if (nightBackground != null)
                nightBackground.SetActive(false);

            if (bedPrompt != null)
                bedPrompt.SetActive(false);

            StartCoroutine(MonsterTimerCoroutine());
        }
        else
        {
            if (monster != null)
                monster.SetActive(false);

            foreach (var trash in trashObjects)
            {
                if (trash != null)
                    trash.SetActive(false);
            }
        }
    }

    IEnumerator MonsterTimerCoroutine()
    {
        yield return new WaitForSeconds(monsterSpawnDelay);

        bool dialogueFinished = false;

        RoomDialogueManager.Instance.StartDialogue(
            beforeMonsterSentences,
            beforeMonsterPortraits,
            () => dialogueFinished = true);

        while (!dialogueFinished)
            yield return null;

        if (monster != null)
            monster.SetActive(true);

        yield return StartCoroutine(MoveCatToMonster());
    }

    IEnumerator MoveCatToMonster()
    {
        while (
            cat != null &&
            Vector2.Distance(
                cat.transform.position,
                monsterIdle.transform.position) > 0.1f)
        {
            cat.transform.position =
                Vector2.MoveTowards(
                    cat.transform.position,
                    monsterIdle.transform.position,
                    2f * Time.deltaTime);

            yield return null;
        }

        cat.SetActive(false);
        monsterIdle.SetActive(false);
        monsterWithCat.SetActive(true);

        RoomDialogueManager.Instance.StartDialogue(
            battleSentences,
            battlePortraits,
            StartBattle);
    }

    void StartBattle()
    {
        if (battleUI != null)
            battleUI.SetActive(true);

        Debug.Log("[БОЙ] Начался бой");
    }

    public void StartVictorySequence()
    {
        StartCoroutine(VictoryRoutine());
    }

    IEnumerator VictoryRoutine()
    {
        if (battleUI != null)
            battleUI.SetActive(false);

        yield return new WaitForSeconds(0.5f);

        foreach (var trash in trashObjects)
        {
            if (trash != null)
                trash.SetActive(false);
        }

        yield return new WaitForSeconds(1f);

        if (monsterWithCat != null)
            monsterWithCat.SetActive(false);

        if (monsterIdle != null)
            monsterIdle.SetActive(true);

        if (cat != null)
        {
            if (catStartPosition != null)
                cat.transform.position =
                    catStartPosition.position;

            cat.SetActive(true);
        }

        yield return new WaitForSeconds(1f);

        if (victorySentences.Count > 0)
        {
            bool done = false;

            RoomDialogueManager.Instance.StartDialogue(
                victorySentences,
                victoryPortraits,
                () => done = true);

            while (!done)
                yield return null;
        }

        yield return StartCoroutine(MonsterLeaves());
    }

    IEnumerator MonsterLeaves()
    {
        if (monsterIdle != null)
        {
            float elapsed = 0f;
            Vector3 startScale =
                monsterIdle.transform.localScale;

            while (elapsed < 1f)
            {
                elapsed += Time.deltaTime;

                monsterIdle.transform.localScale =
                    Vector3.Lerp(
                        startScale,
                        Vector3.zero,
                        elapsed);

                yield return null;
            }

            monsterIdle.SetActive(false);
        }

        SwitchToNight();

        if (bedPrompt != null)
            bedPrompt.SetActive(true);
    }

    void SwitchToNight()
    {
        if (dayBackground != null)
            dayBackground.SetActive(false);

        if (nightBackground != null)
            nightBackground.SetActive(true);

        DatabaseManager.Instance.SaveTaskStatus(true);

        Debug.Log("Можно идти спать");
    }
}