
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class BotaoVoltar : MonoBehaviour
{
    private static float tempoAnterior = 1f;
    private static string cenaAnterior = "";

    public void AbrirOpcoes()
    {
        if (SceneManager.GetSceneByName("Opcoes").isLoaded)
            return;

        cenaAnterior = SceneManager.GetActiveScene().name;
        tempoAnterior = Time.timeScale;

        Time.timeScale = 0f;

        StartCoroutine(CarregarOpcoes());
    }

    private IEnumerator CarregarOpcoes()
    {
        yield return SceneManager.LoadSceneAsync("Opcoes", LoadSceneMode.Additive);

        Scene cenaOpcoes = SceneManager.GetSceneByName("Opcoes");

        if (cenaOpcoes.IsValid())
            SceneManager.SetActiveScene(cenaOpcoes);
    }

    public void VoltarOpcoes()
    {
        StartCoroutine(DescarregarOpcoes());
    }

    private IEnumerator DescarregarOpcoes()
    {
        Scene cenaOrigem = SceneManager.GetSceneByName(cenaAnterior);

        if (string.IsNullOrEmpty(cenaAnterior) || !cenaOrigem.isLoaded)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("MenuPrincipal");
            yield break;
        }

        SceneManager.SetActiveScene(cenaOrigem);

        yield return SceneManager.UnloadSceneAsync("Opcoes");

        Time.timeScale = tempoAnterior;
        cenaAnterior = "";
    }

    public void VoltarMenuPrincipal()
    {
        StartCoroutine(CarregarMenuPrincipal());
    }

    private IEnumerator CarregarMenuPrincipal()
    {
        Time.timeScale = 1f;

        if (SceneManager.GetSceneByName("Opcoes").isLoaded)
        {
            yield return SceneManager.UnloadSceneAsync("Opcoes");
        }

        yield return SceneManager.LoadSceneAsync("MenuPrincipal", LoadSceneMode.Single);

        cenaAnterior = "";
    }
}
