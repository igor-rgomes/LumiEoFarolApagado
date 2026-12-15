using UnityEngine;

/// <summary>Recebe dano, controla a invencibilidade temporária e a volta ao checkpoint.</summary>
[RequireComponent(typeof(JogadorController))]
public class JogadorVida : MonoBehaviour
{
    public float tempoInvencivel = 1.5f;

    public bool Machucado => tempoMachucado > 0f;

    JogadorController controle;
    SpriteRenderer sr;
    float invencivel, tempoMachucado;

    void Awake()
    {
        controle = GetComponent<JogadorController>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        invencivel -= Time.deltaTime;
        tempoMachucado -= Time.deltaTime;
        // Pisca enquanto está invencível para o jogador perceber que está protegido.
        sr.enabled = invencivel <= 0f || Mathf.Repeat(Time.time, 0.16f) < 0.1f;
    }

    public void ReceberDano(Vector3 origem)
    {
        if (invencivel > 0f || !GameManager.Instancia.Jogando) return;
        invencivel = tempoInvencivel;
        tempoMachucado = 0.35f;

        float lado = transform.position.x >= origem.x ? 1f : -1f;
        controle.Empurrar(new Vector2(lado * 6f, 11f), 0.3f);
        AudioManager.Tocar(Som.Dano);
        CameraSegue.Tremer(0.25f);
        Efeitos.Explosao(transform.position, new Color(1f, 0.4f, 0.4f), 10);
        GameManager.Instancia.PerderVida();
    }

    public void CairNoAbismo()
    {
        if (GameManager.Instancia.Jogando)
        {
            AudioManager.Tocar(Som.Queda);
            CameraSegue.Tremer(0.2f);
            GameManager.Instancia.PerderVida();
            invencivel = tempoInvencivel;
        }
        controle.VoltarAoCheckpoint();
    }
}
