
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SomPlayer : MonoBehaviour
{
    [Header("Configuração")]
    private AudioSource audioSource;
    private AudioSource audioPassos;

    [Header("Combate")]
    public AudioClip somAtaque1;
    [Range(0f, 1f)] public float volumeAtaque1 = 1f;

    public AudioClip somAtaque2;
    [Range(0f, 1f)] public float volumeAtaque2 = 1f;

    public AudioClip somAtaque3;
    [Range(0f, 1f)] public float volumeAtaque3 = 1f;

    [Header("Dano recebido")]
    public AudioClip somDanoPlayer;
    [Range(0f, 1f)] public float volumeDanoPlayer = 1f;

    [Header("Escudo")]
    public AudioClip somAtivarEscudo;
    [Range(0f, 1f)] public float volumeEscudo = 1f;

    [Header("Movimentação")]
    public AudioClip somPulo;
    [Range(0f, 1f)] public float volumePulo = 1f;

    public AudioClip somQueda;
    [Range(0f, 1f)] public float volumeQueda = 1f;

    public AudioClip somPassos;
    [Range(0f, 1f)] public float volumePassos = 1f;

    [Header("Fall")]
    public AudioClip somFall;
    [Range(0f, 1f)] public float volumeFall = 1f;

    [Header("Aterrissagem")]
    public AudioClip somAterrissagem;
    [Range(0f, 1f)] public float volumeAterrissagem = 1f;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;

        audioPassos = gameObject.AddComponent<AudioSource>();

        audioPassos.playOnAwake = false;
        audioPassos.spatialBlend = 0f;

        ConfigurarMixer();
    }

    private void Start()
    {
        // Reforça a configuração após a inicialização dos objetos.
        ConfigurarMixer();
    }

    private void ConfigurarMixer()
    {
        if (AudioManager.Instance == null)
            return;

        AudioManager.Instance.ConfigurarAmbiente(audioSource);
        AudioManager.Instance.ConfigurarAmbiente(audioPassos);
    }

    public void TocarSom(AudioClip som, float volume)
    {
        if (som != null)
            audioSource.PlayOneShot(som, volume);
    }

    public void TocarAtaque1() => TocarSom(somAtaque1, volumeAtaque1);
    public void TocarAtaque2() => TocarSom(somAtaque2, volumeAtaque2);
    public void TocarAtaque3() => TocarSom(somAtaque3, volumeAtaque3);

    public void TocarDano() => TocarSom(somDanoPlayer, volumeDanoPlayer);

    public void TocarEscudo() => TocarSom(somAtivarEscudo, volumeEscudo);

    public void TocarPulo() => TocarSom(somPulo, volumePulo);
    public void TocarQueda() => TocarSom(somQueda, volumeQueda);

    public void TocarPassos()
    {
        if (somPassos != null && !audioPassos.isPlaying)
            audioPassos.PlayOneShot(somPassos, volumePassos);
    }

    public void PararSomPassos()
    {
        audioPassos.Stop();
    }

    public void TocarFall() => TocarSom(somFall, volumeFall);

    public void TocarAterrissagem() => TocarSom(somAterrissagem, volumeAterrissagem);
}
