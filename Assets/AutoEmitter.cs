using UnityEngine;

public class AutoEmitter : MonoBehaviour
{
    public GameObject wavePrefab;
    public float emitInterval = 1f; // Раз в сколько секунд испускать волну
    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= emitInterval)
        {
            Instantiate(wavePrefab, transform.position, Quaternion.identity);
            timer = 0;
        }
    }
}