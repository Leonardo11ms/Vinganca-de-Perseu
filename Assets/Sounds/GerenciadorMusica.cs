
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class GerenciadorMusica : MonoBehaviour
{
    public static GerenciadorMusica instancia;

    [Header("Trilha sonora inicial")]
    public AudioClip musicaInicial;

    private AudioSource audioSource;

    void Awake()
    {
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        instancia = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ConfigurarMusica(audioSource);
        }

        audioSource.clip = musicaInicial;
        audioSource.loop = true;

        if (musicaInicial != null)
            audioSource.Play();
    }

    public void TrocarMusica(AudioClip novaMusica)
    {
        if (novaMusica == null || audioSource.clip == novaMusica)
            return;

        audioSource.Stop();
        audioSource.clip = novaMusica;
        audioSource.Play();
    }

    public void PararMusica()
    {
        audioSource.Stop();
    }
}
