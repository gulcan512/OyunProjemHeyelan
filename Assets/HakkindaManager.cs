using UnityEngine;
public class HakkindaManager : MonoBehaviour
{
    public GameObject hakkindaPanel;
    public GameObject nasilOynanirPanel;
    public GameObject seviyeSecimPaneli;

    public void HakkindaAc()
    {
        hakkindaPanel.SetActive(true);
    }
    public void HakkindaKapat()
    {
        hakkindaPanel.SetActive(false);
    }
    public void NasilOynanirAc()
    {
        nasilOynanirPanel.SetActive(true);
    }
    public void NasilOynanirKapat()
    {
        nasilOynanirPanel.SetActive(false);
    }
    public void SeviyeSecimAc()
    {
        seviyeSecimPaneli.SetActive(true);
    }
    public void SeviyeSecimKapat()
    {
        seviyeSecimPaneli.SetActive(false);
    }
}