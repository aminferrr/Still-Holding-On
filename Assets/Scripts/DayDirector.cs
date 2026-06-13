using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class DayDirector : MonoBehaviour
{
    public static DayDirector Instance;

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else Destroy(gameObject);
    }

    // Вызывается при загрузке MyRoom — запускает нужный день
    public void StartCurrentDay()
    {
        int day = GameManager.Instance.currentDay;
        Debug.Log($"[DAY DIRECTOR] Запускаю день {day}");

        switch (day)
        {
            case 1: StartCoroutine(Day1()); break;
            case 2: StartCoroutine(Day2()); break;
            case 3: StartCoroutine(Day3()); break;
            case 4: StartCoroutine(Day4()); break;
            default: StartCoroutine(DefaultDay()); break;
        }
    }

    // ===== ДЕНЬ 1 — Мусорный монстр =====
    IEnumerator Day1()
    {
        var sc = FindObjectOfType<ScenarioController>();
        if (sc != null) sc.enabled = true;
        yield return null;
    }

    // ===== ДЕНЬ 2 — Ванная открыта =====
    IEnumerator Day2()
    {
        // Открыть дверь в ванную
        var doors = FindObjectsOfType<DoorAccess>();
        foreach (var door in doors)
            if (door.sceneName == "Bathroom")
                door.requiredDay = 2;

        // Диалог при пробуждении
        yield return new WaitForSeconds(1f);
        var dm = FindObjectOfType<RoomDialogueManager>();
        if (dm != null)
        {
            bool done = false;
            dm.StartDialogue(
                new System.Collections.Generic.List<string>
                {
                    "Второй день...",
                    "Кажется, можно зайти в ванную.",
                    "Надо умыться."
                },
                new System.Collections.Generic.List<Sprite>(),
                () => { done = true; }
            );
            while (!done) yield return null;
        }

        // День 2 без монстра — просто исследование
        DatabaseManager.Instance.SaveTaskStatus(true); // можно сразу лечь
        Debug.Log("[ДЕНЬ 2] Можно идти в ванную или лечь спать.");
    }

    // ===== ДЕНЬ 3 — Компьютер =====
    IEnumerator Day3()
    {
        yield return new WaitForSeconds(1f);

        var dm = FindObjectOfType<RoomDialogueManager>();
        if (dm != null)
        {
            bool done = false;
            dm.StartDialogue(
                new System.Collections.Generic.List<string>
                {
                    "День 3.",
                    "На столе мигает монитор.",
                    "Надо что-то сделать с этим..."
                },
                new System.Collections.Generic.List<Sprite>(),
                () => { done = true; }
            );
            while (!done) yield return null;
        }

        // Активировать компьютер
        var computer = FindObjectOfType<ComputerInteraction>();
        if (computer != null) computer.enabled = true;
    }

    // ===== ДЕНЬ 4 — Карта квартиры =====
    IEnumerator Day4()
    {
        yield return new WaitForSeconds(1f);

        var dm = FindObjectOfType<RoomDialogueManager>();
        if (dm != null)
        {
            bool done = false;
            dm.StartDialogue(
                new System.Collections.Generic.List<string>
                {
                    "День 4.",
                    "Кажется, я готова выйти из комнаты.",
                    "Надо посмотреть что там..."
                },
                new System.Collections.Generic.List<Sprite>(),
                () => { done = true; }
            );
            while (!done) yield return null;
        }

        // Открыть дверь в коридор
        var doors = FindObjectsOfType<DoorAccess>();
        foreach (var door in doors)
            if (door.sceneName == "ApartmentMap")
                door.requiredDay = 4;

        DatabaseManager.Instance.SaveTaskStatus(true);
    }

    IEnumerator DefaultDay()
    {
        DatabaseManager.Instance.SaveTaskStatus(true);
        yield return null;
    }
}