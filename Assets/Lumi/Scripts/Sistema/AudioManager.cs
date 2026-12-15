using UnityEngine;

public enum Som { Pulo, Coleta, Cristal, Vida, Dano, Pisao, Checkpoint, Clique, Queda, Vitoria, GameOver }

/// <summary>Toca a trilha da cena e os efeitos sonoros. Existe um em cada cena.</summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instancia { get; private set; }

    [Tooltip("Fonte que toca a trilha em loop")] public AudioSource musica;
    [Tooltip("Fonte usada para os efeitos")] public AudioSource efeitos;
    [Tooltip("Um clipe para cada item do enum Som, na mesma ordem")] public AudioClip[] clipes;

    void Awake()
    {
        Instancia = this;
        AudioListener.volume = PlayerPrefs.GetInt("mudo", 0) == 1 ? 0f : 1f;
    }

    void Update()
    {
        if (!Entrada.Mudo) return;
        bool mudo = AudioListener.volume > 0f;
        AudioListener.volume = mudo ? 0f : 1f;
        PlayerPrefs.SetInt("mudo", mudo ? 1 : 0);
    }

    public static void Tocar(Som som)
    {
        if (Instancia == null) return;
        int i = (int)som;
        if (i < Instancia.clipes.Length && Instancia.clipes[i] != null)
        {
            // Variar um pouco o tom evita que sons repetidos fiquem cansativos.
            Instancia.efeitos.pitch = som == Som.Coleta || som == Som.Pulo ? Random.Range(0.95f, 1.08f) : 1f;
            Instancia.efeitos.PlayOneShot(Instancia.clipes[i]);
        }
    }

    public static void PararMusica()
    {
        if (Instancia != null) Instancia.musica.Stop();
    }
}
