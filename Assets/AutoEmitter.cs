using UnityEngine;

public class AutoEmitter : MonoBehaviour
{
    public GameObject wavePrefab;
    public float emitInterval = 3f;

    [Header("Настройки звука")]
    public float volume = 15f; // Громкость звука (она же дальность волны)

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= emitInterval)
        {
            // Создаем волну и сохраняем её в переменную spawnedWave
            GameObject spawnedWave = Instantiate(wavePrefab, transform.position, Quaternion.identity);

            // Берем компонент SoundWave с созданной волны
            SoundWave waveScript = spawnedWave.GetComponent<SoundWave>();

            // Если скрипт найден, передаем ему нашу громкость как максимальный радиус
            if (waveScript != null)
            {
                waveScript.maxRadius = volume;
            }

            timer = 0;
        }
    }
}