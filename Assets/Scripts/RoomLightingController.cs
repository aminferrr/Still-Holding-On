using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomLightingController : MonoBehaviour
{
    public GameObject dayBackground;
    public GameObject nightBackground;

    void Start()
    {
        // Проверяем статус из DatabaseManager
        if (DatabaseManager.Instance.isTaskCompleted)
        {
            dayBackground.SetActive(false);
            nightBackground.SetActive(true);
        }
        else
        {
            dayBackground.SetActive(true);
            nightBackground.SetActive(false);
        }
    }
}