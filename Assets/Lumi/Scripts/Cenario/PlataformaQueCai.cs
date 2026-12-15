using UnityEngine;

/// <summary>Treme quando o jogador pisa, cai e volta depois de alguns segundos.</summary>
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PlataformaQueCai : MonoBehaviour
{
    public float tempoParaCair = 0.5f;
    public float tempoParaVoltar = 2.5f;

    enum Estado { Parada, Tremendo, Caindo }

    Estado estado = Estado.Parada;
    BoxCollider2D caixa;
    SpriteRenderer sr;
    Vector3 origem;
    float tempo, queda;

    void Awake()
    {
        caixa = GetComponent<BoxCollider2D>();
        sr = GetComponent<SpriteRenderer>();
        origem = transform.position;
    }

    void OnCollisionEnter2D(Collision2D colisao) { Pisar(colisao); }
    void OnCollisionStay2D(Collision2D colisao) { Pisar(colisao); }

    void Pisar(Collision2D colisao)
    {
        if (estado != Estado.Parada) return;
        JogadorController jogador = colisao.collider.GetComponent<JogadorController>();
        if (jogador == null || colisao.collider.bounds.min.y < caixa.bounds.max.y - 0.1f) return;
        estado = Estado.Tremendo;
        tempo = 0f;
    }

    void Update()
    {
        if (estado == Estado.Parada) return;
        tempo += Time.deltaTime;

        if (estado == Estado.Tremendo)
        {
            // Só a cor avisa do perigo: mover o colisor aqui atrapalharia o pulo.
            sr.color = Mathf.Repeat(tempo, 0.12f) < 0.06f ? Color.white : new Color(1f, 0.6f, 0.6f);
            if (tempo < tempoParaCair) return;
            estado = Estado.Caindo;
            tempo = 0f;
            queda = 0f;
            caixa.enabled = false;
            sr.color = new Color(1f, 1f, 1f, 0.6f);
        }
        else if (tempo < tempoParaVoltar)
        {
            queda += 25f * Time.deltaTime;
            transform.position += Vector3.down * queda * Time.deltaTime;
        }
        else
        {
            transform.position = origem;
            caixa.enabled = true;
            sr.color = Color.white;
            estado = Estado.Parada;
        }
    }
}
