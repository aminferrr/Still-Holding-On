using UnityEngine;
using TMPro;

public class BattleManager : MonoBehaviour
{
    public enum Emotion { Happy, Sad, Angry }

    [Header("UI Ссылки")]
    public ResourceBar monsterResourceBar;
    public ResourceBar playerTeloBar;
    public ResourceBar playerEnergiaBar;
    public TextMeshProUGUI resultText;

    [Header("Кнопки")]
    public UnityEngine.UI.Button btnHappy;
    public UnityEngine.UI.Button btnSad;
    public UnityEngine.UI.Button btnAngry;
    public UnityEngine.UI.Button btnRetry; 

    private float monsterHP = 100f;
    private bool battleOver = false;

void Start()
{
   
    GameManager.Instance.telo = GameManager.Instance.maxTelo;
    GameManager.Instance.energia = GameManager.Instance.maxEnergia;
    
    monsterHP = 100f;
    if (btnRetry != null) btnRetry.gameObject.SetActive(false);
    UpdateAllBars();
}

    public void OnPlayerAttackInt(int emotionIndex)
{
    if (battleOver) return;

    Emotion chosen = (Emotion)emotionIndex;
    Emotion monsterEmotion = (Emotion)Random.Range(0, 3);
    float damage = GetDamage(chosen, monsterEmotion);

    float healTelo = 0f;
    float healEnergia = 0f;
    string effectText = "";

    switch (chosen)
{
    case Emotion.Happy:
        healEnergia = 10f; 
        effectText = "+10 Энергии";
        break;
    case Emotion.Sad:
        healTelo = 10f;
        GameManager.Instance.IzmenitEnergiu(-5f); 
        effectText = "+10 Тела, -5 Энергии";
        break;
    case Emotion.Angry:
        GameManager.Instance.IzmenitEnergiu(-15f); 
        effectText = "Чистый удар! -15 Энергии";
        break;
}

    monsterHP = Mathf.Clamp(monsterHP - damage, 0f, 100f);
    if (healTelo > 0f) GameManager.Instance.IzmenitTelo(healTelo);
    if (healEnergia > 0f) GameManager.Instance.IzmenitEnergiu(healEnergia);

    float monsterDamage = 10f;
    if (monsterHP > 0f)
        GameManager.Instance.IzmenitTelo(-monsterDamage);

    UpdateAllBars();

    string matchText = damage == 25f ? "СУПЕР УДАР!" :
                       damage == 5f  ? "Ничья"       : "Слабый удар";

    string result = $"Монстр: {monsterEmotion}\n{matchText} -{damage} урона\n{effectText}";
    ShowResult(result);

    Debug.Log($"[БОЙ] Игрок:{chosen} Монстр:{monsterEmotion} " +
              $"Урон:{damage} Тело:{GameManager.Instance.telo:F0} " +
              $"Энергия:{GameManager.Instance.energia:F0} HPмонстра:{monsterHP:F0}");

    if (monsterHP <= 0f)
    {
        battleOver = true;
        ShowResult("ПОБЕДА!");
        Debug.Log("[БОЙ] ПОБЕДА!");
        Invoke("OnVictory", 2f);
        return;
    }

    if (GameManager.Instance.telo <= 0f)
    {
        battleOver = true;
        ShowResult("Нет сил...");
        Debug.Log("[БОЙ] ПОРАЖЕНИЕ.");
        Invoke("OnDefeat", 2f);
    }
}

    float GetDamage(Emotion player, Emotion monster)
    {
        if (player == monster) return 5f; // ничья

        if ((player == Emotion.Angry  && monster == Emotion.Sad)   ||
            (player == Emotion.Sad    && monster == Emotion.Happy)  ||
            (player == Emotion.Happy  && monster == Emotion.Angry))
            return 25f; // выигрыш

        return 10f; // проигрыш
    }

    void UpdateAllBars()
    {
        monsterResourceBar.SetValue(monsterHP, 100f);
        if (playerTeloBar != null)
            playerTeloBar.SetValue(
                GameManager.Instance.telo,
                GameManager.Instance.maxTelo);
        if (playerEnergiaBar != null)
            playerEnergiaBar.SetValue(
                GameManager.Instance.energia,
                GameManager.Instance.maxEnergia);
    }

    void ShowResult(string text)
    {
        if (resultText != null) resultText.text = text;
    }

    void OnVictory()
    {
        var sc = FindObjectOfType<ScenarioController>();
        if (sc != null) sc.StartVictorySequence();
    }

void OnDefeat()
{
    // Восстанавливаем ресурсы
    GameManager.Instance.telo = 100f; 
    GameManager.Instance.energia = 100f;
    monsterHP = 100f;
    battleOver = false;
    
    // Прячем боевой интерфейс (если нужно), но показываем кнопку Retry
    // GameManager.Instance.ChangeState(GameManager.GameState.Dialogue); // По желанию
    
    if (btnRetry != null) btnRetry.gameObject.SetActive(true); // КНОПКА ПОЯВЛЯЕТСЯ
    
    ShowResult("Проиграл... Хочешь попробовать снова?");
}

public void RestartBattle()
{
    if (btnRetry != null)
        btnRetry.gameObject.SetActive(false);

    GameManager.Instance.telo =
        GameManager.Instance.maxTelo;

    GameManager.Instance.energia =
        GameManager.Instance.maxEnergia;

    battleOver = false;
    monsterHP = 100f;

    UpdateAllBars();
    ShowResult("Бой начат заново!");
}
}