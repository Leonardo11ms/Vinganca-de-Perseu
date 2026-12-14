using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class NewMonoBehaviourScript : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Animator anim;
    private Rigidbody2D rig;
    private CapsuleCollider2D playerCollider;

    public SomPlayer somPlayer;

    [Header("Movimento")]
    public float Speed = 5f;
    public float JumpForce = 10f;
    public float RunMultiplier = 1.5f;
    public float AirSpeedMultiplier = 1.2f;

    public bool isJumping;
    public bool doubleJump;

    [Header("Ataques")]
    public BoxCollider2D swordHitbox1;
    public BoxCollider2D swordHitbox2;
    public BoxCollider2D swordHitbox3;

    public int danoAtaque1 = 25;
    public int danoAtaque2 = 25;
    public int danoAtaque3 = 50;

    [Header("Knockback")]
    public float forcaHorizontal = 6f;
    public float forcaVertical = 3f;
    public float duracaoKnockback = 0.25f;

    private float gravidadeOriginal;
    private float horizontal;

    private int combo;
    private int direcao = 1;

    private bool grounded;
    private bool isFalling;
    private bool wasGrounded;
    private bool wasFalling;
    private bool isRunning;
    private bool descendoPlataforma;
    private bool knockbackAtivo;

    private Coroutine rotinaKnockback;

    private ContactPoint2D[] contacts = new ContactPoint2D[32];
    private ContactFilter2D contactFilter;

    private Transform[] hitboxTransforms;
    private Vector3[] hitboxPositions;
    private Vector3[] hitboxScales;

    private PhysicsMaterial2D semAtrito;

    private PlataformaTransportadora plataformaApoiando;
    private Collider2D colisorPlataformaApoiando;

    private HashSet<HeartSystem> inimigosAtingidos = new HashSet<HeartSystem>();
    private HashSet<VidaBoss> bossesAtingidos = new HashSet<VidaBoss>();
    private float ultimoContatoChao;
    private const float toleranciaPerdaChao = 0.12f;
    private bool puloIniciado;

    [Header("Rolamento")]
    public float velocidadeRolamento = 10f;
    public float duracaoRolamento = 0.5f;

    private bool isRolling;
    private int direcaoRolamento = 1;
    private Coroutine rotinaRolamento;

    [Header("Hitbox do Rolamento")]
    public Vector2 tamanhoColliderRolamento = new Vector2(0.7f, 0.8f);
    public Vector2 offsetColliderRolamento = new Vector2(0f, -0.4f);

    [Header("Bloqueio")]
    public Collider2D shieldHitbox;
    public int ataquesParaQuebrarEscudo = 3;
    public float cooldownEscudo = 5f;
    private float tempoUltimoAtaqueEscudo = -Mathf.Infinity;

    [Tooltip("Caminho do estado de impacto dentro do Animator.")]
    public string estadoAnimacaoBlock = "Base Layer.Bloquear.HeroKnight_Block";

    private bool isBlocking;
    private bool escudoDisponivel = true;
    private bool precisaSoltarBotao;
    private int ataquesBloqueados;
    private Coroutine rotinaRecuperacaoEscudo;

    public bool IsBlocking => isBlocking && escudoDisponivel;

    private bool inputsBloqueados;

    private Vector2 tamanhoColliderOriginal;
    private Vector2 offsetColliderOriginal;
    private bool ataquePendente;

    [Header("Som de Aterrissagem")]
    public float alturaMinimaAterrissagem = 3f;
    private float alturaInicialQueda;

    void Awake()
    {
        anim = GetComponent<Animator>();
        rig = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerCollider = GetComponent<CapsuleCollider2D>();

        somPlayer = GetComponent<SomPlayer>();

        if (anim == null || rig == null || spriteRenderer == null || playerCollider == null)
        {
            Debug.LogError("Player precisa de Animator, Rigidbody2D, SpriteRenderer e CapsuleCollider2D.");
            enabled = false;
            return;
        }

        gravidadeOriginal = rig.gravityScale;
        rig.WakeUp();

        contactFilter = new ContactFilter2D();
        contactFilter.useTriggers = false;
        contactFilter.useLayerMask = false;

        hitboxTransforms = new Transform[]
        {
            swordHitbox1 != null ? swordHitbox1.transform : null,
            swordHitbox2 != null ? swordHitbox2.transform : null,
            swordHitbox3 != null ? swordHitbox3.transform : null,
            shieldHitbox != null ? shieldHitbox.transform : null
        };

        hitboxPositions = new Vector3[hitboxTransforms.Length];
        hitboxScales = new Vector3[hitboxTransforms.Length];

        for (int i = 0; i < hitboxTransforms.Length; i++)
        {
            if (hitboxTransforms[i] == null) continue;

            hitboxPositions[i] = transform.InverseTransformPoint(hitboxTransforms[i].position);
            hitboxScales[i] = hitboxTransforms[i].localScale;
        }

        semAtrito = new PhysicsMaterial2D("SemAtritoPersonagem");
        semAtrito.friction = 0f;
        semAtrito.bounciness = 0f;
        playerCollider.sharedMaterial = semAtrito;
    }

    void Start()
    {
        RecuperarCheckpoint();

        tamanhoColliderOriginal = playerCollider.size;
        offsetColliderOriginal = playerCollider.offset;

        if (swordHitbox1 != null) swordHitbox1.enabled = false;
        if (swordHitbox2 != null) swordHitbox2.enabled = false;
        if (swordHitbox3 != null) swordHitbox3.enabled = false;
        if (shieldHitbox != null) shieldHitbox.enabled = false;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Confined;
    }

    void Update()
    {
        VerificarChao();

        if (!inputsBloqueados)
        {
            if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
                TentarDescerPlataforma();
        }

        if (grounded && !wasGrounded)
        {
            ResetarCombo();

            float alturaQueda = alturaInicialQueda - transform.position.y;

            if (alturaQueda >= alturaMinimaAterrissagem)
            {
                if (somPlayer != null)
                    somPlayer.TocarAterrissagem();
            }
        }

        wasGrounded = grounded;

        if (!inputsBloqueados)
        {
            AtualizarBloqueio();
            Move();
            Roll();
            Jump();
            Attack();
        }
        else
        {
            horizontal = 0f;
            isRunning = false;

            anim.SetFloat("Speed", 0f);
            anim.SetBool("IsRunning", false);
        }

        isFalling = !grounded && rig.linearVelocity.y < -0.1f;

        // Som reproduzido somente no início da queda.
        if (isFalling && !wasFalling)
        {
            if (somPlayer != null)
                somPlayer.TocarFall();
        }

        wasFalling = isFalling;


        if (!grounded && somPlayer != null)
        {
            somPlayer.PararSomPassos();
        }

        anim.SetBool("IsGrounded", grounded);
        anim.SetBool("IsJumping", isJumping && !grounded);
        anim.SetBool("IsFalling", isFalling);

        ControlarQueda();
        if (!inputsBloqueados)
            VirarDirecao();
    }

    void FixedUpdate()
    {
        if (knockbackAtivo) return;

        float velocidadeAtual = Speed;

        if (isJumping)
            velocidadeAtual *= AirSpeedMultiplier;
        else if (isRunning)
            velocidadeAtual *= RunMultiplier;

        Vector2 velocidadePlataforma = Vector2.zero;

        if (grounded && plataformaApoiando != null)
        {
            PlataformaMovel movimento = plataformaApoiando.GetComponent<PlataformaMovel>();

            if (movimento != null)
                velocidadePlataforma = movimento.VelocidadeAtual;
        }

        float velocidadeHorizontal = inputsBloqueados
     ? 0f
     : isRolling
         ? direcaoRolamento * velocidadeRolamento
         : horizontal * velocidadeAtual;

        float velocidadeVertical = rig.linearVelocity.y;

        if (grounded && !puloIniciado && velocidadeHorizontal != 0)
        {
            if (plataformaApoiando != null)
                velocidadeVertical = velocidadePlataforma.y;
            else if (TentarObterNormalChao(out Vector2 normal))
                velocidadeVertical = velocidadeHorizontal * (-normal.x / normal.y);
        }
        else if (grounded && !puloIniciado && plataformaApoiando != null)
        {
            velocidadeVertical = velocidadePlataforma.y;
        }

        rig.linearVelocity = new Vector2(
            velocidadeHorizontal + velocidadePlataforma.x,
            velocidadeVertical
        );
    }

    bool TentarObterNormalChao(out Vector2 normal)
    {
        normal = Vector2.zero;
        int quantidade = rig.GetContacts(contactFilter, contacts);

        for (int i = 0; i < quantidade; i++)
        {
            ContactPoint2D contato = contacts[i];

            if (contato.collider != playerCollider && contato.otherCollider != playerCollider)
                continue;

            if (contato.normal.y > 0.01f)
            {
                normal = contato.normal.normalized;
                return true;
            }
        }

        return false;
    }

    void Move()
    {
        horizontal = Input.GetAxisRaw("Horizontal");

        if (knockbackAtivo)
            horizontal = 0;

        isRunning = Input.GetKey(KeyCode.LeftShift)
                    && horizontal != 0
                    && !isJumping
                    && !knockbackAtivo
                    && !isRolling
                    && !IsBlocking;

        anim.SetFloat("Speed", Mathf.Abs(horizontal));
        anim.SetBool("IsRunning", isRunning);
    }

    void Roll()
    {
        if (IsBlocking) return;

        if (!Input.GetKeyDown(KeyCode.LeftControl) &&
            !Input.GetKeyDown(KeyCode.RightControl))
            return;

        if (!grounded || isRolling || knockbackAtivo || descendoPlataforma)
            return;

        isRolling = true;

        playerCollider.size = tamanhoColliderRolamento;
        playerCollider.offset = offsetColliderRolamento;

        isRunning = false;

        direcaoRolamento = horizontal != 0
            ? (int)Mathf.Sign(horizontal)
            : direcao;

        ResetarCombo();

        if (swordHitbox1 != null) swordHitbox1.enabled = false;
        if (swordHitbox2 != null) swordHitbox2.enabled = false;
        if (swordHitbox3 != null) swordHitbox3.enabled = false;

        anim.SetTrigger("Roll");
        rotinaRolamento = StartCoroutine(FinalizarRolamento());
    }

    IEnumerator FinalizarRolamento()
    {
        yield return StartCoroutine(FinalizarHitbox(duracaoRolamento));

        isRolling = false;
        rotinaRolamento = null;
    }

    void Jump()
    {
        if (IsBlocking || knockbackAtivo || isRolling) return;
        if (!Input.GetButtonDown("Jump")) return;

        if (doubleJump && isJumping)
        {
            rig.linearVelocity = new Vector2(rig.linearVelocity.x, 0f);
            rig.AddForce(Vector2.up * JumpForce, ForceMode2D.Impulse);

            if (somPlayer != null)
                somPlayer.TocarPulo();

            anim.SetTrigger("SegundoPulo");

            playerCollider.size = tamanhoColliderRolamento;
            playerCollider.offset = offsetColliderRolamento;

            StartCoroutine(FinalizarHitbox(duracaoRolamento));

            doubleJump = false;
            puloIniciado = true;
            return;
        }

        if (grounded)
        {
            float velocidadePlataforma = 0f;

            if (plataformaApoiando != null)
            {
                PlataformaMovel movimento = plataformaApoiando.GetComponent<PlataformaMovel>();

                if (movimento != null)
                    velocidadePlataforma = movimento.VelocidadeVerticalAtual;
            }

            if (colisorPlataformaApoiando != null)
                StartCoroutine(IgnorarColisaoAteAterrissar(colisorPlataformaApoiando));

            rig.linearVelocity = new Vector2(rig.linearVelocity.x, velocidadePlataforma);
            rig.AddForce(Vector2.up * JumpForce, ForceMode2D.Impulse);

            if (somPlayer != null)
                somPlayer.TocarPulo();

            isJumping = true;
            doubleJump = true;
            grounded = false;
            puloIniciado = true;

            plataformaApoiando = null;
            colisorPlataformaApoiando = null;
        }
    }

    void VerificarChao()
    {
        grounded = false;
        int quantidade = rig.GetContacts(contactFilter, contacts);

        for (int i = 0; i < quantidade; i++)
        {
            ContactPoint2D contact = contacts[i];

            if (contact.collider != playerCollider && contact.otherCollider != playerCollider)
                continue;

            if (contact.normal.y > 0f)
            {
                grounded = true;
                break;
            }
        }

        if (grounded)
            ultimoContatoChao = Time.time;
        else if (Time.time - ultimoContatoChao <= toleranciaPerdaChao)
            grounded = true;

        if (grounded && rig.linearVelocity.y <= 0.05f)
        {
            puloIniciado = false;
            isJumping = false;
            doubleJump = false;
        }
        else
        {
            isJumping = true;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        VerificarPlataforma(collision);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        VerificarPlataforma(collision);
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (descendoPlataforma) return;

        Collider2D[] candidatos = { collision.collider, collision.otherCollider };

        foreach (Collider2D candidato in candidatos)
        {
            if (candidato == null) continue;

            if (candidato == colisorPlataformaApoiando)
            {
                if (plataformaApoiando != null)
                    plataformaApoiando.RemoverPersonagem(rig);

                plataformaApoiando = null;
                colisorPlataformaApoiando = null;
                break;
            }
        }
    }

    void VerificarPlataforma(Collision2D collision)
    {
        if (descendoPlataforma) return;

        bool apoiadoEmCima = false;

        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f)
            {
                apoiadoEmCima = true;
                break;
            }
        }

        if (!apoiadoEmCima) return;

        Collider2D[] candidatos = { collision.collider, collision.otherCollider };

        foreach (Collider2D candidato in candidatos)
        {
            if (candidato == null || candidato == playerCollider) continue;

            PlataformaTransportadora transportadora =
                candidato.GetComponent<PlataformaTransportadora>();

            if (transportadora == null)
                transportadora = candidato.GetComponentInParent<PlataformaTransportadora>();

            if (transportadora == null && candidato.attachedRigidbody != null)
                transportadora = candidato.attachedRigidbody.GetComponent<PlataformaTransportadora>();

            if (transportadora == null) continue;

            plataformaApoiando = transportadora;
            colisorPlataformaApoiando = candidato;

            plataformaApoiando.LiberarPersonagem(rig);
            plataformaApoiando.RegistrarPersonagem(rig);

            return;
        }
    }

    void TentarDescerPlataforma()
    {
        if (!grounded || descendoPlataforma) return;
        if (plataformaApoiando == null || colisorPlataformaApoiando == null) return;

        StartCoroutine(DescerPlataforma(plataformaApoiando, colisorPlataformaApoiando));
    }

    IEnumerator DescerPlataforma(
        PlataformaTransportadora transportadora,
        Collider2D colisorPlataforma)
    {
        descendoPlataforma = true;
        transportadora.RemoverPersonagem(rig);

        Rigidbody2D plataformaRb = colisorPlataforma.attachedRigidbody;

        Collider2D[] colisoesPlataforma = plataformaRb != null
            ? plataformaRb.GetComponents<Collider2D>()
            : colisorPlataforma.GetComponents<Collider2D>();

        foreach (Collider2D colisor in colisoesPlataforma)
        {
            if (colisor != null && !colisor.isTrigger)
                Physics2D.IgnoreCollision(playerCollider, colisor, true);
        }

        grounded = false;
        wasGrounded = false;
        isJumping = true;
        doubleJump = false;

        plataformaApoiando = null;
        colisorPlataformaApoiando = null;

        rig.linearVelocity = new Vector2(rig.linearVelocity.x, -2f);

        while (playerCollider != null && colisorPlataforma != null &&
               playerCollider.bounds.max.y >= colisorPlataforma.bounds.min.y)
        {
            yield return new WaitForFixedUpdate();
        }

        foreach (Collider2D colisor in colisoesPlataforma)
        {
            if (colisor != null && playerCollider != null)
                Physics2D.IgnoreCollision(playerCollider, colisor, false);
        }

        transportadora.LiberarPersonagem(rig);
        descendoPlataforma = false;
    }

    public void Attack()
    {
        if (Input.GetMouseButtonDown(0))
            ataquePendente = true;

        if (IsBlocking)
        {
            ataquePendente = false;
            return;
        }

        if (!ataquePendente)
            return;

        if (combo == 0)
        {
            ataquePendente = false;
            anim.SetTrigger("Attack 1");

            if (somPlayer != null)
                somPlayer.TocarAtaque1();

            combo = 1;
        }
        else if (combo == 1 && anim.GetBool("ComboWindow"))
        {
            ataquePendente = false;

            if (swordHitbox1 != null)
                swordHitbox1.enabled = false;

            anim.SetBool("ComboWindow", false);
            anim.SetTrigger("Attack 2");

            if (somPlayer != null)
                somPlayer.TocarAtaque2();

            combo = 2;
        }
        else if (combo == 2 && anim.GetBool("ComboWindow"))
        {
            ataquePendente = false;

            if (swordHitbox2 != null)
                swordHitbox2.enabled = false;

            anim.SetBool("ComboWindow", false);
            anim.SetTrigger("Attack 3");

            if (somPlayer != null)
                somPlayer.TocarAtaque3();

            combo = 3;
        }

        if (combo >= 3)
            ataquePendente = false;
    }

    public void AtivarHitbox1()
    {
        if (combo == 1 && swordHitbox1 != null)
        {
            inimigosAtingidos.Clear();
            bossesAtingidos.Clear();
            swordHitbox1.enabled = true;
        }
    }

    public void DesativarHitbox1()
    {
        if (swordHitbox1 != null)
            swordHitbox1.enabled = false;
    }

    public void AtivarHitbox2()
    {
        if (combo == 2 && swordHitbox2 != null)
        {
            inimigosAtingidos.Clear();
            bossesAtingidos.Clear();
            swordHitbox2.enabled = true;
        }
    }

    public void DesativarHitbox2()
    {
        if (swordHitbox2 != null)
            swordHitbox2.enabled = false;
    }

    public void AtivarHitbox3()
    {
        if (combo == 3 && swordHitbox3 != null)
        {
            inimigosAtingidos.Clear();
            bossesAtingidos.Clear();
            swordHitbox3.enabled = true;
        }
    }

    public void DesativarHitbox3()
    {
        if (swordHitbox3 != null)
            swordHitbox3.enabled = false;
    }

    public void AtivarHitboxEscudo()
    {
        if (shieldHitbox != null && IsBlocking)
            shieldHitbox.enabled = true;
    }

    public void DesativarHitboxEscudo()
    {
        if (shieldHitbox != null)
            shieldHitbox.enabled = false;
    }

    public void AbrirCombo()
    {
        anim.SetBool("ComboWindow", true);
    }

    public void FecharCombo()
    {
        anim.SetBool("ComboWindow", false);
    }

    public void ResetarCombo()
    {
        combo = 0;
        anim.SetBool("ComboWindow", false);
    }

    public void EncerrarCombo()
    {
        if (combo == 1)
            combo = 0;

        anim.SetBool("ComboWindow", false);
    }

    public void EncerrarComboAtaque2()
    {
        if (combo == 2)
            combo = 0;

        anim.SetBool("ComboWindow", false);
    }

    public void ReceberKnockback(
        Vector2 origem,
        float forcaHorizontal,
        float forcaVertical,
        float duracao)
    {
        if (rig == null || !isActiveAndEnabled) return;

        if (rotinaKnockback != null)
            StopCoroutine(rotinaKnockback);

        if (rotinaRolamento != null)
        {
            StopCoroutine(rotinaRolamento);
            rotinaRolamento = null;
        }

        isRolling = false;

        float diferencaX = transform.position.x - origem.x;

        float sentido = Mathf.Abs(diferencaX) > 0.05f
            ? Mathf.Sign(diferencaX)
            : (spriteRenderer.flipX ? -1f : 1f);

        knockbackAtivo = true;
        horizontal = 0f;
        isRunning = false;

        rig.WakeUp();
        rig.linearVelocity = Vector2.zero;

        rig.linearVelocity = new Vector2(
            sentido * forcaHorizontal,
            forcaVertical
        );

        Debug.Log($"Knockback aplicado. Direção: {sentido}, força: {forcaHorizontal}/{forcaVertical}");

        rotinaKnockback = StartCoroutine(
            FinalizarKnockback(sentido * forcaHorizontal, duracao)
        );
    }

    private IEnumerator FinalizarKnockback(float velocidadeInicial, float duracao)
    {
        float tempo = 0f;

        while (tempo < duracao)
        {
            float progresso = duracao > 0f ? tempo / duracao : 1f;
            float velocidadeX = Mathf.Lerp(velocidadeInicial, 0f, progresso);

            rig.linearVelocity = new Vector2(velocidadeX, rig.linearVelocity.y);

            tempo += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        rig.linearVelocity = new Vector2(0f, rig.linearVelocity.y);

        knockbackAtivo = false;
        rotinaKnockback = null;
    }

    void ControlarQueda()
    {
        rig.gravityScale = gravidadeOriginal;
    }

    void VirarDirecao()
    {
        int novaDirecao = direcao;

        if (Input.GetKey(KeyCode.A))
            novaDirecao = -1;
        else if (Input.GetKey(KeyCode.D))
            novaDirecao = 1;

        if (novaDirecao == direcao) return;

        direcao = novaDirecao;
        spriteRenderer.flipX = direcao == -1;

        HashSet<Transform> transformacoesInvertidas = new HashSet<Transform>();

        for (int i = 0; i < hitboxTransforms.Length; i++)
        {
            Transform alvo = hitboxTransforms[i];

            if (alvo == null || !alvo.IsChildOf(transform)) continue;
            if (!transformacoesInvertidas.Add(alvo)) continue;

            Vector3 posicao = hitboxPositions[i];
            posicao.x *= direcao;

            alvo.position = transform.TransformPoint(posicao);

            Vector3 escala = hitboxScales[i];
            escala.x *= direcao;

            alvo.localScale = escala;
        }
    }

    public void MostrarCursor()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void EsconderCursor()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Confined;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        ProcessarAcerto(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        ProcessarAcerto(other);
    }

    private void ProcessarAcerto(Collider2D other)
    {
        if (other == null) return;

        int dano = 0;
        bool acertou = false;

        if (swordHitbox1 != null && swordHitbox1.enabled && swordHitbox1.IsTouching(other))
        {
            dano = danoAtaque1;
            acertou = true;
        }
        else if (swordHitbox2 != null && swordHitbox2.enabled && swordHitbox2.IsTouching(other))
        {
            dano = danoAtaque2;
            acertou = true;
        }
        else if (swordHitbox3 != null && swordHitbox3.enabled && swordHitbox3.IsTouching(other))
        {
            dano = danoAtaque3;
            acertou = true;
        }

        if (!acertou) return;

        // Verifica primeiro se o alvo atingido é o Boss.
        VidaBoss vidaBoss = other.GetComponentInParent<VidaBoss>();

        if (vidaBoss != null)
        {
            if (bossesAtingidos.Contains(vidaBoss))
                return;

            bossesAtingidos.Add(vidaBoss);
            vidaBoss.ReceberDano(dano);
            return;
        }

        // Mantém o funcionamento dos inimigos comuns.
        HeartSystem vidaInimigo = other.GetComponentInParent<HeartSystem>();

        if (vidaInimigo == null || inimigosAtingidos.Contains(vidaInimigo))
            return;

        inimigosAtingidos.Add(vidaInimigo);
        vidaInimigo.ReceberDano(dano);

        InimigoPersegue inimigo = other.GetComponentInParent<InimigoPersegue>();

        if (inimigo != null)
            inimigo.ReceberKnockback(transform.position);
    }

    void OnDestroy()
    {
        if (semAtrito != null)
            Destroy(semAtrito);
    }

    IEnumerator IgnorarColisaoAteAterrissar(Collider2D plataforma)
    {
        if (plataforma == null)
            yield break;

        Physics2D.IgnoreCollision(playerCollider, plataforma, true);

        PlataformaMovel movimento = plataforma.GetComponentInParent<PlataformaMovel>();

        while (playerCollider != null && plataforma != null)
        {
            float velocidadePlataforma = movimento != null
                ? movimento.VelocidadeVerticalAtual
                : 0f;

            bool sobrePlataforma =
                playerCollider.bounds.max.x > plataforma.bounds.min.x &&
                playerCollider.bounds.min.x < plataforma.bounds.max.x;

            bool acimaDaPlataforma =
                playerCollider.bounds.min.y > plataforma.bounds.max.y + 0.05f;

            bool descendoRelativo = rig.linearVelocity.y <= velocidadePlataforma;

            if (!sobrePlataforma || (descendoRelativo && acimaDaPlataforma))
                break;

            yield return new WaitForFixedUpdate();
        }

        if (playerCollider != null && plataforma != null)
            Physics2D.IgnoreCollision(playerCollider, plataforma, false);
    }

    IEnumerator FinalizarHitbox(float duracao)
    {
        yield return new WaitForSeconds(duracao);

        playerCollider.size = tamanhoColliderOriginal;
        playerCollider.offset = offsetColliderOriginal;
    }

    private void AtualizarBloqueio()
    {
        if (!Input.GetMouseButton(1))
            precisaSoltarBotao = false;

        bool bloqueioAtual = Input.GetMouseButton(1)
                             && escudoDisponivel
                             && !precisaSoltarBotao;

        if (!isBlocking && bloqueioAtual)
        {
            Debug.Log("ESCUDO ATIVADO!");

            if (somPlayer != null)
                somPlayer.TocarEscudo();
            else
                Debug.LogWarning("SomPlayer não encontrado no Player.");

            combo = 0;
            anim.SetBool("ComboWindow", false);
        }

        isBlocking = bloqueioAtual;

        if (shieldHitbox != null)
            shieldHitbox.enabled = isBlocking;

        anim.SetBool("IsBlocking", isBlocking);
    }

    private void TocarAnimacaoImpactoEscudo()
    {
        if (anim == null)
            return;

        anim.Play(
            "HeroKnight_Block",
            0,
            0f
        );

        anim.Update(0f);
    }

    public void ReceberImpactoBloqueado()
    {
        if (!IsBlocking) return;

        TocarAnimacaoImpactoEscudo();
    }

    public void VerificarQuebraEscudo(int quantidade)
    {
        if (escudoDisponivel && quantidade >= ataquesParaQuebrarEscudo)
            QuebrarEscudo();
    }

    public void RegistrarAtaqueNoEscudo(Vector2 origem)
    {
        if (!IsBlocking)
            return;

        if (ataquesBloqueados == 0 ||
            Time.time - tempoUltimoAtaqueEscudo > 2f)
        {
            ataquesBloqueados = 1;
        }
        else
        {
            ataquesBloqueados++;
        }

        tempoUltimoAtaqueEscudo = Time.time;

        Debug.Log("CONTATO REGISTRADO: " + ataquesBloqueados + "/3");

        TocarAnimacaoImpactoEscudo();

        ReceberKnockback(
            origem,
            forcaHorizontal * 5f,
            forcaVertical * 3f,
            duracaoKnockback
        );

        if (ataquesBloqueados >= 3)
        {
            Debug.Log("ESCUDO QUEBRADO APÓS 3 CONTATOS!");
            QuebrarEscudo();
        }
    }

    private void QuebrarEscudo()
    {
        if (!escudoDisponivel) return;

        escudoDisponivel = false;
        isBlocking = false;
        precisaSoltarBotao = true;

        if (shieldHitbox != null)
            shieldHitbox.enabled = false;

        anim.SetBool("IsBlocking", false);

        if (rotinaRecuperacaoEscudo != null)
            StopCoroutine(rotinaRecuperacaoEscudo);

        rotinaRecuperacaoEscudo = StartCoroutine(RecuperarEscudo());

        Debug.Log("Escudo quebrado. Recupera em " + cooldownEscudo + " segundos.");
    }

    private IEnumerator RecuperarEscudo()
    {
        yield return new WaitForSeconds(cooldownEscudo);

        ataquesBloqueados = 0;
        tempoUltimoAtaqueEscudo = -Mathf.Infinity;

        escudoDisponivel = true;
        rotinaRecuperacaoEscudo = null;

        Debug.Log("Escudo recuperado!");
    }

    // Chamado pelos Animation Events das animações Walk e Run.
    public void TocarSomPassos()
    {
        if (somPlayer != null)
            somPlayer.TocarPassos();
    }



    void RecuperarCheckpoint()
    {
        int slot = PlayerPrefs.GetInt("SlotAtual", 0);

        if (slot < 1 || slot > 3)
            return;

        string chaveUltimo = "Slot_" + slot + "_UltimoCheckpoint";

        string identificador = PlayerPrefs.GetString(chaveUltimo, "");

        if (string.IsNullOrEmpty(identificador))
            return;

        string chave = "Slot_" + slot + "_Checkpoint_"
            + identificador + "_";

        int faseSalva = PlayerPrefs.GetInt(chave + "Fase", -1);
        int faseAtual = PlayerPrefs.GetInt("Slot_" + slot + "_Fase", 1);

        bool checkpointAtivado =
            PlayerPrefs.GetInt(chave + "Ativado", 0) == 1;

        if (!checkpointAtivado || faseSalva != faseAtual)
            return;

        float x = PlayerPrefs.GetFloat(chave + "X", 0f);
        float y = PlayerPrefs.GetFloat(chave + "Y", 0f);
        float z = PlayerPrefs.GetFloat(chave + "Z", 0f);

        transform.position = new Vector3(x, y, z);
        rig.linearVelocity = Vector2.zero;
    }



    public void BloquearInputs(bool bloquear)
    {
        inputsBloqueados = bloquear;

        if (bloquear)
        {
            horizontal = 0f;
            isRunning = false;
            ataquePendente = false;

            isBlocking = false;
            precisaSoltarBotao = true;

            if (shieldHitbox != null)
                shieldHitbox.enabled = false;

            anim.SetBool("IsBlocking", false);
            anim.SetFloat("Speed", 0f);
            anim.SetBool("IsRunning", false);
        }
    }

}
