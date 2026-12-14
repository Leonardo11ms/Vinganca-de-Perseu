
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SomHoverBotao : MonoBehaviour, IPointerEnterHandler
{
    private static AudioSource audioSourceGlobal;

    [Header("Sons do botão")]
    public AudioClip somHover;
    public AudioClip somClique;

    private Button botao;

    private void Awake()
    {
        if (audioSourceGlobal == null)
        {
            GameObject audioUI = new GameObject("AudioUI");

            audioSourceGlobal = audioUI.AddComponent<AudioSource>();
            audioSourceGlobal.playOnAwake = false;
            audioSourceGlobal.spatialBlend = 0f;

            DontDestroyOnLoad(audioUI);
        }

        ConfigurarMixer();

        botao = GetComponent<Button>();

        if (botao != null)
        {
            botao.onClick.AddListener(TocarSomClique);
        }
    }

    private void Start()
    {
        ConfigurarMixer();
    }

    private void ConfigurarMixer()
    {
        if (audioSourceGlobal == null || AudioManager.Instance == null)
            return;

        AudioManager.Instance.ConfigurarInterface(audioSourceGlobal);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (somHover != null && audioSourceGlobal != null)
        {
            audioSourceGlobal.PlayOneShot(somHover);
        }
    }

    private void TocarSomClique()
    {
        if (somClique != null && audioSourceGlobal != null)
        {
            audioSourceGlobal.PlayOneShot(somClique);
        }
    }

    private void OnDestroy()
    {
        if (botao != null)
        {
            botao.onClick.RemoveListener(TocarSomClique);
        }
    }
}
