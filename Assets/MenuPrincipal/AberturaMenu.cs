
using UnityEngine;
using PixeLadder.EasyTransition;
using PixeLadder.EasyTransition.Effects;
using System.Collections;

public class AberturaMenu : MonoBehaviour
{
    public FadeEffect fadeAbertura;

    private IEnumerator Start()
    {
        if (fadeAbertura == null)
            yield break;

        // Aguarda o SceneTransitioner ficar disponível.
        yield return new WaitUntil(() =>
            SceneTransitioner.Instance != null
        );

        SceneTransitioner transicao = SceneTransitioner.Instance;

        // Aguarda qualquer transição anterior terminar.
        yield return new WaitUntil(() =>
            !transicao.IsTransitioning
        );

        // Inicia o Fade de abertura.
        transicao.PlayIntro(fadeAbertura);
    }
}
