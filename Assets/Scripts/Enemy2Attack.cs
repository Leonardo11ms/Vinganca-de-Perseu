
using UnityEngine;

public class Enemy2Attack : MonoBehaviour
{
    [Header("Referências")]
    public Transform player;
    public Collider2D hitbox;
    public Collider2D playerCollider;

    private Animator anim;
    private SpriteRenderer spriteRenderer;

    private NewMonoBehaviourScript playerController;

    [Header("Configuração do Ataque")]
    public float intervaloAtaque = 2.5f;
    public int dano = 10;

    [Header("Knockback")]
    public float forcaKnockback = 8f;
    public float forcaVerticalKnockback = 3f;
    public float duracaoKnockback = 0.25f;

    private bool atacando;
    private bool danoAplicado;

    private float proximoAtaque;

    private Vector3 escalaInicialHitbox;
    private Vector3 posicaoInicialHitbox;

    void Awake()
    {
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (hitbox != null)
        {
            escalaInicialHitbox = hitbox.transform.localScale;
            posicaoInicialHitbox = hitbox.transform.localPosition;

            hitbox.enabled = false;
        }
    }

    void Start()
    {
        GameObject objetoPlayer = GameObject.FindWithTag("Player");

        if (objetoPlayer != null)
        {
            player = objetoPlayer.transform;

            playerCollider =
                objetoPlayer.GetComponent<CapsuleCollider2D>();

            playerController =
                objetoPlayer.GetComponent<NewMonoBehaviourScript>();
        }

        // Permite o primeiro ataque imediatamente.
        proximoAtaque = Time.time;
    }

    void Update()
    {
        if (atacando)
            return;

        if (Time.time >= proximoAtaque)
        {
            Atacar();
        }
    }

    void LateUpdate()
    {
        if (hitbox == null || spriteRenderer == null)
            return;

        float direcao = spriteRenderer.flipX ? -1 : 1;

        hitbox.transform.localPosition = new Vector3(
            Mathf.Abs(posicaoInicialHitbox.x) * direcao,
            posicaoInicialHitbox.y,
            posicaoInicialHitbox.z
        );

        hitbox.transform.localScale = escalaInicialHitbox;
    }

    void Atacar()
    {
        atacando = true;

        proximoAtaque = Time.time + intervaloAtaque;

        anim.SetTrigger("Attack");
    }

    public void AtivarHitbox()
    {
        if (hitbox == null)
            return;

        danoAplicado = false;
        hitbox.enabled = true;
    }

    public void DesativarHitbox()
    {
        if (hitbox != null)
            hitbox.enabled = false;
    }

    public void FinalizarAtaque()
    {
        if (hitbox != null)
            hitbox.enabled = false;

        atacando = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        AplicarDano(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        AplicarDano(other);
    }

    private void AplicarDano(Collider2D other)
    {
        if (!atacando ||
            hitbox == null ||
            !hitbox.enabled ||
            danoAplicado)
            return;

        HeartSystem vidaPlayer =
            other.GetComponentInParent<HeartSystem>();

        NewMonoBehaviourScript controlador =
            other.GetComponentInParent<NewMonoBehaviourScript>();

        if (vidaPlayer == null || controlador == null)
            return;

        Collider2D escudo = controlador.shieldHitbox;

        bool bloqueou =
            controlador.IsBlocking &&
            escudo != null &&
            escudo.enabled &&
            escudo.Distance(hitbox).isOverlapped;

        if (bloqueou)
            return;

        danoAplicado = true;

        vidaPlayer.ReceberDano(dano);

        controlador.ReceberKnockback(
            transform.position,
            forcaKnockback,
            forcaVerticalKnockback,
            duracaoKnockback
        );
    }
}
 