using UnityEngine;
using System.Collections;

public class RoomStarter : MonoBehaviour
{
    IEnumerator Start()
    {
        // Ждём пока Firebase загрузит день
        yield return new WaitForSeconds(0.8f);

        if (DayDirector.Instance != null)
            DayDirector.Instance.StartCurrentDay();
        else
            Debug.LogError("DayDirector не найден!");
    }
}