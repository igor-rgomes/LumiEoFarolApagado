using UnityEngine;

/// <summary>Move o fundo mais devagar que a câmera para dar profundidade, repetindo a imagem sem fim.</summary>
[DefaultExecutionOrder(10)] // depois da câmera
public class Parallax : MonoBehaviour
{
    [Range(0f, 1f), Tooltip("1 = acompanha a câmera (muito longe); 0 = fixo no cenário")] public float fator = 0.5f;
    public float largura = 30f;

    Transform cam;

    void Start() { cam = Camera.main.transform; }

    void LateUpdate()
    {
        float desvio = Mathf.Repeat(cam.position.x * (1f - fator), largura);
        transform.position = new Vector3(cam.position.x - desvio, cam.position.y, 0f);
    }
}
