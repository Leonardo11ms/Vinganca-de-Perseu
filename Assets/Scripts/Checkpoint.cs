
using UnityEngine;
using System.Collections;

public class Checkpoint : MonoBehaviour
{
    [Header("Animator")]
    public Animator animator;

    [Header("Canvas")]
    public GameObject canvasCheckpoint;
    public GameObject checkpointBackground;
    public GameObject conteudoMensagem;

    [Header("Configurações")]
    public int numeroFase = 1;
    public string identificadorCheckpoint;
    public float tempoMensagem = 2f;

    private bool ativado;

    void Start()
    {
        int slot = PlayerPrefs.GetInt("SlotAtual", 0);

        if (slot >= 1 && slot <= 3)
        {
            string chave = "Slot_" + slot + "_Checkpoint_"
                + identificadorCheckpoint + "_";

            int faseSalva = PlayerPrefs.GetInt(chave + "Fase", -1);

            ativado =
                PlayerPrefs.GetInt(chave + "Ativado", 0) == 1 &&
                faseSalva == numeroFase;
        }

        // Restaura a animação caso o checkpoint já tenha sido ativado.
        if (ativado && animator != null)
        {
            animator.Play("Base Layer.Active", 0, 0f);
        }

        if (canvasCheckpoint != null)
            canvasCheckpoint.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || ativado)
            return;

        int slot = PlayerPrefs.GetInt("SlotAtual", 0);

        if (slot < 1 || slot > 3)
            return;

        if (string.IsNullOrWhiteSpace(identificadorCheckpoint))
            return;

        ativado = true;

        NewMonoBehaviourScript jogador =
            other.GetComponentInParent<NewMonoBehaviourScript>();

        Vector3 posicao = other.transform.position;

        string chave = "Slot_" + slot + "_Checkpoint_"
            + identificadorCheckpoint + "_";

        PlayerPrefs.SetString(
            "Slot_" + slot + "_UltimoCheckpoint",
            identificadorCheckpoint
        );

        PlayerPrefs.SetFloat(chave + "X", posicao.x);
        PlayerPrefs.SetFloat(chave + "Y", posicao.y);
        PlayerPrefs.SetFloat(chave + "Z", posicao.z);

        PlayerPrefs.SetInt(chave + "Ativado", 1);
        PlayerPrefs.SetInt(chave + "Fase", numeroFase);

        PlayerPrefs.SetInt("Slot_" + slot + "_Fase", numeroFase);

        PlayerPrefs.Save();

        if (animator != null)
            animator.Play("Base Layer.Activate", 0, 0f);

        if (canvasCheckpoint != null &&
            checkpointBackground != null &&
            conteudoMensagem != null)
        {
            StartCoroutine(MostrarMensagem(jogador));
        }
    }

    IEnumerator MostrarMensagem(NewMonoBehaviourScript jogador)
    {
        if (jogador != null)
            jogador.BloquearInputs(true);

        canvasCheckpoint.SetActive(true);
        checkpointBackground.SetActive(true);
        conteudoMensagem.SetActive(true);

        yield return new WaitForSeconds(tempoMensagem);

        canvasCheckpoint.SetActive(false);

        if (jogador != null)
            jogador.BloquearInputs(false);
    }
}
