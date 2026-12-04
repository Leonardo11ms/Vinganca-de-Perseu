
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class HeartSystem : MonoBehaviour
{
    [Header("Vida")]
    public int vida = 100;
    public int vidaMaxima = 100;

    [Header("Interface de Vida (Opcional)")]
    public Image[] coracao;
    public Sprite cheio;
    public Sprite vazio;

    [Header("Morte")]
    public float tempoParaDestruir = 1f;

    private bool morreu = false;
    private Animator anim;

    private void Start()
    {
        anim = GetComponent<Animator>();

        if (vidaMaxima <= 0)
            vidaMaxima = 100;

        if (vida <= 0)
            vida = vidaMaxima;

        vida = Mathf.Clamp(vida, 0, vidaMaxima);

        HealthLogic();
    }


    public void ReceberDano(int quantidade)
    {
        if (morreu || quantidade <= 0) return;

        vida -= quantidade;
        vida = Mathf.Max(vida, 0);

        HealthLogic();

        if (vida <= 0)
        {
            DeadState();
            return;
        }

        // Executa a animação de dano.
        if (anim != null)
        {
            anim.SetTrigger("TakeHit");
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

        // Encontra o Animator, inclusive se estiver em um objeto filho.
        if (anim == null)
            anim = GetComponentInChildren<Animator>();

        // Encerra o estado de bloqueio.
        if (anim != null)
        {
            if (anim.parameters.Length > 0)
            {
                foreach (AnimatorControllerParameter parametro in anim.parameters)
                {
                    if (parametro.name == "IsBlocking" &&
                        parametro.type == AnimatorControllerParameterType.Bool)
                    {
                        anim.SetBool("IsBlocking", false);
                    }
                }
            }

            anim.ResetTrigger("Die");
            anim.SetTrigger("Die");

            // Força a entrada na animação de morte.
            anim.Play("HeroKnight_Death", 0, 0f);
            anim.Update(0f);
        }

        // Desativa os outros scripts.
        MonoBehaviour[] scripts = GetComponents<MonoBehaviour>();

        foreach (MonoBehaviour script in scripts)
        {
            if (script != this)
                script.enabled = false;
        }

        // Desativa os colisores.
        Collider2D[] colliders = GetComponentsInChildren<Collider2D>();

        foreach (Collider2D col in colliders)
            col.enabled = false;

        // Para a física.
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
