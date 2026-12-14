
using UnityEngine;
using System.Collections.Generic;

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
    private Collider2D colliderDano;

    private float contador;
    private bool jogadorEmContato;

    private HashSet<Collider2D> colisoresPlayer =
        new HashSet<Collider2D>();

    private void Awake()
    {
        colliderDano = GetComponent<Collider2D>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        IniciarContato(other);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        EncerrarContato(other);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        IniciarContato(collision.collider);
    }

    private void OnCollisionStay2D(Collision2D collision) { }

    private void OnCollisionExit2D(Collision2D collision)
    {
        EncerrarContato(collision.collider);
    }

    private void IniciarContato(Collider2D other)
    {
        if (!other.CompareTag("Player") &&
            !other.transform.root.CompareTag("Player"))
            return;

        NewMonoBehaviourScript controlador =
            other.GetComponentInParent<NewMonoBehaviourScript>();

        if (controlador == null)
            return;

        if (jogadorEmContato && controladorPlayer != controlador)
            return;

        if (!colisoresPlayer.Add(other))
            return;

        if (jogadorEmContato)
            return;

        controladorPlayer = controlador;

        if (heart == null)
            heart = controladorPlayer.GetComponent<HeartSystem>();

        if (heart == null)
            heart = controladorPlayer.GetComponentInChildren<HeartSystem>();

        if (heart == null)
            return;

        jogadorEmContato = true;
        contador = 0f;

        Animator animInimigo = GetComponentInParent<Animator>();

        if (animInimigo != null &&
            animInimigo.transform.root.CompareTag("Goblin"))
        {
            animInimigo.SetTrigger("PlayerContact");
        }

        AplicarAcerto();
    }

    private void EncerrarContato(Collider2D other)
    {
        if (!colisoresPlayer.Remove(other))
            return;

        if (colisoresPlayer.Count > 0)
            return;

        jogadorEmContato = false;
        controladorPlayer = null;
        contador = 0f;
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
        if (heart == null || controladorPlayer == null)
            return;

        // O escudo bloqueia o dano de contato.
        if (controladorPlayer.IsBlocking)
        {
            controladorPlayer.RegistrarAtaqueNoEscudo(
                colliderDano.bounds.center
            );

            return;
        }

        heart.ReceberDano(dano);

        Collider2D colliderPlayer =
            controladorPlayer.GetComponent<CapsuleCollider2D>();

        if (colliderPlayer == null || colliderDano == null)
            return;

        float diferencaX =
            colliderPlayer.bounds.center.x -
            colliderDano.bounds.center.x;

        float sentido = diferencaX >= 0f ? 1f : -1f;

        controladorPlayer.ReceberKnockback(
            new Vector2(
                controladorPlayer.transform.position.x - sentido,
                controladorPlayer.transform.position.y
            ),
            forcaHorizontal,
            forcaVertical,
            duracaoKnockback
        );
    }

    private void OnDisable()
    {
        jogadorEmContato = false;
        controladorPlayer = null;
        colisoresPlayer.Clear();
        contador = 0f;
    }
}
