using UnityEngine;
using TMPro; // Modern UI kütüphanesi

public class GameManager : MonoBehaviour
{
    // Singleton Yapısı: Diğer scriptlerin buraya kolayca erişmesini sağlar (Bağımlılık Enjeksiyonu alternatifi)
    public static GameManager Instance;

    [Header("UI Bağlantıları (View)")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timeText;
    public GameObject gameOverPanel;
    public TextMeshProUGUI finalScoreText;

    [Header("Oyun Ayarları (Model)")]
    public float gameTime = 60f; // 60 saniye süre
    private int currentScore = 0;
    private bool isGameOver = false;

    void Awake()
    {
        // Temiz mimari: Sahnede sadece bir tane GameManager olduğundan emin ol
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        gameOverPanel.SetActive(false);
        Time.timeScale = 1f; // Zamanı normal hızda başlat
        UpdateUI();
    }

    void Update()
    {
        if (isGameOver) return;

        // Süreyi her karede geriye sayma
        gameTime -= Time.deltaTime;

        if (gameTime <= 0)
        {
            gameTime = 0;
            EndGame(); // Gecikmeli/Zamanlanmış işlemin sonu
        }

        UpdateUI();
    }

    // Dışarıdan tetiklenecek public metot
    public void AddScore()
    {
        if (isGameOver) return;
        currentScore += 10; // Her balık 10 puan
        UpdateUI();
    }

    private void UpdateUI()
    {
        // Flutter'daki setState mantığı: Veriyi UI'a bağla
        scoreText.text = "Puan: " + currentScore;
        timeText.text = "Süre: " + Mathf.CeilToInt(gameTime).ToString() + "s";
    }

    private void EndGame()
    {
        isGameOver = true;
        Time.timeScale = 0f; // Zamanı dondur (Fizik, karakter ve mızrak hareketleri tamamen durur)

        // Bitiş ekranını aktif et ve veriyi bas
        gameOverPanel.SetActive(true);
        finalScoreText.text = "SÜRE BİTTİ!\nToplam Puan: " + currentScore;

        // Yeniden menüye dönmek veya çıkmak için fare imlecini görünür yap
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}