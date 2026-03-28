using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float mouseSensitivity = 2f;
    public GameObject wavePrefab; // Сюда мы положим нашу волну

    private float verticalLookRotation;

    void Start()
    {
        // Прячем и блокируем курсор мыши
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
        verticalLookRotation = Mathf.Clamp(verticalLookRotation, -90f, 90f); // чтобы не сломать шею
        Camera.main.transform.localEulerAngles = Vector3.right * verticalLookRotation;

        // Клик левой кнопкой мыши для запуска эхолокации
        if (Input.GetMouseButtonDown(0))
        {
            // Создаем волну в позиции игрока
            Instantiate(wavePrefab, transform.position, Quaternion.identity);
        }
    }
}