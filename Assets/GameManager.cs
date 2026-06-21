using UnityEngine;
using TMPro;
public class GameManager : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI tasMetni;
    public TextMeshProUGUI timerMetni;
    public GameObject sonucPanel;
    public TextMeshProUGUI sonucMetni;
    public TextMeshProUGUI skorMetni;
    [Header("Ayarlar")]
    public float sure = 40f;
    [Header("Excavator")]
    public ExcavatorController excavatorController;
    [Header("Ses")]
    public AudioSource butonSesi;
    public AudioSource muzikSesi;
    public AudioClip kazanmaSesi;
    public AudioClip kaybetmeSesi;
    private int kalanTas = 0;
    private float kalanSure;
    private bool oyunBasladi = false;
    private bool oyunBitti = false;
    private int skor = 0;
    public static GameManager Instance;
    public static int secilenSeviye = 1;
    void Awake()
    {
        Instance = this;
        if (secilenSeviye == 1) sure = 35f;
        else if (secilenSeviye == 2) sure = 25f;
        else if (secilenSeviye == 3) sure = 20f;
    }
    void Start()
    {
        tasMetni.gameObject.SetActive(false);
        timerMetni.gameObject.SetActive(false);
        tasMetni.transform.parent.gameObject.SetActive(false);
    }
    void Update()
    {
        if (!oyunBasladi || oyunBitti) return;
        kalanSure -= Time.deltaTime;
        timerMetni.text = "Kalan Süre: " + Mathf.CeilToInt(kalanSure);
        if (kalanSure <= 0)
        {
            OyunKaybedildi();
        }
    }
    public void OyunuBaslat(int tasSayisi)
    {
        kalanTas = tasSayisi;
        kalanSure = sure;
        oyunBasladi = true;
        skor = 0;
        tasMetni.gameObject.SetActive(true);
        timerMetni.gameObject.SetActive(true);
        tasMetni.text = "Kalan Taş: " + kalanTas;
        timerMetni.text = "Kalan Süre: " + Mathf.CeilToInt(kalanSure);
        tasMetni.transform.parent.gameObject.SetActive(true);
        if (skorMetni != null) skorMetni.text = "SKOR: 0";
    }
    public void TasSilindi()
    {
        kalanTas--;
        skor += 5;
        tasMetni.text = "Kalan Taş: " + kalanTas;
        if (skorMetni != null) skorMetni.text = "SKOR: " + skor;
        if (kalanTas <= 0)
        {
            OyunKazanildi();
        }
    }
    void OyunKazanildi()
    {
        oyunBitti = true;
        excavatorController.enabled = false;
        excavatorController.MotorSesiniDurdur();
        sonucPanel.SetActive(true);
        sonucMetni.text = "TEBRİKLER!\nYolu açtın, köylüler güvenle\nevlerine dönebildi!\n\nHeyelan sonrası yolların\ntemizlenmesi hayat kurtarır!";
        if (skorMetni != null) skorMetni.text = "SKOR: " + skor;
        muzikSesi.clip = kazanmaSesi;
        muzikSesi.Play();
    }
    void OyunKaybedildi()
    {
        oyunBitti = true;
        excavatorController.enabled = false;
        excavatorController.MotorSesiniDurdur();
        sonucPanel.SetActive(true);
        sonucMetni.text = "SÜRE BİTTİ! Yolu açamadın,\nköylüler mahsur kaldı!\n\nHeyelanlarda yolların hızla temizlenmesi\nçok önemlidir, tekrar dene!";
        if (skorMetni != null) skorMetni.text = "SKOR: " + skor;
        muzikSesi.clip = kaybetmeSesi;
        muzikSesi.Play();
    }
    public void TekrarOyna()
    {
        if (butonSesi != null)
            butonSesi.Play();
        Invoke("SahneYukle", 0.2f);
    }
    void SahneYukle()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
    public void AnaMenuyeDon()
    {
        if (butonSesi != null)
            butonSesi.Play();
        Invoke("AnaMenuYukle", 0.2f);
    }
    void AnaMenuYukle()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("GirisEkran\u0131");
    }
}