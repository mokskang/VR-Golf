using UnityEngine;

public class RegisterSFX : MonoBehaviour
{
    void Start()
    {
        AudioSource source = GetComponent<AudioSource>();
        if (source != null && AudioManager.instance != null)
            AudioManager.instance.RegisterSFXSource(source);
    }
}