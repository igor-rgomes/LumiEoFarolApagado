using UnityEngine;

/// <summary>Movimento do Lumi: andar, correr, pular e escalar.</summary>
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class JogadorController : MonoBehaviour
{
    [Header("Andar e correr")]
    public float velocidadeAndar = 5f;
    public float velocidadeCorrer = 8.5f;
    public float aceleracaoNoChao = 70f;
    public float aceleracaoNoAr = 45f;

    [Header("Pulo")]
    public float forcaDoPulo = 16.2f;
    public float gravidade = 4f;
    public float velocidadeMaximaDeQueda = 18f;
    [Tooltip("Tempo em que ainda dá para pular depois de sair da beirada")] public float tempoCoyote = 0.1f;
    [Tooltip("Tempo em que um pulo apertado antes da hora fica guardado")] public float bufferDoPulo = 0.12f;

    [Header("Escalada")]
    public float velocidadeEscalar = 4.5f;

    [Header("Chão")]
    public LayerMask camadaChao;

    public bool NoChao { get; private set; }
    public bool Escalando { get; private set; }
    public Vector2 Velocidade => rb.linearVelocity;

    Rigidbody2D rb;
    BoxCollider2D caixa;
    Vector3 ultimoCheckpoint;
    float contadorCoyote, contadorBuffer, bloqueioEscalada, semControle;
    int cipos;
    PlataformaMovel plataforma;
    float velocidadeHorizontal;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        caixa = GetComponent<BoxCollider2D>();
        rb.gravityScale = gravidade;
        ultimoCheckpoint = transform.position;
    }

    // As teclas são lidas no Update (todo quadro) para nenhum toque se perder...
    void Update()
    {
        contadorBuffer -= Time.deltaTime;
        if (PodeControlar && Entrada.PuloApertado) contadorBuffer = bufferDoPulo;
    }

    bool PodeControlar => GameManager.Instancia.Jogando && semControle <= 0f;

    // ...e a física é aplicada no FixedUpdate, que roda em intervalos fixos.
    void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;
        semControle -= dt;
        bloqueioEscalada -= dt;

        float h = PodeControlar ? Entrada.Horizontal : 0f;
        float v = PodeControlar ? Entrada.Vertical : 0f;

        VerificarChao();

        if (!Escalando && cipos > 0 && bloqueioEscalada <= 0f && v > 0f) ComecarEscalada();

        if (Escalando) Escalar(h, v);
        else Mover(h, dt);

        if (!GameManager.Instancia.Jogando && Escalando) rb.linearVelocity = Vector2.zero;

        if (transform.position.y < -2f) GetComponent<JogadorVida>().CairNoAbismo();
    }

    void VerificarChao()
    {
        Bounds b = caixa.bounds;
        Vector2 centro = new Vector2(b.center.x, b.min.y - 0.04f);
        Collider2D chao = Physics2D.OverlapBox(centro, new Vector2(b.size.x * 0.9f, 0.08f), 0f, camadaChao);

        plataforma = chao != null ? chao.GetComponent<PlataformaMovel>() : null;
        float vy = rb.linearVelocity.y - (plataforma != null ? plataforma.Velocidade.y : 0f);
        NoChao = chao != null && vy <= 0.5f;

        if (NoChao) contadorCoyote = tempoCoyote;
        else
        {
            contadorCoyote -= Time.fixedDeltaTime;
            plataforma = null;
        }
    }

    void Mover(float h, float dt)
    {
        float alvo = h * (Entrada.Correndo ? velocidadeCorrer : velocidadeAndar);
        float aceleracao = NoChao ? aceleracaoNoChao : aceleracaoNoAr;

        // Parar ao encostar em uma parede impede que a velocidade fique "acumulada".
        if (Mathf.Abs(rb.linearVelocity.x) < 0.01f && plataforma == null && Mathf.Abs(velocidadeHorizontal) > 2f)
            velocidadeHorizontal = 0f;
        if (semControle <= 0f)
            velocidadeHorizontal = Mathf.MoveTowards(velocidadeHorizontal, alvo, aceleracao * dt);

        Vector2 vel = new Vector2(velocidadeHorizontal, rb.linearVelocity.y);

        if (plataforma != null)
        {
            vel.x += plataforma.Velocidade.x;
            vel.y = plataforma.Velocidade.y;
        }

        if (contadorBuffer > 0f && contadorCoyote > 0f)
        {
            vel.y = forcaDoPulo;
            contadorBuffer = 0f;
            contadorCoyote = 0f;
            NoChao = false;
            AudioManager.Tocar(Som.Pulo);
            Efeitos.Explosao(transform.position + Vector3.down * 0.6f, new Color(1f, 1f, 1f, 0.8f), 4);
        }
        else if (!NoChao && vel.y > 0f && !Entrada.PuloSegurado && semControle <= 0f && bloqueioEscalada <= 0f)
        {
            vel.y *= 0.5f; // soltar o botão cedo faz um pulo mais baixo
        }

        vel.y = Mathf.Max(vel.y, -velocidadeMaximaDeQueda);
        rb.linearVelocity = vel;
    }

    void ComecarEscalada()
    {
        Escalando = true;
        rb.gravityScale = 0f;
        velocidadeHorizontal = 0f;
    }

    void PararEscalada(float espera)
    {
        Escalando = false;
        rb.gravityScale = gravidade;
        bloqueioEscalada = espera;
    }

    void Escalar(float h, float v)
    {
        rb.linearVelocity = new Vector2(h * 3f, v * velocidadeEscalar);

        if (contadorBuffer > 0f)
        {
            contadorBuffer = 0f;
            PararEscalada(0.2f);
            velocidadeHorizontal = h * velocidadeAndar;
            rb.linearVelocity = new Vector2(velocidadeHorizontal, forcaDoPulo * 0.85f);
            AudioManager.Tocar(Som.Pulo);
        }
        else if (cipos <= 0)
        {
            // Chegou ao fim do cipó: um pequeno impulso ajuda a subir na beirada.
            PararEscalada(0.2f);
            rb.linearVelocity = new Vector2(h * 3f, v > 0f ? 6f : 0f);
        }
        else if (NoChao && v < 0f) PararEscalada(0f);
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.GetComponent<Cipo>() != null) cipos++;
    }

    void OnTriggerExit2D(Collider2D outro)
    {
        if (outro.GetComponent<Cipo>() != null) cipos--;
    }

    // ----- Métodos chamados por outros scripts -----

    /// <summary>Empurra o jogador e tira o controle por um instante (dano).</summary>
    public void Empurrar(Vector2 velocidade, float duracao)
    {
        if (Escalando) PararEscalada(0.3f);
        velocidadeHorizontal = velocidade.x;
        contadorCoyote = 0f;
        semControle = duracao;
        rb.linearVelocity = velocidade;
    }

    /// <summary>Quica depois de pisar em um inimigo.</summary>
    public void Quicar(float forca)
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, forca);
        bloqueioEscalada = 0.2f;
    }

    public void SalvarCheckpoint(Vector3 posicao) { ultimoCheckpoint = posicao; }

    public void VoltarAoCheckpoint()
    {
        if (Escalando) PararEscalada(0f);
        velocidadeHorizontal = 0f;
        rb.linearVelocity = Vector2.zero;
        rb.position = ultimoCheckpoint;
        transform.position = ultimoCheckpoint;
    }
}
