using UnityEngine;

/// <summary>Dados que precisam sobreviver à troca de cena (pontos, vidas, itens).</summary>
public static class EstadoDoJogo
{
    public const int VidasIniciais = 3;
    public const int VidasMaximas = 9;

    public static int Pontos;
    public static int Vidas = VidasIniciais;
    public static int Cristais;
    public static int Fagulhas;

    public static int Recorde => PlayerPrefs.GetInt("recorde", 0);

    public static void NovoJogo()
    {
        Pontos = 0;
        Vidas = VidasIniciais;
        Cristais = 0;
        Fagulhas = 0;
    }

    /// <summary>Salva a pontuação se ela for a maior até agora. Devolve true se for recorde novo.</summary>
    public static bool SalvarRecorde()
    {
        if (Pontos <= Recorde) return false;
        PlayerPrefs.SetInt("recorde", Pontos);
        PlayerPrefs.Save();
        return true;
    }
}
