using UnityEngine;
public class HeyelanBaslat : MonoBehaviour
{
    [Header("Mevcut Taslar")]
    public Rigidbody[] taslar;
    [Header("Spawn Sistemi")]
    public GameObject tasPrefab;
    public Transform[] spawnNoktalari;
    public int herNoktadanKacTas = 5;
    [Header("Excavator")]
    public GameObject excavator;
    [Header("Kamera")]
    public Transform kamera;
    public Transform kameraHedefi;
    [Header("Uyari")]
    public GameObject uyariPanel;
    [Header("Ses")]
    public AudioClip heyelanSesi;
    private AudioSource audioSource;
    private bool heyelanBasladi = false;
    private int toplamTasSayisi = 0;
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (GameManager.secilenSeviye == 1)
            herNoktadanKacTas = 3;
        else if (GameManager.secilenSeviye == 2)
            herNoktadanKacTas = 6;
        else if (GameManager.secilenSeviye == 3)
            herNoktadanKacTas = 10;
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !heyelanBasladi)
        {
            heyelanBasladi = true;
            HeyelaniBaslat();
        }
    }
    void HeyelaniBaslat()
    {
        if (heyelanSesi != null)
            audioSource.PlayOneShot(heyelanSesi);
        foreach (Rigidbody tas in taslar)
        {
            tas.useGravity = true;
        }
        StartCoroutine(TaslariSpawnEt());
    }
    System.Collections.IEnumerator TaslariSpawnEt()
    {
        for (int i = 0; i < herNoktadanKacTas; i++)
        {
            foreach (Transform nokta in spawnNoktalari)
            {
                Vector3 rastgeleOffset = new Vector3(
                    Random.Range(-0.5f, 0.5f),
                    Random.Range(0f, 1f),
                    Random.Range(-0.5f, 0.5f)
                );
                GameObject yeniTas = Instantiate(tasPrefab, nokta.position + rastgeleOffset, Random.rotation);
                Rigidbody rb = yeniTas.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.useGravity = true;
                    rb.AddForce(Vector3.down * 3f + transform.forward * 2f, ForceMode.Impulse);
                }
            }
            yield return new WaitForSeconds(0.3f);
        }
        toplamTasSayisi = herNoktadanKacTas * spawnNoktalari.Length + taslar.Length;
        yield return new WaitForSeconds(15f);
        if (uyariPanel != null)
            uyariPanel.SetActive(true);
    }
    public void Btn112Basildi()
    {
        if (uyariPanel != null)
            uyariPanel.SetActive(false);
        Invoke("SirenDurdur", 2f);
        excavator.SetActive(true);
        GameManager.Instance.OyunuBaslat(toplamTasSayisi);
        kamera.SetParent(kameraHedefi);
        kamera.localPosition = new Vector3(0, 5, -8);
        kamera.localRotation = Quaternion.Euler(20, 0, 0);
    }

    void SirenDurdur()
    {
        audioSource.Stop();
    }
}