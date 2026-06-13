using UnityEngine;
using Firebase;
using Firebase.Database;
using Firebase.Extensions;
using System.Collections.Generic;

public class DatabaseManager : MonoBehaviour
{
    public static DatabaseManager Instance;
    public bool isTaskCompleted = false;

    private DatabaseReference db;
    private bool firebaseReady = false;

    // Кэш дня — для синхронного доступа
    private int cachedDay = 1;


    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitFirebase();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void InitFirebase()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            if (task.Result == DependencyStatus.Available)
            {
                db = FirebaseDatabase.DefaultInstance.RootReference;
                firebaseReady = true;
                Debug.Log("[Firebase] Подключена успешно!");

                LoadDay(day =>
                {
                    cachedDay = day;
                    // исправлено: tekushchiyDen → currentDay
                    GameManager.Instance.currentDay = day;
                    Debug.Log($"[Firebase] День загружен: {day}");
                });
            }
            else
            {
                Debug.LogError("[Firebase] Ошибка: " + task.Result);
            }
        });
    }

    // ===== ДЕНЬ =====

    // Синхронный — возвращает кэшированное значение
    public int GetDay()
    {
        return cachedDay;
    }

    // Асинхронный — загружает из Firebase
    public void LoadDay(System.Action<int> callback)
    {
        if (!firebaseReady) { callback(cachedDay); return; }
        string userId = SystemInfo.deviceUniqueIdentifier;
        db.Child("players").Child(userId).Child("day")
          .GetValueAsync().ContinueWithOnMainThread(task =>
          {
              if (task.IsCompleted && task.Result.Exists)
              {
                  cachedDay = System.Convert.ToInt32(task.Result.Value);
                  callback(cachedDay);
              }
              else
                  callback(1);
          });
    }

    public void SaveDay(int day)
    {
        cachedDay = day;
        if (!firebaseReady) return;
        string userId = SystemInfo.deviceUniqueIdentifier;
        db.Child("players").Child(userId).Child("day")
          .SetValueAsync(day).ContinueWithOnMainThread(task =>
          {
              if (task.IsCompleted)
                  Debug.Log($"[Firebase] День сохранён: {day}");
          });
    }

    // ===== РЕСУРСЫ =====
    public void SaveResources(float telo, float energia)
    {
        if (!firebaseReady) return;
        string userId = SystemInfo.deviceUniqueIdentifier;
        var data = new Dictionary<string, object>
        {
            ["telo"] = telo,
            ["energia"] = energia
        };
        db.Child("players").Child(userId).Child("resources")
          .SetValueAsync(data);
    }

    // ===== ЗАДАНИЕ =====
    public void SaveTaskStatus(bool status)
    {
        isTaskCompleted = status;
        if (!firebaseReady) return;
        string userId = SystemInfo.deviceUniqueIdentifier;
        db.Child("players").Child(userId).Child("taskCompleted")
          .SetValueAsync(status);
    }

    // ===== ОПРОСНИК =====
    public void SaveSurvey(Dictionary<string, string> answers, string ending)
    {
        if (!firebaseReady) return;
        string userId = SystemInfo.deviceUniqueIdentifier;
        var data = new Dictionary<string, object>
        {
            ["ending"] = ending,
            ["telo"] = GameManager.Instance.telo,
            ["energia"] = GameManager.Instance.energia,
            ["day"] = GameManager.Instance.currentDay,
            ["time"] = System.DateTime.UtcNow.ToString(),
            ["survey"] = answers
        };
        db.Child("players").Child(userId)
          .SetValueAsync(data).ContinueWithOnMainThread(task =>
          {
              if (task.IsCompleted)
                  Debug.Log("[Firebase] Опросник сохранён!");
          });
    }
}