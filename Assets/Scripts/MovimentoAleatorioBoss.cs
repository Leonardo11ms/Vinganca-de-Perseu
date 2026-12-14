
using UnityEngine;
using System.Collections;

public class MovimentoAleatorioBoss : MonoBehaviour
{
    [Header("Referências")]
    public Rigidbody2D rig;
    public Transform corpo;
    public VidaBoss vidaBoss;

    [Header("Limites da Arena")]
    public Collider2D limiteEsquerdo;
    public Collider2D limiteDireito;
    public Collider2D limiteSuperior;
    public Collider2D limiteInferior;

    [Header("Movimentação")]
    public float velocidadeMinima = 2f;
    public float velocidadeMaxima = 5f;

    [Header("Velocidade por Fase")]
    public float multiplicadorFase2 = 1.3f;
    public float multiplicadorFase3 = 2f;

    [Header("Orientação")]
    public float tempoInicialSemFlip = 2f;
    public float intervaloEntreFlips = 1.5f;
    public float sensibilidadeFlip = 0.5f;

    [Header("Colisor Físico")]
    public Collider2D colisorFisico;
    public float tempoSemDanoAoVirar = 1f;

    private Vector2 direcaoAtual;
    private float velocidadeAtual;
    private float proximoFlip;
    private float tempoInicio;

    private bool movimentoAtivo = true;
    private bool viradoDireita;
    private bool colisorDesativado;

    private void Start()
    {
        if (rig == null)
            rig = GetComponent<Rigidbody2D>();

        if (corpo == null)
            corpo = transform;

        if (vidaBoss == null)
            vidaBoss = GetComponent<VidaBoss>();

        viradoDireita = corpo.localScale.x > 0;
        tempoInicio = Time.time;

        EscolherDirecaoInicial();
    }

    private void FixedUpdate()
    {
        if (!movimentoAtivo)
        {
            rig.linearVelocity = Vector2.zero;
            return;
        }

        float multiplicador = 1f;

        if (vidaBoss != null)
        {
            if (vidaBoss.vidaAtual <= 500)
                multiplicador = multiplicadorFase3;
            else if (vidaBoss.vidaAtual <= 800)
                multiplicador = multiplicadorFase2;
        }

        rig.linearVelocity =
            direcaoAtual * velocidadeAtual * multiplicador;

        if (Time.time >= tempoInicio + tempoInicialSemFlip)
            AtualizarFlip();
    }

    private void EscolherDirecaoInicial()
    {
        float x = Random.value < 0.5f ? -1f : 1f;
        float y = Random.value < 0.5f ? -1f : 1f;

        direcaoAtual = new Vector2(x, y).normalized;

        velocidadeAtual = Random.Range(
            velocidadeMinima,
            velocidadeMaxima
        );
    }

    private void OnCollisionEnter2D(Collision2D colisao)
    {
        if (!movimentoAtivo)
            return;

        Collider2D parede = colisao.collider;

        if (parede != limiteEsquerdo &&
            parede != limiteDireito &&
            parede != limiteSuperior &&
            parede != limiteInferior)
            return;

        Bounds bossBounds = colisao.otherCollider.bounds;

        Vector2 pontoMaisProximo =
            parede.bounds.ClosestPoint(bossBounds.center);

        Vector2 direcaoSaida =
            ((Vector2)bossBounds.center - pontoMaisProximo).normalized;

        if (Vector2.Dot(direcaoAtual, direcaoSaida) < 0)
        {
            direcaoAtual = Vector2.Reflect(
                direcaoAtual,
                direcaoSaida
            ).normalized;
        }
        else
        {
            direcaoAtual = direcaoSaida;
        }

        velocidadeAtual = Random.Range(
            velocidadeMinima,
            velocidadeMaxima
        );
    }

    private void AtualizarFlip()
    {
        if (Mathf.Abs(direcaoAtual.x) < sensibilidadeFlip)
            return;

        bool novaDirecao = direcaoAtual.x > 0;

        if (novaDirecao == viradoDireita)
            return;

        if (Time.time < proximoFlip)
            return;

        Virar(novaDirecao);

        proximoFlip = Time.time + intervaloEntreFlips;
    }

    private void Virar(bool direita)
    {
        viradoDireita = direita;

        Vector3 escala = corpo.localScale;

        escala.x = Mathf.Abs(escala.x) *
                   (direita ? 1f : -1f);

        corpo.localScale = escala;

        if (!colisorDesativado && colisorFisico != null)
            StartCoroutine(DesativarColisorTemporariamente());
    }

    private IEnumerator DesativarColisorTemporariamente()
    {
        colisorDesativado = true;
        colisorFisico.enabled = false;

        yield return new WaitForSeconds(tempoSemDanoAoVirar);

        colisorFisico.enabled = true;
        colisorDesativado = false;
    }

    public void PararMovimento()
    {
        movimentoAtivo = false;
        rig.linearVelocity = Vector2.zero;
    }

    public void RetomarMovimento()
    {
        if (movimentoAtivo)
            return;

        movimentoAtivo = true;
        EscolherDirecaoInicial();
    }
}
