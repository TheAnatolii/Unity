using UnityEngine;

public class SoundWave : MonoBehaviour
{
    public float speed = 15f;
    public float maxRadius = 30f; // Громкость

    private Material myMaterial;
    private float baseBrightness;

    void Start()
    {
        // Получаем уникальный материал этой волны
        myMaterial = GetComponent<MeshRenderer>().material;

        // Запоминаем максимальную (стартовую) яркость
        // (Можешь изменить делитель 10f, если хочешь сделать волну в целом тусклее или ярче)
        baseBrightness = maxRadius / 10f;
    }

    void Update()
    {
        transform.localScale += Vector3.one * speed * Time.deltaTime;
        float currentRadius = transform.localScale.x;

        float fade = 1f - (currentRadius / maxRadius);

        float currentBrightness = baseBrightness * fade;
        myMaterial.SetFloat("_WaveIntensity", currentBrightness);

        if (currentRadius > maxRadius)
        {
            Destroy(gameObject);
        }
    }
}