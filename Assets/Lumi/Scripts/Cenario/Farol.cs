using UnityEngine;

/// <summary>Objetivo da fase: acender o farol conclui o nível.</summary>
public class Farol : MonoBehaviour
{
    public Sprite aceso;
    public GameObject brilho;

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.GetComponent<JogadorController>() == null || !GameManager.Instancia.Jogando) return;
        GetComponent<SpriteRenderer>().sprite = aceso;
        brilho.SetActive(true);
        Efeitos.Explosao(brilho.transform.position, new Color(1f, 0.9f, 0.5f), 30);
        GameManager.Instancia.ConcluirFase();
    }
}
