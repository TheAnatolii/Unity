using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float mouseSensitivity = 2f;
    public GameObject wavePrefab; [Header("Настройки эхолокации")]
    public float clapVolume = 30f; // Громкость клика игрока

    private float verticalLookRotation;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Ходьба
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        transform.position += move * moveSpeed * Time.deltaTime;

        // Поворот камеры мышкой
        transform.Rotate(Vector3.up * Input.GetAxis("Mouse X") * mouseSensitivity);
        verticalLookRotation -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        verticalLookRotation = Mathf.Clamp(verticalLookRotation, -90f, 90f);
        Camera.main.transform.localEulerAngles = Vector3.right * verticalLookRotation;

        // Клик мышкой
        if (Input.GetMouseButtonDown(0))
        {
            GameObject newWave = Instantiate(wavePrefab, transform.position, Quaternion.identity);

            SoundWave waveScript = newWave.GetComponent<SoundWave>();
            if (waveScript != null)
            {
                waveScript.maxRadius = clapVolume; // Передаем громкость игрока
            }
        }
    }
}