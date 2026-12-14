
using UnityEngine;
using System.Collections.Generic;

public class HitboxAtaqueBoss : MonoBehaviour
{
    [Header("Knockback")]
    public float forcaHorizontal = 10f;
    public float forcaVertical = 4f;
    public float duracaoKnockback = 0.3f;

    private Collider2D colisor;
    private bool hitboxAtiva;

    private HashSet<HeartSystem> jogadoresAtingidos =
        new HashSet<HeartSystem>();

    private void Awake()
    {
        colisor = GetComponent<Collider2D>();
        DesativarHitbox();
    }

    public void AtivarHitbox()
    {
        jogadoresAtingidos.Clear();
        hitboxAtiva = true;

        if (colisor != null)
            colisor.enabled = true;
    }

    public void DesativarHitbox()
    {
        hitboxAtiva = false;

        if (colisor != null)
            colisor.enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!hitboxAtiva)
            return;

        NewMonoBehaviourScript jogador =
            other.GetComponentInParent<NewMonoBehaviourScript>();

        if (jogador == null)
            return;

        HeartSystem vida = jogador.GetComponent<HeartSystem>();

        if (vida == null || jogadoresAtingidos.Contains(vida))
            return;

        jogadoresAtingidos.Add(vida);

        // Se estiver bloqueando, registra o golpe no escudo.
        if (jogador.IsBlocking)
        {
            jogador.RegistrarAtaqueNoEscudo(transform.root.position);
            return;
        }

        // Caso contrário, aplica dano e knockback.
        vida.ReceberDano(1);

        jogador.ReceberKnockback(
            transform.root.position,
            forcaHorizontal,
            forcaVertical,
            duracaoKnockback
        );
    }
}
