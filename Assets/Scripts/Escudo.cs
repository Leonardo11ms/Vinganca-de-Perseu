
using UnityEngine;

public class Escudo : MonoBehaviour
{
    private NewMonoBehaviourScript player;

    private void Awake()
    {
        player = GetComponentInParent<NewMonoBehaviourScript>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (player == null || !player.IsBlocking)
            return;

        // Verifica ataque do Boss.
        HitboxAtaqueBoss ataqueBoss =
            other.GetComponent<HitboxAtaqueBoss>();

        if (ataqueBoss == null)
            ataqueBoss = other.GetComponentInParent<HitboxAtaqueBoss>();

        if (ataqueBoss != null)
        {
            player.RegistrarAtaqueNoEscudo(other.bounds.center);
            return;
        }

        // Verifica ataque dos inimigos comuns.
        HitboxAtaqueInimigo identificacao =
            other.GetComponent<HitboxAtaqueInimigo>();

        if (identificacao == null)
        {
            identificacao =
                other.GetComponentInParent<HitboxAtaqueInimigo>();
        }

        if (identificacao == null)
            return;

        Animator inimigoAnimator =
            other.GetComponentInParent<Animator>();

        if (inimigoAnimator != null &&
            inimigoAnimator.transform.root.CompareTag("Goblin"))
        {
            inimigoAnimator.Play("Goblin_Attack1", 0, 0f);
        }

        player.RegistrarAtaqueNoEscudo(other.bounds.center);
    }
}
