using UnityEngine;

/// <summary>Vai e volta entre dois pontos. Roda antes do jogador para ele acompanhar o movimento.</summary>
[DefaultExecutionOrder(-10)]
[RequireComponent(typeof(Rigidbody2D))]
public class PlataformaMovel : MonoBehaviour
{
    public Vector2 deslocamento = new Vector2(4f, 0f);
    [Tooltip("Segundos para ir e voltar")] public float periodo = 4f;

    public Vector2 Velocidade { get; private set; }

    Rigidbody2D rb;
    Vector2 origem;
    float tempo;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        origem = transform.position;
    }

    void FixedUpdate()
    {
        tempo += Time.fixedDeltaTime;
        // PingPong vai de 0 a 1 e volta; SmoothStep suaviza as pontas do trajeto.
        float t = Mathf.SmoothStep(0f, 1f, Mathf.PingPong(tempo * 2f / periodo, 1f));
        Vector2 destino = origem + deslocamento * t;
        Velocidade = (destino - rb.position) / Time.fixedDeltaTime;
        rb.MovePosition(destino);
    }
}
