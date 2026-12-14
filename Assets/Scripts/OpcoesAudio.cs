
using UnityEngine;
using UnityEngine.UI;

public class OpcoesAudio : MonoBehaviour
{
    [Header("Sliders")]
    public Slider volumeGeral;
    public Slider volumeInterface;
    public Slider volumeAmbiente;
    public Slider volumeMusica;

    private void Start()
    {
        AudioManager audio = AudioManager.Instance;

        if (audio == null)
        {
            Debug.LogError("AudioManager não encontrado!");
            return;
        }

        ConfigurarSlider(volumeGeral, audio.ObterVolumeGeral(), audio.AlterarVolumeGeral);
        ConfigurarSlider(volumeInterface, audio.ObterVolumeInterface(), audio.AlterarVolumeInterface);
        ConfigurarSlider(volumeAmbiente, audio.ObterVolumeAmbiente(), audio.AlterarVolumeAmbiente);
        ConfigurarSlider(volumeMusica, audio.ObterVolumeMusica(), audio.AlterarVolumeMusica);
    }

    private void ConfigurarSlider(
        Slider slider,
        float valorInicial,
        UnityEngine.Events.UnityAction<float> callback)
    {
        if (slider == null)
            return;

        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;

        slider.onValueChanged.RemoveListener(callback);
        slider.onValueChanged.AddListener(callback);

        slider.value = valorInicial;
    }
}
