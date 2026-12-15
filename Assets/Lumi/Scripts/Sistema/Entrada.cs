using UnityEngine;

/// <summary>Reúne a leitura do teclado em um só lugar. Para trocar uma tecla, basta mexer aqui.</summary>
public static class Entrada
{
    public static float Horizontal =>
        (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D) ? 1f : 0f) -
        (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A) ? 1f : 0f);

    public static float Vertical =>
        (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W) ? 1f : 0f) -
        (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S) ? 1f : 0f);

    public static bool Correndo => Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
    public static bool PuloApertado => Input.GetKeyDown(KeyCode.Space);
    public static bool PuloSegurado => Input.GetKey(KeyCode.Space);
    public static bool Pausa => Input.GetKeyDown(KeyCode.Escape);
    public static bool Mudo => Input.GetKeyDown(KeyCode.M);
}
