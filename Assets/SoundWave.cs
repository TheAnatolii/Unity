using UnityEngine;

public class SoundWave : MonoBehaviour
{
    public float speed = 15f; // Скорость расширения волны
    public float maxRadius = 30f; // Максимальный радиус, после которого волна исчезнет

    void Update()
    {
        // Расширяем сферу во все стороны
        transform.localScale += Vector3.one * speed * Time.deltaTime;

        // Удаляем, если она стала слишком большой
        if (transform.localScale.x > maxRadius)
        {
            Destroy(gameObject);
        }
    }
}