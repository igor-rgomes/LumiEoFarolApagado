using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Usado na tela inicial e na tela final.</summary>
public class MenuPrincipal : MonoBehaviour
{
    public GameObject painelComoJogar;
    public Text textoPontuacao;
    public bool telaFinal;

    void Start()
    {
        Time.timeScale = 1f;
        if (textoPontuacao == null) return;

        if (telaFinal)
            textoPontuacao.text = "Pontuação: " + EstadoDoJogo.Pontos + "\nFagulhas: " + EstadoDoJogo.Fagulhas +
                                  "   Cristais: " + EstadoDoJogo.Cristais + "\nRecorde: " + EstadoDoJogo.Recorde;
        else
            textoPontuacao.text = EstadoDoJogo.Recorde > 0 ? "Recorde: " + EstadoDoJogo.Recorde : "";
    }

    public void Jogar()
    {
        EstadoDoJogo.NovoJogo();
        SceneManager.LoadScene("Nivel1");
    }

    public void AlternarComoJogar()
    {
        painelComoJogar.SetActive(!painelComoJogar.activeSelf);
        AudioManager.Tocar(Som.Clique);
    }

    public void IrParaMenu() { SceneManager.LoadScene("Menu"); }

    public void Sair()
    {
        Application.Quit();
    }
}
