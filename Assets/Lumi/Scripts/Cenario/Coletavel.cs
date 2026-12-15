using UnityEngine;

public enum TipoColetavel { Fagulha, Cristal, Coracao }

/// <summary>Item que flutua no lugar e some ao ser coletado.</summary>
public class Coletavel : MonoBehaviour
{
    public TipoColetavel tipo;

    Vector3 origem;
    bool coletado;

    void Start()
    {
        origem = transform.position;
        GameManager.Instancia.Registrar(tipo);
    }

    void Update()
    {
        transform.position = origem + Vector3.up * Mathf.Sin(Time.time * 3f + origem.x) * 0.1f;
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (coletado || outro.GetComponent<JogadorController>() == null) return;
        coletado = true; // evita contar duas vezes no mesmo quadro
        GameManager.Instancia.Coletar(tipo, origem);
        Destroy(gameObject);
    }
}
