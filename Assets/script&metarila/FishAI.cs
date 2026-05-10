using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class FishAI : MonoBehaviour
{
    [Header("Yüzme Ayarları")]
    public float swimSpeed = 2f;
    public float boundaryRadius = 8f; // Balığın başlangıç noktasından ne kadar uzağa gidebileceği

    private Rigidbody rb;
    private Vector3 targetPosition;
    private Vector3 startPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        startPosition = transform.position; // Doğduğu yeri merkez kabul et

        SetRandomTarget();

        // Flutter'daki Timer.periodic veya Future.delayed mantığı gibi çalışan Coroutine başlatıyoruz
        StartCoroutine(ChangeTargetRoutine());
    }

    void FixedUpdate()
    {
        // 1. HAREKET: Fiziğe dayalı hareket (MovePosition) 
        Vector3 direction = (targetPosition - rb.position).normalized;
        Vector3 newPos = rb.position + direction * swimSpeed * Time.fixedDeltaTime;
        rb.MovePosition(newPos);

        // 2. DÖNÜŞ: Gittiği yöne doğru burnunu yumuşakça çevirme (Lerp)
        if (direction != Vector3.zero)
        {
            Quaternion toRotation = Quaternion.LookRotation(direction);
            rb.MoveRotation(Quaternion.Lerp(rb.rotation, toRotation, 3f * Time.fixedDeltaTime));
        }
    }

    private void SetRandomTarget()
    {
       // Başlangıç noktasının etrafında rastgele bir X ve Z koordinatı (Vector3) seçiyoruz 
        float randomX = Random.Range(-boundaryRadius, boundaryRadius);
        float randomZ = Random.Range(-boundaryRadius, boundaryRadius);

        // Y eksenini (derinliği) değiştirmiyoruz ki suyun üstüne çıkmasın veya dibe batmasın
        targetPosition = startPosition + new Vector3(randomX, 0f, randomZ);
    }

    private IEnumerator ChangeTargetRoutine()
    {
        // Sonsuz döngü içinde gecikmeli işlem
        while (true)
        {
            // 3 ile 6 saniye arasında rastgele bekle (Asenkron gecikme)
            yield return new WaitForSeconds(Random.Range(3f, 6f));
            SetRandomTarget(); // Süre dolunca yeni hedef belirle
        }
    }
}