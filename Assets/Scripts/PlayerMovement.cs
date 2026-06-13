using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Настройки движения")]
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Animator animator;
    private Vector2 movement;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        // Программная настройка Rigidbody2D, чтобы персонаж не улетал
        if (rb != null)
        {
            rb.gravityScale = 0;
            rb.freezeRotation = true;
        }

        if (animator != null)
        animator.speed = 0.6f;
    }

    void Update()
    {
        // Считываем ввод пользователя
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        if (animator != null)
        {
            // Если игрок нажимает на кнопки движения
            if (movement.x != 0 || movement.y != 0) 
            {
                // Передаем направление в Blend Tree (персонаж поворачивается)
                animator.SetFloat("Horizontal", movement.x);
                animator.SetFloat("Vertical", movement.y);
                
                // Скорость больше нуля — запускаем анимацию ходьбы
                animator.SetFloat("Speed", movement.sqrMagnitude);
            }
            else 
            {
                // Скорость 0 — анимация ходьбы замирает, но взгляд (Hor/Ver) остается прежним
                animator.SetFloat("Speed", 0);
            }
        }
    }

    void FixedUpdate()
    {
        // Физическое перемещение
        rb.MovePosition(rb.position + movement.normalized * moveSpeed * Time.fixedDeltaTime);
    }

    // --- ЛОВУШКА ДЛЯ ОШИБОК ---
    
    // Этот метод просто "съедает" ошибку AnimationEvent, если она возникнет
    public void OnAnimationEvent() 
    {
        // Сюда можно добавить звук шага в будущем, если захочешь
    }

    public void OnTggerEnter(Collider other)
    {
        
    }
}