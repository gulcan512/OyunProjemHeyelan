using UnityEngine;
using UnityEngine.SceneManagement;

public class OynaButon : MonoBehaviour
{
    public void OynayaBasla()
    {
        SceneManager.LoadScene("SampleScene");
    }
}