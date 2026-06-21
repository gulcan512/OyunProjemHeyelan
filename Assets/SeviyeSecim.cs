using UnityEngine;
using UnityEngine.SceneManagement;

public class SeviyeSecim : MonoBehaviour
{
    public void KolayOyna()
    {
        GameManager.secilenSeviye = 1;
        SceneManager.LoadScene("SampleScene");
    }

    public void OrtaOyna()
    {
        GameManager.secilenSeviye = 2;
        SceneManager.LoadScene("SampleScene");
    }

    public void ZorOyna()
    {
        GameManager.secilenSeviye = 3;
        SceneManager.LoadScene("SampleScene");
    }
}