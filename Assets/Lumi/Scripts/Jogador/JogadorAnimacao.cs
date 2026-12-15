using UnityEngine;

/// <summary>Liga o movimento ao Animator por meio do parâmetro inteiro "Estado".</summary>
[RequireComponent(typeof(Animator), typeof(JogadorController), typeof(JogadorVida))]
public class JogadorAnimacao : MonoBehaviour
{
    // Os números são os mesmos usados nas transições do Animator Controller.
    const int Parado = 0, Andar = 1, Correr = 2, Pular = 3, Cair = 4, Escalar = 5, Dano = 6;
    static readonly int ParametroEstado = Animator.StringToHash("Estado");

    Animator animator;
    JogadorController controle;
    JogadorVida vida;
    SpriteRenderer sr;

    void Awake()
    {
        animator = GetComponent<Animator>();
        controle = GetComponent<JogadorController>();
        vida = GetComponent<JogadorVida>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        Vector2 v = controle.Velocidade;
        bool jogando = GameManager.Instancia.Jogando;
        float h = jogando ? Entrada.Horizontal : 0f;

        int estado;
        if (vida.Machucado) estado = Dano;
        else if (controle.Escalando) estado = Escalar;
        else if (!controle.NoChao) estado = v.y > 0.1f ? Pular : Cair;
        else if (Mathf.Abs(h) < 0.1f) estado = Parado;
        else estado = Entrada.Correndo ? Correr : Andar;

        animator.SetInteger(ParametroEstado, estado);
        // Parado no cipó, a animação de escalar congela.
        animator.speed = estado == Escalar && v.sqrMagnitude < 0.1f ? 0f : 1f;

        if (h != 0f) sr.flipX = h < 0f;
    }
}
