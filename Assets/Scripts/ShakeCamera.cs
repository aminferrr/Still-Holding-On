using UnityEngine;
using System.Collections;

public class ShakeCamera : MonoBehaviour
{
    public float shakeDuration = 0.5f; // Сколько длится тряска
    public float shakeAmount = 0.1f;   // Сила тряски

    private Vector3 originalPos;

    void Awake()
    {
        originalPos = transform.localPosition;
    }

    public void Shake()
    {
        StartCoroutine(ShakeEffect());
    }

    IEnumerator ShakeEffect()
    {
        float elapsed = 0.0f;
        while (elapsed < shakeDuration)
        {
            float x = Random.Range(-1f, 1f) * shakeAmount;
            float y = Random.Range(-1f, 1f) * shakeAmount;

            transform.localPosition = new Vector3(originalPos.x + x, originalPos.y + y, originalPos.z);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.localPosition = originalPos; // Возвращаем камеру на место
    }
}