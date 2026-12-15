using UnityEngine;

/// <summary>Mostra uma dica na tela enquanto o jogador está perto.</summary>
public class Placa : MonoBehaviour
{
    [TextArea] public string mensagem;

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.GetComponent<JogadorController>() != null) GameManager.Instancia.hud.MostrarDica(mensagem);
    }

    void OnTriggerExit2D(Collider2D outro)
    {
        if (outro.GetComponent<JogadorController>() != null) GameManager.Instancia.hud.EsconderDica();
    }
}
