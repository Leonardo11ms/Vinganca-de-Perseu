
using UnityEngine;
using UnityEngine.SceneManagement;

public class ControladorCutscene : MonoBehaviour
{
    [Header("Mini cenas")]
    public GameObject[] miniCenas;

    [Header("Próxima fase")]
    public string proximaCena = "Fase1";

    [Header("Referência do botão voltar")]
    public BotaoVoltar botaoVoltar;

    [Header("Configuração da Cutscene Final")]
    public bool cutsceneFinal = false;

    [Header("Checkpoints para resetar")]
    public string[] identificadoresCheckpoints;

    private int indiceAtual = 0;

    private void Start()
    {
        MostrarMiniCena(0);
    }

    public void Avancar()
    {
        indiceAtual++;

        if (indiceAtual >= miniCenas.Length)
        {
            if (cutsceneFinal)
            {
                SlotCampanha.ResetarSlotAtual(identificadoresCheckpoints);
                SceneManager.LoadScene("MenuPrincipal");
            }
            else
            {
                SceneManager.LoadScene(proximaCena);
            }

            return;
        }

        MostrarMiniCena(indiceAtual);
    }

    public void Voltar()
    {
        if (indiceAtual > 0)
        {
            indiceAtual--;
            MostrarMiniCena(indiceAtual);
        }
        else
        {
            if (botaoVoltar != null)
                botaoVoltar.VoltarMenuPrincipal();
        }
    }

    private void MostrarMiniCena(int indice)
    {
        for (int i = 0; i < miniCenas.Length; i++)
        {
            miniCenas[i].SetActive(i == indice);
        }
    }
}
