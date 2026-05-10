using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    public float moveSpeed = 5f;
    public float turnSpeed = 300f;

    [Header("Mızrak Fırlatma Ayarları")]
    public GameObject spearPrefab;
    public Transform throwPoint;
    public float throwForce = 25f;

    private Rigidbody rb;
    private Animator anim; // YENİ: Animasyon yöneticimiz
    private Vector3 movementInput;
    private float mouseX;
    private bool shouldThrow = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // YENİ: Karakterin modelindeki (alt objesindeki) Animator'ü bul ve al
        anim = GetComponentInChildren<Animator>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        movementInput = (transform.right * horizontal + transform.forward * vertical).normalized;
        mouseX = Input.GetAxis("Mouse X") * turnSpeed * Time.deltaTime;

        // YENİ: Karakterin hareket büyüklüğünü (magnitude) Animator'deki "Speed" değişkenine gönder (0 ile 1 arası değer)
        if (anim != null)
        {
            anim.SetFloat("Speed", movementInput.magnitude);
        }

        if (Input.GetMouseButtonDown(0))
        {
            shouldThrow = true;
        }
    }

    void FixedUpdate()
    {
        MovePlayer();
        RotatePlayer();

        if (shouldThrow)
        {
            ThrowSpear();
            shouldThrow = false;
        }
    }

    private void MovePlayer()
    {
        if (movementInput.magnitude >= 0.1f)
        {
            Vector3 targetPosition = rb.position + movementInput * moveSpeed * Time.fixedDeltaTime;
            rb.MovePosition(targetPosition);
        }
    }

    private void RotatePlayer()
    {
        Quaternion turnRotation = Quaternion.Euler(0f, mouseX, 0f);
        rb.MoveRotation(rb.rotation * turnRotation);
    }

    private void ThrowSpear()
    {
        // YENİ: Fırlatma animasyonunu tetikle (View güncellemesi)
        if (anim != null)
        {
            anim.SetTrigger("Throw");
        }

        // Fırlatma fiziği (Model işlemi)
        Quaternion horizontalRotation = throwPoint.rotation * Quaternion.Euler(90f, 0f, 0f);
        GameObject newSpear = Instantiate(spearPrefab, throwPoint.position, horizontalRotation);
        Rigidbody spearRb = newSpear.GetComponent<Rigidbody>();
        spearRb.AddForce(throwPoint.forward * throwForce, ForceMode.Impulse);
    }
}