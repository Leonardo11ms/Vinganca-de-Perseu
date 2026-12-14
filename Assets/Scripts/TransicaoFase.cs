
using UnityEngine;
using UnityEngine.SceneManagement;

public class TransicaoFase : MonoBehaviour
{
    public string nomeCena = "Fase2";
    public int numeroFase = 2;

    private bool jaTransicionou;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (jaTransicionou || !other.CompareTag("Player"))
            return;

        jaTransicionou = true;

        SlotCampanha.SalvarFase(numeroFase);
        SceneManager.LoadScene(nomeCena);
    }
}
