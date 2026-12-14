
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Mixer")]
    public AudioMixer mixer;

    [Header("Grupos")]
    public AudioMixerGroup grupoInterface;
    public AudioMixerGroup grupoAmbiente;
    public AudioMixerGroup grupoMusica;

    private const string GERAL = "VolumeGeral";
    private const string INTERFACE = "VolumeInterface";
    private const string AMBIENTE = "VolumeAmbiente";
    private const string MUSICA = "VolumeMusica";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        AplicarVolumesSalvos();
    }

    private void AplicarVolumesSalvos()
    {
        DefinirVolume(GERAL, PlayerPrefs.GetFloat(GERAL, 1f));
        DefinirVolume(INTERFACE, PlayerPrefs.GetFloat(INTERFACE, 1f));
        DefinirVolume(AMBIENTE, PlayerPrefs.GetFloat(AMBIENTE, 1f));
        DefinirVolume(MUSICA, PlayerPrefs.GetFloat(MUSICA, 1f));
    }

    public void AlterarVolumeGeral(float valor)
    {
        AlterarVolume(GERAL, valor);
    }

    public void AlterarVolumeInterface(float valor)
    {
        AlterarVolume(INTERFACE, valor);
    }

    public void AlterarVolumeAmbiente(float valor)
    {
        AlterarVolume(AMBIENTE, valor);
    }

    public void AlterarVolumeMusica(float valor)
    {
        AlterarVolume(MUSICA, valor);
    }

    private void AlterarVolume(string parametro, float valor)
    {
        valor = Mathf.Clamp01(valor);

        PlayerPrefs.SetFloat(parametro, valor);
        DefinirVolume(parametro, valor);

        PlayerPrefs.Save();
    }

    private void DefinirVolume(string parametro, float valor)
    {
        if (mixer == null)
            return;

        float decibeis = valor <= 0.0001f
            ? -80f
            : Mathf.Log10(valor) * 20f;

        mixer.SetFloat(parametro, decibeis);
    }

    public float ObterVolumeGeral()
    {
        return PlayerPrefs.GetFloat(GERAL, 1f);
    }

    public float ObterVolumeInterface()
    {
        return PlayerPrefs.GetFloat(INTERFACE, 1f);
    }

    public float ObterVolumeAmbiente()
    {
        return PlayerPrefs.GetFloat(AMBIENTE, 1f);
    }

    public float ObterVolumeMusica()
    {
        return PlayerPrefs.GetFloat(MUSICA, 1f);
    }

    // DIRECIONAR AUDIOSOURCES AUTOMATICAMENTE

    public void ConfigurarInterface(AudioSource audio)
    {
        if (audio != null && grupoInterface != null)
            audio.outputAudioMixerGroup = grupoInterface;
    }

    public void ConfigurarAmbiente(AudioSource audio)
    {
        if (audio != null && grupoAmbiente != null)
            audio.outputAudioMixerGroup = grupoAmbiente;
    }

    public void ConfigurarMusica(AudioSource audio)
    {
        if (audio != null && grupoMusica != null)
            audio.outputAudioMixerGroup = grupoMusica;
    }

    // REPRODUZIR SONS

    public void TocarInterface(AudioClip clip, Vector3 posicao, float volume = 1f)
    {
        TocarSom(clip, posicao, volume, grupoInterface);
    }

    public void TocarAmbiente(AudioClip clip, Vector3 posicao, float volume = 1f)
    {
        TocarSom(clip, posicao, volume, grupoAmbiente);
    }

    public void TocarMusica(AudioClip clip, float volume = 1f)
    {
        if (clip == null || grupoMusica == null)
            return;

        GameObject objeto = new GameObject("MusicaAudio");
        objeto.transform.SetParent(transform);

        AudioSource audio = objeto.AddComponent<AudioSource>();
        audio.outputAudioMixerGroup = grupoMusica;
        audio.clip = clip;
        audio.volume = volume;
        audio.loop = true;
        audio.Play();
    }

    private void TocarSom(
        AudioClip clip,
        Vector3 posicao,
        float volume,
        AudioMixerGroup grupo)
    {
        if (clip == null || grupo == null)
            return;

        GameObject objeto = new GameObject("SomTemporario");
        objeto.transform.position = posicao;

        AudioSource audio = objeto.AddComponent<AudioSource>();
        audio.outputAudioMixerGroup = grupo;
        audio.clip = clip;
        audio.volume = volume;
        audio.spatialBlend = 0f;
        audio.Play();

        Destroy(objeto, clip.length + 0.1f);
    }
}
