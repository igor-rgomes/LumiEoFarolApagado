using UnityEngine;

/// <summary>Inimigo voador: vai e volta em uma onda, definida pela função seno.</summary>
[RequireComponent(typeof(Rigidbody2D))]
public class Morcego : Inimigo
{
    public float alcance = 2.5f;
    public float altura = 0.8f;
    public float ritmo = 1.4f;

    Rigidbody2D rb;
    SpriteRenderer sr;
    Vector2 origem;
    float tempo;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        origem = transform.position;
    }

    void FixedUpdate()
    {
        if (derrotado) return;
        tempo += Time.fixedDeltaTime * ritmo;
        rb.MovePosition(origem + new Vector2(Mathf.Sin(tempo) * alcance, Mathf.Sin(tempo * 2f) * altura));
        sr.flipX = Mathf.Cos(tempo) < 0f;
    }
}
