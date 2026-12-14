
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class VidaBoss : MonoBehaviour
{
    [Header("Vida do Boss")]
    public int vidaMaxima = 500;
    public int vidaAtual = 500;

    [Header("Checkpoint")]
    public string identificadorCheckpoint = "FaseFinal_CheckpointBoss";
    public int numeroFaseCheckpoint = 3;

    [Header("Barra de Vida")]
    public Slider barraVida;

    [Header("Títulos do Boss")]
    public TMP_Text[] titulosBoss;

    [Header("Efeito de dano")]
    public Color corDano = Color.red;
    public float duracaoPiscar = 0.1f;
    public int quantidadePiscadas = 2;

    [Header("Sons")]
    public AudioSource fonteAudio;
    public AudioClip somDano;
    public AudioClip somMorte;

    [Header("Colisor Físico")]
    public Collider2D colisorFisico;

    [Header("Morte")]
    public string triggerMorte = "Death";
    public float tempoParaDestruir = 3f;

    [Header("Cena Final")]
    public string nomeCenaFinal = "CutsceneFinal";
    public float tempoAteCenaFinal = 3.5f;

    private SpriteRenderer[] sprites;
    private Color[] coresOriginais;
    private Animator anim;
    private bool morreu;
    private Coroutine rotinaPiscar;

    private void Start()
    {
        vidaAtual = vidaMaxima;

        RecuperarVidaSalva();

        sprites = GetComponentsInChildren<SpriteRenderer>();
        anim = GetComponentInChildren<Animator>();

        if (fonteAudio == null)
            fonteAudio = GetComponent<AudioSource>();

        coresOriginais = new Color[sprites.Length];

        for (int i = 0; i < sprites.Length; i++)
        {
            coresOriginais[i] = sprites[i].color;
        }

        AtualizarBarraVida();
    }

    private void RecuperarVidaSalva()
    {
        int slot = PlayerPrefs.GetInt("SlotAtual", 0);

        if (slot < 1 || slot > 3)
            return;

        string chave = "Slot_" + slot + "_Checkpoint_"
            + identificadorCheckpoint + "_";

        bool checkpointAtivado =
            PlayerPrefs.GetInt(chave + "Ativado", 0) == 1;

        int faseSalva = PlayerPrefs.GetInt(chave + "Fase", -1);

        if (!checkpointAtivado ||
            faseSalva != numeroFaseCheckpoint ||
            !PlayerPrefs.HasKey(chave + "VidaBoss"))
            return;

        vidaAtual = Mathf.Clamp(
            PlayerPrefs.GetInt(chave + "VidaBoss"),
            1,
            vidaMaxima
        );
    }

    private void TocarSom(AudioClip som)
    {
        if (fonteAudio != null && som != null)
            fonteAudio.PlayOneShot(som);
    }

    public void ReceberDano(int quantidade)
    {
        if (morreu || quantidade <= 0)
            return;

        vidaAtual = Mathf.Max(0, vidaAtual - quantidade);

        AtualizarBarraVida();

        if (vidaAtual <= 0)
        {
            Morrer();
            return;
        }

        TocarSom(somDano);

        if (rotinaPiscar != null)
            StopCoroutine(rotinaPiscar);

        rotinaPiscar = StartCoroutine(PiscarDano());
    }

    private void AtualizarBarraVida()
    {
        if (barraVida != null)
        {
            barraVida.maxValue = vidaMaxima;
            barraVida.value = vidaAtual;
        }
    }

    private IEnumerator PiscarDano()
    {
        for (int i = 0; i < quantidadePiscadas; i++)
        {
            foreach (SpriteRenderer sprite in sprites)
            {
                if (sprite != null)
                    sprite.color = corDano;
            }

            yield return new WaitForSeconds(duracaoPiscar);

            RestaurarCores();

            yield return new WaitForSeconds(duracaoPiscar);
        }

        rotinaPiscar = null;
    }

    private void RestaurarCores()
    {
        for (int i = 0; i < sprites.Length; i++)
        {
            if (sprites[i] != null)
                sprites[i].color = coresOriginais[i];
        }
    }

    private void Morrer()
    {
        morreu = true;

        TocarSom(somMorte);

        if (rotinaPiscar != null)
            StopCoroutine(rotinaPiscar);

        RestaurarCores();

        if (colisorFisico != null)
            colisorFisico.enabled = false;

        if (anim != null)
            anim.SetTrigger(triggerMorte);

        MonoBehaviour[] scripts = GetComponents<MonoBehaviour>();

        foreach (MonoBehaviour script in scripts)
        {
            if (script != this)
                script.enabled = false;
        }

        if (barraVida != null)
            Destroy(barraVida.gameObject, tempoParaDestruir);

        if (titulosBoss != null)
        {
            foreach (TMP_Text titulo in titulosBoss)
            {
                if (titulo != null)
                    Destroy(titulo.gameObject, tempoParaDestruir);
            }
        }

        Destroy(
            gameObject,
            Mathf.Max(tempoParaDestruir, tempoAteCenaFinal + 0.1f)
        );

        StartCoroutine(CarregarCenaFinal());
    }

    private IEnumerator CarregarCenaFinal()
    {
        yield return new WaitForSecondsRealtime(tempoAteCenaFinal);

        SceneManager.LoadScene(nomeCenaFinal);
    }
}
