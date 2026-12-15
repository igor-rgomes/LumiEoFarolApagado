using UnityEngine;

/// <summary>Obstáculo fixo: tira uma vida de quem encostar.</summary>
public class Espinho : MonoBehaviour
{
    void OnTriggerStay2D(Collider2D outro)
    {
        JogadorVida vida = outro.GetComponent<JogadorVida>();
        if (vida != null) vida.ReceberDano(transform.position);
    }
}
