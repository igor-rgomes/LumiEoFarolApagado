using UnityEngine;

/// <summary>Cria os efeitos visuais rápidos: partículas e textos que sobem ("+100").</summary>
public class Efeitos : MonoBehaviour
{
    public static Efeitos Instancia { get; private set; }

    public Sprite pixel;
    public Sprite mais100, mais200, mais500, maisVida;

    void Awake() { Instancia = this; }

    public static void Explosao(Vector3 posicao, Color cor, int quantidade)
    {
        if (Instancia == null) return;
        for (int i = 0; i < quantidade; i++)
        {
            Particula p = Criar(Instancia.pixel, posicao, cor);
            p.velocidade = Random.insideUnitCircle * 6f + Vector2.up * 2f;
            p.gravidade = 12f;
            p.duracao = Random.Range(0.3f, 0.6f);
            p.transform.localScale = Vector3.one * Random.Range(0.4f, 0.9f);
        }
    }

    public static void Texto(Vector3 posicao, Sprite sprite)
    {
        if (Instancia == null || sprite == null) return;
        Particula p = Criar(sprite, posicao + Vector3.up * 0.5f, Color.white);
        p.velocidade = Vector2.up * 2f;
        p.duracao = 0.8f;
    }

    static Particula Criar(Sprite sprite, Vector3 posicao, Color cor)
    {
        GameObject go = new GameObject("Efeito");
        go.transform.position = posicao;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = cor;
        sr.sortingOrder = 30;
        return go.AddComponent<Particula>();
    }
}
