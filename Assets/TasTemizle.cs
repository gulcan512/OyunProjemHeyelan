using UnityEngine;
public class TasTemizle : MonoBehaviour
{
    private bool temizlendi = false;
    void OnCollisionEnter(Collision collision)
    {
        if (temizlendi) return;
        GameObject carpan = collision.transform.root.gameObject;
        if (carpan.CompareTag("Excavator"))
        {
            temizlendi = true;
            GameManager.Instance.TasSilindi();
            Destroy(gameObject);
        }
    }
}