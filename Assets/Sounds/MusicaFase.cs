
using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicaFase : MonoBehaviour
{
    [Header("Configuração")]
    public AudioClip musica;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            return;

        string cenaAtual = SceneManager.GetActiveScene().name;

        if (cenaAtual == "Fase1" || cenaAtual == "Fase2")
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.ConfigurarAmbiente(audioSource);
        }
        else
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.ConfigurarMusica(audioSource);
        }
    }

    private void Start()
    {
        if (musica == null || audioSource == null)
            return;

        audioSource.clip = musica;
        audioSource.loop = true;
        audioSource.Play();
    }
}
