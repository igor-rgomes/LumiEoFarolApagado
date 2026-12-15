using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Mostra vidas, pontos e itens, além das telas de pausa, derrota e conclusão.</summary>
public class HUD : MonoBehaviour
{
    [Header("Barra superior")]
    public Text vidas;
    public Text pontos;
    public Text fagulhas;
    public Text cristais;

    [Header("Mensagens")]
    public CanvasGroup titulo;
    public Text tituloNome;
    public Text tituloFrase;
    public GameObject caixaDica;
    public Text textoDica;
    public Image clarao;

    [Header("Telas")]
    public GameObject telaPausa;
    public GameObject telaFimDeJogo;
    public GameObject telaConclusao;
    public Text resumo;

    float tempoTitulo;

    public void Atualizar(int v, int p, int f, int totalF, int c, int totalC)
    {
        vidas.text = "x" + v;
        pontos.text = p.ToString("000000");
        fagulhas.text = f + "/" + totalF;
        cristais.text = c + "/" + totalC;
    }

    public void MostrarTitulo(string nome, string frase)
    {
        tituloNome.text = nome;
        tituloFrase.text = frase;
        tempoTitulo = 4f;
    }

    public void MostrarDica(string texto)
    {
        textoDica.text = texto;
        caixaDica.SetActive(true);
    }

    public void EsconderDica() { caixaDica.SetActive(false); }

    public void PiscarDano() { clarao.color = new Color(1f, 0.2f, 0.25f, 0.45f); }

    public void MostrarPausa(bool mostrar) { Abrir(telaPausa, mostrar); }

    public void MostrarFimDeJogo() { Abrir(telaFimDeJogo, true); }

    public void MostrarConclusao(int f, int totalF, int c, int totalC)
    {
        resumo.text = "Fagulhas: " + f + "/" + totalF + "\nCristais: " + c + "/" + totalC +
                      "\nBônus do farol: +1000\nPontos: " + EstadoDoJogo.Pontos;
        Abrir(telaConclusao, true);
    }

    // Seleciona o primeiro botão para a tela também funcionar só com o teclado (setas e Enter).
    void Abrir(GameObject tela, bool mostrar)
    {
        tela.SetActive(mostrar);
        if (mostrar) StartCoroutine(SelecionarBotao(tela));
    }

    // A espera evita que um pulo dado na hora em que a tela abre já aperte o botão.
    IEnumerator SelecionarBotao(GameObject tela)
    {
        yield return new WaitForSecondsRealtime(0.6f);
        Button botao = tela.GetComponentInChildren<Button>();
        if (tela.activeSelf && botao != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(botao.gameObject);
    }

    void Update()
    {
        tempoTitulo -= Time.deltaTime;
        titulo.alpha = Mathf.Clamp01(tempoTitulo);

        Color cor = clarao.color;
        cor.a = Mathf.MoveTowards(cor.a, 0f, Time.deltaTime * 1.2f);
        clarao.color = cor;
    }
}
