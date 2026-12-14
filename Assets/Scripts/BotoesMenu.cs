
using UnityEngine;
using UnityEngine.SceneManagement;

public class BotoesMenu : MonoBehaviour
{
    [Header("Nome da cena de opções")]
    public string nomeCenaOpcoes = "Opcoes";

    public void AbrirOpcoes()
    {
        SceneManager.LoadScene(nomeCenaOpcoes);
    }

    public void SairDoJogo()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
