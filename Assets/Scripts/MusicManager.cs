using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public AudioSource audioSource;

    void Awake()
    {
        DontDestroyOnLoad(gameObject);

        float volume = PlayerPrefs.GetFloat("Volume", 1f);
        audioSource.volume = volume;
    }

    void Start()
    {
        if (!audioSource.isPlaying)
            audioSource.Play();
    }
}
