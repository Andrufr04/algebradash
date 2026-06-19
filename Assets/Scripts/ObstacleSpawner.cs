using System.Collections;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject spikePrefab; // Сюда перетащим префаб шипа

    public float minSpawnDelay = 1.5f; // Минимальное время между спавном групп
    public float maxSpawnDelay = 3f;   // Максимальное время между спавном групп
    public float spikeSpacing = 0.6f;  // Расстояние между шипами внутри одной группы

    void Start()
    {
        // Запускаем бесконечный цикл спавна
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        // Небольшая задержка перед стартом игры
        yield return new WaitForSeconds(1f);

        while (true)
        {
            // Случайно выбираем количество шипов в группе (от 1 до 3 включительно)
            int spikeCount = Random.Range(1, 4);

            // Спавним выбранное количество шипов в ряд
            for (int i = 0; i < spikeCount; i++)
            {
                // Рассчитываем позицию для каждого следующего шипа в группе
                Vector3 spawnPosition = new Vector3(
                    transform.position.x + (i * spikeSpacing),
                    transform.position.y,
                    transform.position.z
                );

                Instantiate(spikePrefab, spawnPosition, Quaternion.identity);
            }

            // Ждем случайное время перед следующим спавном группы
            float randomDelay = Random.Range(minSpawnDelay, maxSpawnDelay);
            yield return new WaitForSeconds(randomDelay);
        }
    }
}