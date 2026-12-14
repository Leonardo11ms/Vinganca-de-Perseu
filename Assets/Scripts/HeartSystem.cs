
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class HeartSystem : MonoBehaviour
{
    [Header("Vida")]
    public int vida = 5;
    public int vidaMaxima = 5;

    [Header("Interface de Vida (Opcional)")]
    public Image[] coracao;
    public Sprite cheio;
    public Sprite vazio;

    [Header("Efeito de dano")]
    public Color corDano = Color.red;
    public float duracaoPiscar = 0.1f;
    public int quantidadePiscadas = 2;

    [Header("Morte")]
    public float tempoParaDestruir = 1f;

    [Header("Áudio dos inimigos")]
    public AudioClip somDanoInimigo;
    [Range(0f, 1f)] public float volumeDanoInimigo = 1f;

    public AudioClip somMorteInimigo;
    [Range(0f, 1f)] public float volumeMorteInimigo = 1f;

    private bool morreu = false;
    private Animator anim;
    private SomPlayer somPlayer;
    private AudioSource audioInimigo;

    private SpriteRenderer[] sprites;
    private Color[] coresOriginais;
    private Coroutine rotinaPiscar;

    private void Awake()
    {
        somPlayer = GetComponent<SomPlayer>();

        if (somPlayer == null)
        {
            audioInimigo = GetComponent<AudioSource>();

            if (audioInimigo == null)
                audioInimigo = gameObject.AddComponent<AudioSource>();

            audioInimigo.playOnAwake = false;
            audioInimigo.spatialBlend = 0f;

            if (AudioManager.Instance != null)
                AudioManager.Instance.ConfigurarAmbiente(audioInimigo);
        }
    }

    private void Start()
    {
        anim = GetComponent<Animator>();

        if (anim == null)
            anim = GetComponentInChildren<Animator>();

        if (vidaMaxima <= 0)
            vidaMaxima = 5;

        if (vida <= 0)
            vida = vidaMaxima;

        vida = Mathf.Clamp(vida, 0, vidaMaxima);

        sprites = GetComponentsInChildren<SpriteRenderer>();

        coresOriginais = new Color[sprites.Length];

        for (int i = 0; i < sprites.Length; i++)
            coresOriginais[i] = sprites[i].color;

        HealthLogic();
    }

    public void ReceberDano(int quantidade)
    {
        if (morreu || quantidade <= 0)
            return;

        vida -= quantidade;
        vida = Mathf.Max(vida, 0);

        HealthLogic();

        if (somPlayer != null)
            somPlayer.TocarDano();
        else
            TocarSom(somDanoInimigo, volumeDanoInimigo);

        if (vida <= 0)
        {
            DeadState();
            return;
        }

        if (anim != null)
            anim.SetTrigger("TakeHit");

        if (rotinaPiscar != null)
            StopCoroutine(rotinaPiscar);

        RestaurarCores();
        rotinaPiscar = StartCoroutine(PiscarDano());
    }

    private void TocarSom(AudioClip som, float volume)
    {
        if (som != null && audioInimigo != null)
            audioInimigo.PlayOneShot(som, volume);
    }

    private IEnumerator PiscarDano()
    {
        for (int i = 0; i < quantidadePiscadas; i++)
        {
            foreach (SpriteRenderer sprite in sprites)
            {
                if (sprite != null)
                    sprite.color = corDano;
            }

            yield return new WaitForSeconds(duracaoPiscar);

            RestaurarCores();

            yield return new WaitForSeconds(duracaoPiscar);
        }

        rotinaPiscar = null;
    }

    private void RestaurarCores()
    {
        for (int i = 0; i < sprites.Length; i++)
        {
            if (sprites[i] != null)
                sprites[i].color = coresOriginais[i];
        }
    }

    public void MorrerPorQueda()
    {
        if (morreu)
            return;

        vida = 0;
        HealthLogic();

        DeadState();
    }

    private void Update()
    {
        if (!morreu)
            HealthLogic();
    }

    private void HealthLogic()
    {
        if (coracao == null || cheio == null || vazio == null)
            return;

        for (int i = 0; i < coracao.Length; i++)
        {
            if (coracao[i] == null)
                continue;

            coracao[i].sprite = i < vida ? cheio : vazio;
            coracao[i].enabled = i < vidaMaxima;
        }
    }

    private void DeadState()
    {
        if (morreu)
            return;

        morreu = true;

        if (somPlayer == null)
            TocarSom(somMorteInimigo, volumeMorteInimigo);

        if (rotinaPiscar != null)
            StopCoroutine(rotinaPiscar);

        RestaurarCores();

        if (anim != null)
        {
            foreach (AnimatorControllerParameter parametro in anim.parameters)
            {
                if (parametro.name == "IsBlocking" &&
                    parametro.type == AnimatorControllerParameterType.Bool)
                {
                    anim.SetBool("IsBlocking", false);
                }
            }

            anim.ResetTrigger("Die");
            anim.SetTrigger("Die");

            anim.Play("HeroKnight_Death", 0, 0f);
            anim.Update(0f);
        }

        MonoBehaviour[] scripts = GetComponents<MonoBehaviour>();

        foreach (MonoBehaviour script in scripts)
        {
            if (script != this)
                script.enabled = false;
        }

        Collider2D[] colliders = GetComponentsInChildren<Collider2D>();

        foreach (Collider2D col in colliders)
            col.enabled = false;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        StartCoroutine(DestruirDepois());
    }

    private IEnumerator DestruirDepois()
    {
        yield return new WaitForSeconds(tempoParaDestruir);
        Destroy(gameObject);
    }
}
