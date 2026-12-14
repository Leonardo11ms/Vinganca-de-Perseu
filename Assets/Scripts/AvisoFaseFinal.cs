
using UnityEngine;
using System.Collections;
using TMPro;

public class AvisoFaseFinal : MonoBehaviour
{
    [Header("Canvas")]
    public GameObject canvasAviso;
    public TMP_Text textoPrincipal;
    public TMP_Text textoSombra;

    [Header("Player")]
    public NewMonoBehaviourScript jogador;

    [Header("Boss")]
    public MovimentoAleatorioBoss movimentoBoss;

    public bool AvisoAtivo { get; private set; } = true;

    void Start()
    {
        AvisoAtivo = true;

        Time.timeScale = 0f;

        jogador.BloquearInputs(true);

        if (movimentoBoss != null)
            movimentoBoss.PararMovimento();

        StartCoroutine(MostrarContagem());
    }

    IEnumerator MostrarContagem()
    {
        canvasAviso.SetActive(true);

        AtualizarTexto("PREPARE-SE");
        yield return new WaitForSecondsRealtime(2f);

        AtualizarTexto("3");
        yield return new WaitForSecondsRealtime(1f);

        AtualizarTexto("2");
        yield return new WaitForSecondsRealtime(1f);

        AtualizarTexto("1");
        yield return new WaitForSecondsRealtime(1f);

        canvasAviso.SetActive(false);

        jogador.BloquearInputs(false);

        if (movimentoBoss != null)
            movimentoBoss.RetomarMovimento();

        Time.timeScale = 1f;

        AvisoAtivo = false;
    }

    void AtualizarTexto(string mensagem)
    {
        textoPrincipal.text = mensagem;
        textoSombra.text = mensagem;
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}

