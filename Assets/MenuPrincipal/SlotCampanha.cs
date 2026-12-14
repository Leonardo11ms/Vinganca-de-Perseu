
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class SlotCampanha : MonoBehaviour
{
    public int numeroSlot;
    public TMP_Text textoBotao;

    [Header("Checkpoints da campanha")]
    public string[] identificadoresCheckpoints;

    void Start()
    {
        AtualizarTexto();
    }

    void AtualizarTexto()
    {
        if (textoBotao == null)
            return;

        bool existeCampanha =
            PlayerPrefs.GetInt("Slot_" + numeroSlot + "_Criado", 0) == 1;

        textoBotao.text = existeCampanha
            ? "CARREGAR JOGO"
            : "NOVO JOGO";
    }

    public void SelecionarSlot()
    {
        string chaveCriado = "Slot_" + numeroSlot + "_Criado";
        string chaveFase = "Slot_" + numeroSlot + "_Fase";

        bool existeCampanha = PlayerPrefs.GetInt(chaveCriado, 0) == 1;

        PlayerPrefs.SetInt("SlotAtual", numeroSlot);

        GameObject gerenciador = GameObject.Find("GerenciadorMusica");

        if (gerenciador != null)
        {
            AudioSource musica = gerenciador.GetComponent<AudioSource>();

            if (musica != null)
                musica.Stop();
        }

        if (!existeCampanha)
        {
            PlayerPrefs.SetInt(chaveCriado, 1);
            PlayerPrefs.SetInt(chaveFase, 1);

            PlayerPrefs.Save();

            SceneManager.LoadScene("Cutscene1");
            return;
        }

        PlayerPrefs.Save();

        int fase = PlayerPrefs.GetInt(chaveFase, 1);

        SceneManager.LoadScene("Fase" + fase);
    }

    public void ResetarSlot()
    {
        ResetarSlot(numeroSlot, identificadoresCheckpoints);
        AtualizarTexto();
    }

    public static void ResetarSlotAtual(string[] identificadores)
    {
        int slotAtual = PlayerPrefs.GetInt("SlotAtual", 0);

        if (slotAtual < 1 || slotAtual > 3)
            return;

        ResetarSlot(slotAtual, identificadores);
    }

    private static void ResetarSlot(int numero, string[] identificadores)
    {
        string prefixo = "Slot_" + numero + "_";

        PlayerPrefs.DeleteKey(prefixo + "Criado");
        PlayerPrefs.DeleteKey(prefixo + "Fase");
        PlayerPrefs.DeleteKey(prefixo + "UltimoCheckpoint");

        if (identificadores != null)
        {
            foreach (string identificador in identificadores)
            {
                if (string.IsNullOrWhiteSpace(identificador))
                    continue;

                string chave = prefixo + "Checkpoint_" + identificador + "_";

                PlayerPrefs.DeleteKey(chave + "X");
                PlayerPrefs.DeleteKey(chave + "Y");
                PlayerPrefs.DeleteKey(chave + "Z");
                PlayerPrefs.DeleteKey(chave + "Ativado");
                PlayerPrefs.DeleteKey(chave + "Fase");
                PlayerPrefs.DeleteKey(chave + "VidaBoss");
            }
        }

        PlayerPrefs.Save();
    }

    public static void SalvarFase(int fase)
    {
        int slotAtual = PlayerPrefs.GetInt("SlotAtual", 0);

        if (slotAtual < 1 || slotAtual > 3)
            return;

        PlayerPrefs.SetInt("Slot_" + slotAtual + "_Fase", fase);
        PlayerPrefs.Save();
    }
}
