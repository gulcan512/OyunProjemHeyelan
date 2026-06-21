using UnityEngine;

public class ButtonSes : MonoBehaviour
{
    public AudioClip sesClip;

    public void SesOynat()
    {
        AudioSource.PlayClipAtPoint(sesClip, Camera.main.transform.position);
    }
}