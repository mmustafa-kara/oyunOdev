using UnityEngine;

public class SpearCollision : MonoBehaviour
{
    void Start()
    {
        // Temiz kod (Garbage Collection): Mızrak fırlatıldıktan 5 saniye sonra sahneyi kirletmemesi için kendini yok etsin.
        Destroy(gameObject, 5f);
    }

    // Fiziksel bir çarpışma olduğunda Unity otomatik olarak bu metodu tetikler
    void OnCollisionEnter(Collision collision)
    {
        // Eğer çarptığımız objenin etiketi "Balik" ise
        if (collision.gameObject.CompareTag("Balik"))
        {
            GameManager.Instance.AddScore();

            // 1. Balığı yok et (Avladık!)
            Destroy(collision.gameObject);

            // 2. Mızrağı da hedefe saplanmış gibi hissettirmek veya kaybetmek için yok et
            Destroy(gameObject);

            // İPUCU: Puan sistemini kurduğumuzda, "Puanı 1 artır" komutunu tam buraya yazacağız!
        }
    }
}