using UnityEngine;

/// <summary>Base dos inimigos: causa dano ao encostar e é derrotado com um pulo na cabeça.</summary>
public abstract class Inimigo : MonoBehaviour
{
    public Sprite spriteDerrotado;

    protected bool derrotado;

    void OnTriggerEnter2D(Collider2D outro) { Encostar(outro); }
    void OnTriggerStay2D(Collider2D outro) { Encostar(outro); }

    void Encostar(Collider2D outro)
    {
        if (derrotado || !GameManager.Instancia.Jogando) return;
        JogadorVida vida = outro.GetComponent<JogadorVida>();
        if (vida == null) return;

        JogadorController jogador = outro.GetComponent<JogadorController>();
        bool veioDeCima = !jogador.NoChao && jogador.Velocidade.y < 0f &&
                          outro.bounds.min.y > transform.position.y - 0.1f;

        if (veioDeCima) Derrotar(jogador);
        else vida.ReceberDano(transform.position);
    }

    void Derrotar(JogadorController jogador)
    {
        derrotado = true;
        jogador.Quicar(12f);
        AudioManager.Tocar(Som.Pisao);
        Efeitos.Explosao(transform.position, new Color(0.6f, 0.4f, 0.85f), 10);
        GameManager.Instancia.SomarPontos(200, transform.position, Efeitos.Instancia.mais200);

        GetComponent<Collider2D>().enabled = false;
        Animator animator = GetComponent<Animator>();
        if (animator != null) animator.enabled = false;
        if (spriteDerrotado != null) GetComponent<SpriteRenderer>().sprite = spriteDerrotado;
        Destroy(gameObject, 0.4f);
    }
}
