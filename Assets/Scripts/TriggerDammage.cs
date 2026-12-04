
using UnityEngine;

public class TriggerDammage : MonoBehaviour
{
    [Header("Referências")]
    public HeartSystem heart;

    [Header("Dano")]
    public int dano = 1;
    public float tempoDano = 1f;

    [Header("Knockback")]
    public float forcaHorizontal = 6f;
    public float forcaVertical = 3f;
    public float duracaoKnockback = 0.25f;

    private NewMonoBehaviourScript controladorPlayer;

    private float contador;
    private bool jogadorEmContato;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        controladorPlayer =
            other.GetComponent<NewMonoBehaviourScript>();

        if (controladorPlayer == null)
        {
            controladorPlayer =
                other.GetComponentInParent<NewMonoBehaviourScript>();
        }

        if (heart == null)
            heart = other.GetComponent<HeartSystem>();

        if (heart == null)
            heart = other.GetComponentInParent<HeartSystem>();

        if (heart == null)
            return;

        jogadorEmContato = true;
        contador = 0f;

        // Executa o ataque ao encostar no jogador.
        Animator animInimigo = GetComponentInParent<Animator>();

        if (animInimigo != null)
        {
            animInimigo.SetTrigger("PlayerContact");
        }

        AplicarAcerto();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        jogadorEmContato = false;
        controladorPlayer = null;
    }

    private void Update()
    {
        if (!jogadorEmContato || heart == null)
            return;

        contador += Time.deltaTime;

        if (contador >= tempoDano)
        {
            AplicarAcerto();
            contador = 0f;
        }
    }

    private void AplicarAcerto()
    {
        if (heart == null)
            return;

        // O HeartSystem verifica se o escudo
        // está bloqueando o dano.

        heart.ReceberDano(dano);

        // Se estiver bloqueando, o knockback
        // será aplicado pela hitbox do escudo.

        if (controladorPlayer != null)
        {
            controladorPlayer.ReceberKnockback(
                transform.root.position,
                forcaHorizontal,
                forcaVertical,
                duracaoKnockback
            );
        }
    }
}
