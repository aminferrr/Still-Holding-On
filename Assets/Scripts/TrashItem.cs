using UnityEngine;
using System.Collections;

public class TrashItem : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(CheckDayAndDestroy());
    }

    IEnumerator CheckDayAndDestroy()
    {
        // Ждем небольшое время, чтобы GameManager успел получить данные из Firebase
        // 0.5 - 1 секунда обычно достаточно для получения ответа от Firebase
        yield return new WaitForSeconds(1f);

        if (GameManager.Instance != null && GameManager.Instance.currentDay > 1)
        {
            gameObject.SetActive(false); 
        }
    }
}