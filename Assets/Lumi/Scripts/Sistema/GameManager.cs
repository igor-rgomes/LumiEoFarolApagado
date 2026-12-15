using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Controla as regras da fase: coleta, vidas, pausa, derrota e vitória.</summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instancia { get; private set; }

    [Header("Fase")]
    public string nomeDaFase = "Fase";
    [TextArea] public string fraseDaFase = "";
    public string proximaCena = "Menu";

    [Header("Referências")]
    public HUD hud;
    [Tooltip("Camada escura que some conforme as fagulhas são coletadas")] public SpriteRenderer escuridao;
    [Range(0f, 1f)] public float escuridaoInicial = 0.45f;

    public bool Jogando { get; private set; }

    int fagulhasNaFase, fagulhasColetadas, cristaisNaFase, cristaisColetados;
    int pontosNoInicio, cristaisNoInicio, fagulhasNoInicio;
    bool pausado;

    void Awake()
    {
        Instancia = this;
        Time.timeScale = 1f;
        Jogando = true;
        if (EstadoDoJogo.Vidas <= 0) EstadoDoJogo.NovoJogo();

        // Guarda os valores para poder desfazer tudo se o jogador recomeçar a fase.
        pontosNoInicio = EstadoDoJogo.Pontos;
        cristaisNoInicio = EstadoDoJogo.Cristais;
        fagulhasNoInicio = EstadoDoJogo.Fagulhas;
    }

    void Start()
    {
        hud.MostrarTitulo(nomeDaFase, fraseDaFase);
        AtualizarTela();
    }

    void Update()
    {
        if (Entrada.Pausa && (Jogando || pausado)) AlternarPausa();

        if (escuridao != null)
        {
            float progresso = fagulhasNaFase > 0 ? (float)fagulhasColetadas / fagulhasNaFase : 0f;
            Color c = escuridao.color;
            c.a = Mathf.MoveTowards(c.a, escuridaoInicial * (1f - progresso), Time.deltaTime * 0.3f);
            escuridao.color = c;
        }
    }

    /// <summary>Cada item se registra ao nascer, e assim a fase sabe o total sem contagem manual.</summary>
    public void Registrar(TipoColetavel tipo)
    {
        if (tipo == TipoColetavel.Fagulha) fagulhasNaFase++;
        if (tipo == TipoColetavel.Cristal) cristaisNaFase++;
        AtualizarTela();
    }

    public void Coletar(TipoColetavel tipo, Vector3 posicao)
    {
        Efeitos fx = Efeitos.Instancia;
        switch (tipo)
        {
            case TipoColetavel.Fagulha:
                fagulhasColetadas++;
                EstadoDoJogo.Fagulhas++;
                SomarPontos(100, posicao, fx.mais100);
                Efeitos.Explosao(posicao, new Color(1f, 0.85f, 0.3f), 6);
                AudioManager.Tocar(Som.Coleta);
                break;
            case TipoColetavel.Cristal:
                cristaisColetados++;
                EstadoDoJogo.Cristais++;
                SomarPontos(500, posicao, fx.mais500);
                Efeitos.Explosao(posicao, new Color(0.5f, 0.9f, 1f), 14);
                AudioManager.Tocar(Som.Cristal);
                break;
            case TipoColetavel.Coracao:
                EstadoDoJogo.Vidas = Mathf.Min(EstadoDoJogo.Vidas + 1, EstadoDoJogo.VidasMaximas);
                Efeitos.Texto(posicao, fx.maisVida);
                Efeitos.Explosao(posicao, new Color(1f, 0.4f, 0.5f), 10);
                AudioManager.Tocar(Som.Vida);
                break;
        }
        AtualizarTela();
    }

    public void SomarPontos(int valor, Vector3 posicao, Sprite texto)
    {
        EstadoDoJogo.Pontos += valor;
        Efeitos.Texto(posicao, texto);
        AtualizarTela();
    }

    /// <summary>Tira uma vida. Devolve true se o jogador ainda pode continuar.</summary>
    public bool PerderVida()
    {
        EstadoDoJogo.Vidas--;
        AtualizarTela();
        hud.PiscarDano();
        if (EstadoDoJogo.Vidas > 0) return true;

        Jogando = false;
        EstadoDoJogo.SalvarRecorde();
        AudioManager.PararMusica();
        AudioManager.Tocar(Som.GameOver);
        hud.MostrarFimDeJogo();
        return false;
    }

    public void ConcluirFase()
    {
        if (!Jogando) return;
        Jogando = false;
        fagulhasColetadas = fagulhasNaFase; // o farol aceso ilumina a fase inteira
        EstadoDoJogo.Pontos += 1000;
        EstadoDoJogo.SalvarRecorde();
        AudioManager.PararMusica();
        AudioManager.Tocar(Som.Vitoria);
        AtualizarTela();
        hud.MostrarConclusao(EstadoDoJogo.Fagulhas - fagulhasNoInicio, fagulhasNaFase, cristaisColetados, cristaisNaFase);
    }

    void AtualizarTela()
    {
        hud.Atualizar(EstadoDoJogo.Vidas, EstadoDoJogo.Pontos,
            EstadoDoJogo.Fagulhas - fagulhasNoInicio, fagulhasNaFase, cristaisColetados, cristaisNaFase);
    }

    // ----- Métodos ligados aos botões da interface -----

    public void AlternarPausa()
    {
        pausado = !pausado;
        Jogando = !pausado;
        Time.timeScale = pausado ? 0f : 1f;
        hud.MostrarPausa(pausado);
        AudioManager.Tocar(Som.Clique);
    }

    public void ProximaFase() { Carregar(proximaCena); }

    public void ReiniciarFase()
    {
        EstadoDoJogo.Vidas = EstadoDoJogo.VidasIniciais;
        EstadoDoJogo.Pontos = pontosNoInicio;
        EstadoDoJogo.Cristais = cristaisNoInicio;
        EstadoDoJogo.Fagulhas = fagulhasNoInicio;
        Carregar(SceneManager.GetActiveScene().name);
    }

    public void VoltarAoMenu() { Carregar("Menu"); }

    void Carregar(string cena)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(cena);
    }
}
