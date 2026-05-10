using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
    [Header("Takip ve Omuz Ayarları")]
    public Transform target;
    public Vector3 offset = new Vector3(0.7f, 1.5f, -2.5f); // Karakterin sağ omzunun biraz arkası
    public float lookSpeed = 2f; // Yukarı/Aşağı bakış hassasiyeti

    [Header("Nişan Alma (Zoom) Ayarları")]
    public float normalFOV = 60f;
    public float aimFOV = 30f;
    public float zoomSpeed = 10f;

    private Camera cam;
    private float pitch = 0f; // Yukarı/Aşağı ekseni tutacağımız açı

    void Start()
    {
        cam = GetComponent<Camera>();
    }

    void Update()
    {
        HandleZoom();
        HandleMouseLook();
    }

    void LateUpdate()
    {
        if (target != null)
        {
            // 1. POZİSYON: Kamerayı, karakterin baktığı yöne göre omuz offset'ine oturt
            transform.position = target.position + target.rotation * offset;

            // 2. ROTASYON: Kamera karakterin baktığı yöne baksın, ama fareyle yukarı/aşağı da bakabilsin
            transform.rotation = target.rotation * Quaternion.Euler(pitch, 0f, 0f);
        }
    }

    private void HandleZoom()
    {
        float targetFOV = Input.GetMouseButton(1) ? aimFOV : normalFOV;
        cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFOV, zoomSpeed * Time.deltaTime);
    }

    private void HandleMouseLook()
    {
        // Farenin dikey (Y) hareketini al. Ters hareket etmesini önlemek için eksi koyuyoruz.
        float mouseY = Input.GetAxis("Mouse Y") * lookSpeed;
        pitch -= mouseY;

        // Kafayı boyundan kırmamak için bakış açısını sınırla (-35 derece üst, 60 derece alt)
        pitch = Mathf.Clamp(pitch, -35f, 60f);
    }
}