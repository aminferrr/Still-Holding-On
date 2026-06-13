using UnityEngine;
using System.Collections;

public class CatAI : MonoBehaviour
{
    [Header("Настройки")]
    public float speed = 1.5f;
    public float waitMin = 2f;
    public float waitMax = 5f;
    public float moveRadius = 3f;

    private Rigidbody2D rb;
    private Animator animator;
    private Vector2 startPos;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        startPos = rb.position;
        StartCoroutine(WanderRoutine());
    }

    // Вызывается автоматически когда объект включается
    void OnEnable()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (animator == null) animator = GetComponent<Animator>();

        // Обновить стартовую позицию по текущему положению
        startPos = rb != null ? rb.position : (Vector2)transform.position;

        // Перезапустить блуждание
        StopAllCoroutines();
        StartCoroutine(WanderRoutine());
    }

    IEnumerator WanderRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(waitMin, waitMax));
            Vector2 target = GetRandomPoint();
            yield return StartCoroutine(MoveTo(target));
            yield return new WaitForSeconds(Random.Range(2f, 4f));
        }
    }

    Vector2 GetRandomPoint()
    {
        for (int i = 0; i < 10; i++)
        {
            Vector2 randomPoint = startPos + Random.insideUnitCircle * moveRadius;
            Collider2D hit = Physics2D.OverlapCircle(randomPoint, 0.2f);
            if (hit == null) return randomPoint;
        }
        return startPos;
    }

    IEnumerator MoveTo(Vector2 target)
    {
        float timeout = 3f;
        float elapsed = 0f;

        while (Vector2.Distance(rb.position, target) > 0.15f)
        {
            elapsed += Time.fixedDeltaTime;
            if (elapsed > timeout) break;

            Vector2 dir = (target - rb.position).normalized;
            rb.MovePosition(rb.position + dir * speed * Time.fixedDeltaTime);

            if (animator != null)
            {
                animator.SetFloat("Horizontal", dir.x);
                animator.SetFloat("Vertical", dir.y);
                animator.SetFloat("Speed", dir.magnitude);
            }

            yield return new WaitForFixedUpdate();
        }

        if (animator != null)
        {
            animator.SetFloat("Horizontal", 0);
            animator.SetFloat("Vertical", 0);
            animator.SetFloat("Speed", 0);
        }
    }
}