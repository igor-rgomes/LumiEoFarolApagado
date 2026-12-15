using UnityEngine;

/// <summary>Move, apaga aos poucos e destrói um efeito visual.</summary>
[RequireComponent(typeof(SpriteRenderer))]
public class Particula : MonoBehaviour
{
    public Vector2 velocidade;
    public float gravidade;
    public float duracao = 0.5f;

    SpriteRenderer sr;
    float tempo;

    void Awake() { sr = GetComponent<SpriteRenderer>(); }

    void Update()
    {
        tempo += Time.deltaTime;
        if (tempo >= duracao) { Destroy(gameObject); return; }

        velocidade += Vector2.down * gravidade * Time.deltaTime;
        transform.position += (Vector3)(velocidade * Time.deltaTime);

        Color c = sr.color;
        c.a = 1f - tempo / duracao;
        sr.color = c;
    }
}
