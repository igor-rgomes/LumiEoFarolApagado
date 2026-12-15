using UnityEngine;

/// <summary>Inimigo terrestre: patrulha e vira ao achar uma parede, um espinho ou uma beirada.</summary>
[RequireComponent(typeof(Rigidbody2D))]
public class Sombra : Inimigo
{
    public float velocidade = 2f;
    public LayerMask camadaChao;

    Rigidbody2D rb;
    SpriteRenderer sr;
    int direcao = -1;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void FixedUpdate()
    {
        if (derrotado) return;
        Vector2 frente = rb.position + Vector2.right * direcao * 0.6f;
        bool parede = Physics2D.OverlapPoint(frente, camadaChao) != null;
        bool temChao = Physics2D.OverlapPoint(frente + Vector2.down * 0.8f, camadaChao) != null;

        if (parede || !temChao) direcao = -direcao;
        else rb.MovePosition(rb.position + Vector2.right * direcao * velocidade * Time.fixedDeltaTime);

        sr.flipX = direcao < 0;
    }
}
