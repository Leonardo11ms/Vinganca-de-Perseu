
using UnityEngine;

public class Escudo : MonoBehaviour
{
    private NewMonoBehaviourScript player;
    private float tempoMinimoAttack = 1f;

    private void Awake()
    {
        player = GetComponentInParent<NewMonoBehaviourScript>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (player == null || !player.IsBlocking)
            return;

        HitboxAtaqueInimigo identificacao =
            other.GetComponent<HitboxAtaqueInimigo>();

        if (identificacao == null)
            identificacao = other.GetComponentInParent<HitboxAtaqueInimigo>();

        if (identificacao == null)
            return;

        Animator animInimigo = other.GetComponentInParent<Animator>();

        if (animInimigo != null)
            animInimigo.Play("Goblin_Attack1", 0, 0f);

        player.RegistrarAtaqueNoEscudo(other.bounds.center);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        HitboxAtaqueInimigo identificacao =
            other.GetComponent<HitboxAtaqueInimigo>();

        if (identificacao == null)
            identificacao = other.GetComponentInParent<HitboxAtaqueInimigo>();

        if (identificacao == null)
            return;

        Animator animInimigo = other.GetComponentInParent<Animator>();

        if (animInimigo != null)
        {
            StartCoroutine(VoltarParaRun(animInimigo));
        }
    }

    private System.Collections.IEnumerator VoltarParaRun(Animator animInimigo)
    {
        yield return new WaitForSeconds(tempoMinimoAttack);

        if (animInimigo != null)
            animInimigo.Play("Goblin_Run", 0, 0f);
    }

}
