using UnityEngine;

/// <summary>Segue o jogador com suavidade, sem mostrar o lado de fora da fase, e treme ao levar dano.</summary>
[RequireComponent(typeof(Camera))]
public class CameraSegue : MonoBehaviour
{
    public static CameraSegue Instancia { get; private set; }

    public Transform alvo;
    public float suavidade = 0.12f;
    public Vector2 tamanhoDaFase = new Vector2(100f, 20f);

    Camera cam;
    Vector3 posicao, velocidade;
    float tremor;

    void Awake()
    {
        Instancia = this;
        cam = GetComponent<Camera>();
        posicao = transform.position;
    }

    void Start()
    {
        if (alvo != null) posicao = transform.position = Limitar(alvo.position);
    }

    // LateUpdate roda depois do movimento do jogador, então a câmera nunca fica um quadro atrasada.
    void LateUpdate()
    {
        if (alvo == null || Time.deltaTime <= 0f) return;
        posicao = Vector3.SmoothDamp(posicao, Limitar(alvo.position + Vector3.up), ref velocidade, suavidade);
        tremor = Mathf.MoveTowards(tremor, 0f, Time.deltaTime);
        Vector2 sacudida = Random.insideUnitCircle * tremor;
        transform.position = posicao + (Vector3)sacudida;
    }

    Vector3 Limitar(Vector3 p)
    {
        float meiaAltura = cam.orthographicSize;
        float meiaLargura = meiaAltura * cam.aspect;
        p.x = Mathf.Clamp(p.x, meiaLargura, Mathf.Max(meiaLargura, tamanhoDaFase.x - meiaLargura));
        p.y = Mathf.Clamp(p.y, meiaAltura, Mathf.Max(meiaAltura, tamanhoDaFase.y - meiaAltura));
        p.z = -10f;
        return p;
    }

    public static void Tremer(float forca)
    {
        if (Instancia != null) Instancia.tremor = Mathf.Max(Instancia.tremor, forca);
    }
}
