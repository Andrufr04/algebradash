using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float jumpForce = 14f;
    public float smoothSpeed = 15f;
    public LayerMask groundLayer;

    // Новые переменные для точности
    public Transform groundCheck; // Сюда перетащим пустой объект
    public float checkRadius = 0.2f; // Радиус проверки

    private Rigidbody2D rb;
    private bool isGrounded;
    private Quaternion targetRotation;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        targetRotation = transform.rotation;
    }

    void Update()
    {
        // Проверка: находится ли точка groundCheck в круге, который касается слоя Ground
        Vector2 fixedGroundPosition = new Vector2(transform.position.x, transform.position.y - 0.65f);
        isGrounded = Physics2D.OverlapCircle(fixedGroundPosition, checkRadius, groundLayer);

        if (isGrounded)
        {
            if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

                // В GD обычно поворот на -90 градусов за прыжок
                targetRotation *= Quaternion.Euler(0, 0, -90);
            }
        }

        // Вращение работает всегда, плавно доводя куб до нужного угла
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * smoothSpeed);
    }

    // Это поможет видеть зону проверки в окне Scene (красный кружочек)
    private void OnDrawGizmos()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
        }
    }

    // Добавь этот метод внутрь класса PlayerController
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Spike"))
        {
            // Ищем на сцене GameManager и вызываем GameOver
            FindObjectOfType<GameManager>().GameOver();
        }
    }
}