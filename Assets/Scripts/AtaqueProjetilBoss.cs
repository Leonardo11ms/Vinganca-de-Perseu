
using UnityEngine;

public class AtaqueProjetilBoss : MonoBehaviour
{
    [Header("Referências")]
    public GameObject prefabProjetil;
    public Transform pontoDisparo;
    public Transform jogador;

    [Header("Configurações")]
    public float anguloLeque = 25f;

    public void DispararLeque(int quantidade)
    {
        if (prefabProjetil == null ||
            pontoDisparo == null ||
            jogador == null)
            return;

        Vector2 direcaoCentral =
            ((Vector2)jogador.position -
            (Vector2)pontoDisparo.position).normalized;

        for (int i = 0; i < quantidade; i++)
        {
            float angulo = quantidade == 1
                ? 0f
                : Mathf.Lerp(-anguloLeque, anguloLeque,
                    (float)i / (quantidade - 1));

            Vector2 direcao = Rotacionar(direcaoCentral, angulo);

            CriarProjetil(direcao);
        }
    }

    private Vector2 Rotacionar(Vector2 direcao, float angulo)
    {
        float radianos = angulo * Mathf.Deg2Rad;

        return new Vector2(
            direcao.x * Mathf.Cos(radianos) -
            direcao.y * Mathf.Sin(radianos),
            direcao.x * Mathf.Sin(radianos) +
            direcao.y * Mathf.Cos(radianos)
        );
    }

    private void CriarProjetil(Vector2 direcao)
    {
        GameObject projetil = Instantiate(
            prefabProjetil,
            pontoDisparo.position,
            Quaternion.identity
        );

        ProjetilBoss script = projetil.GetComponent<ProjetilBoss>();

        if (script != null)
            script.Inicializar(direcao);
        else
            Destroy(projetil);
    }
}
