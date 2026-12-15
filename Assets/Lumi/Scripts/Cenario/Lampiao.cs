using UnityEngine;

/// <summary>Checkpoint: ao acender, vira o ponto de retorno do jogador.</summary>
public class Lampiao : MonoBehaviour
{
    public Sprite aceso;
    public GameObject brilho;

    bool ligado;

    void OnTriggerEnter2D(Collider2D outro)
    {
        JogadorController jogador = outro.GetComponent<JogadorController>();
        if (ligado || jogador == null) return;
        ligado = true;
        GetComponent<SpriteRenderer>().sprite = aceso;
        brilho.SetActive(true);
        jogador.SalvarCheckpoint(transform.position);
        AudioManager.Tocar(Som.Checkpoint);
        Efeitos.Explosao(transform.position + Vector3.up * 0.6f, new Color(1f, 0.9f, 0.5f), 12);
    }
}
