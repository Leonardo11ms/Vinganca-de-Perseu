
using UnityEngine;

public class ProjetilBoss : MonoBehaviour
{
    [Header("Configurações")]
    public float velocidade = 7f;
    public int dano = 1;
    public float tempoVida = 10f;

    private Rigidbody2D rig;

    private void Awake()
    {
        rig = GetComponent<Rigidbody2D>();
    }

    public void Inicializar(Vector2 direcao)
    {
        rig.linearVelocity = direcao.normalized * velocidade;
        Destroy(gameObject, tempoVida);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("LimiteArena"))
        {
            Destroy(gameObject);
            return;
        }

        NewMonoBehaviourScript player =
            other.GetComponentInParent<NewMonoBehaviourScript>();

        if (player == null)
            return;

        if (player.IsBlocking)
        {
            player.RegistrarAtaqueNoEscudo(transform.position);
        }
        else
        {
            HeartSystem vida = player.GetComponent<HeartSystem>();

            if (vida != null)
                vida.ReceberDano(dano);
        }

        Destroy(gameObject);
    }
}
