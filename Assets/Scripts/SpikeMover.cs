using UnityEngine;

public class SpikeMover : MonoBehaviour
{
    public float speed = 10f;
    private float leftLimit = -15f;

    private Transform player; // Ссылка на игрока
    private bool isScoreAdded = false; // Был ли уже засчитан этот шип

    void Start()
    {
        // Ищем игрока на сцене по тегу "Player"
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    void Update()
    {
        // Двигаем шип влево
        transform.Translate(Vector2.left * speed * Time.deltaTime, Space.World);

        // ПРОВЕРКА: Если игрок жив и шип улетел левее игрока по оси X
        if (!isScoreAdded && player != null && transform.position.x < player.position.x)
        {
            isScoreAdded = true;
            // Вызываем метод добавления очков у нашего менеджера
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.AddScore(1);
            }
        }

        // Если улетел за экран — удаляем
        if (transform.position.x < leftLimit)
        {
            Destroy(gameObject);
        }
    }
}