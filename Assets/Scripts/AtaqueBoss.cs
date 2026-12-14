
using UnityEngine;
using System.Collections;
using TMPro;

public class AtaqueBoss : MonoBehaviour
{
    [Header("Referências")]
    public Animator anim;
    public VidaBoss vidaBoss;
    public HitboxAtaqueBoss hitboxAtaque;
    public AtaqueProjetilBoss ataqueProjetil;
    public NewMonoBehaviourScript jogador;

    [Header("Sons")]
    public AudioSource fonteAudio;
    public AudioClip somAtaque;
    public AudioClip somProjetil;

    [Header("Mensagem de progresso")]
    public GameObject canvasCheckpoint;
    public GameObject checkpointBackground;
    public TMP_Text textoPrincipal;
    public TMP_Text textoSombra;
    public float tempoMensagem = 2f;

    [Header("Configuração")]
    public float intervaloAtaques = 5f;
    public int limiteVidaFase = 800;
    public int limiteVidaFase2 = 500;

    [Header("Checkpoint automático")]
    public string identificadorCheckpoint = "FaseFinal_CheckpointBoss";
    public int numeroFase = 3;

    private int contadorAtivacoes;
    private bool checkpointAtivado;

    private void Start()
    {
        if (anim == null)
            anim = GetComponent<Animator>();

        if (vidaBoss == null)
            vidaBoss = GetComponentInParent<VidaBoss>();

        if (hitboxAtaque == null)
            hitboxAtaque = GetComponentInChildren<HitboxAtaqueBoss>();

        if (ataqueProjetil == null)
            ataqueProjetil = GetComponent<AtaqueProjetilBoss>();

        if (fonteAudio == null)
            fonteAudio = GetComponent<AudioSource>();

        hitboxAtaque.DesativarHitbox();

        if (canvasCheckpoint != null)
            canvasCheckpoint.SetActive(false);

        int slot = PlayerPrefs.GetInt("SlotAtual", 0);

        if (slot >= 1 && slot <= 3)
        {
            string chave = "Slot_" + slot + "_Checkpoint_"
                + identificadorCheckpoint + "_";

            checkpointAtivado =
                PlayerPrefs.GetInt(chave + "Ativado", 0) == 1;
        }

        StartCoroutine(RotinaAtaque());
    }

    private void Update()
    {
        if (checkpointAtivado || vidaBoss == null)
            return;

        if (vidaBoss.vidaAtual > 0 &&
            vidaBoss.vidaAtual <= limiteVidaFase2)
        {
            SalvarCheckpointAutomatico();
        }
    }

    private void TocarSom(AudioClip som)
    {
        if (fonteAudio != null && som != null)
            fonteAudio.PlayOneShot(som);
    }

    private void SalvarCheckpointAutomatico()
    {
        int slot = PlayerPrefs.GetInt("SlotAtual", 0);

        if (slot < 1 || slot > 3 || jogador == null)
            return;

        checkpointAtivado = true;

        string chave = "Slot_" + slot + "_Checkpoint_"
            + identificadorCheckpoint + "_";

        Vector3 posicao = jogador.transform.position;

        PlayerPrefs.SetString(
            "Slot_" + slot + "_UltimoCheckpoint",
            identificadorCheckpoint
        );

        PlayerPrefs.SetFloat(chave + "X", posicao.x);
        PlayerPrefs.SetFloat(chave + "Y", posicao.y);
        PlayerPrefs.SetFloat(chave + "Z", posicao.z);

        PlayerPrefs.SetInt(chave + "Ativado", 1);
        PlayerPrefs.SetInt(chave + "Fase", numeroFase);

        PlayerPrefs.SetInt(
            chave + "VidaBoss",
            vidaBoss.vidaAtual
        );

        PlayerPrefs.SetInt("Slot_" + slot + "_Fase", numeroFase);

        PlayerPrefs.Save();

        StartCoroutine(MostrarProgressoSalvo());
    }

    private IEnumerator MostrarProgressoSalvo()
    {
        Time.timeScale = 0f;

        if (jogador != null)
            jogador.BloquearInputs(true);

        if (textoPrincipal != null)
            textoPrincipal.text = "PROGRESSO SALVO";

        if (textoSombra != null)
            textoSombra.text = "PROGRESSO SALVO";

        if (canvasCheckpoint != null)
            canvasCheckpoint.SetActive(true);

        if (checkpointBackground != null)
            checkpointBackground.SetActive(true);

        yield return new WaitForSecondsRealtime(tempoMensagem);

        if (canvasCheckpoint != null)
            canvasCheckpoint.SetActive(false);

        Time.timeScale = 1f;

        if (jogador != null)
            jogador.BloquearInputs(false);
    }

    private IEnumerator RotinaAtaque()
    {
        while (true)
        {
            yield return new WaitForSeconds(intervaloAtaques);

            if (vidaBoss == null || vidaBoss.vidaAtual <= 0)
                continue;

            contadorAtivacoes = 0;

            TocarSom(somAtaque);
            anim.SetTrigger("Attack");
        }
    }

    public void AtivarHitbox()
    {
        if (vidaBoss == null || vidaBoss.vidaAtual <= 0)
            return;

        contadorAtivacoes++;

        hitboxAtaque.AtivarHitbox();

        if (contadorAtivacoes != 2)
            return;

        if (vidaBoss.vidaAtual <= limiteVidaFase2)
        {
            TocarSom(somProjetil);
            ataqueProjetil.DispararLeque(4);
        }
        else if (vidaBoss.vidaAtual <= limiteVidaFase)
        {
            TocarSom(somProjetil);
            ataqueProjetil.DispararLeque(3);
        }
    }

    public void DesativarHitbox()
    {
        hitboxAtaque.DesativarHitbox();
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
