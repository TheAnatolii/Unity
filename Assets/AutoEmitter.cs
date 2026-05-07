using UnityEngine;

public class AutoEmitter : MonoBehaviour
{
    public GameObject wavePrefab;
    public float emitInterval = 3f;

    [Header("Настройки звука")]
    public float volume = 15f; // Громкость звука (дальность волны)

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= emitInterval)
        {
            GameObject spawnedWave = Instantiate(wavePrefab, transform.position, Quaternion.identity);
            SoundWave waveScript = spawnedWave.GetComponent<SoundWave>();

            if (waveScript != null)
            {
                waveScript.maxRadius = volume;
            }

            timer = 0;
        }
    }
}