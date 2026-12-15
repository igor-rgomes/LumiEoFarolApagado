using System.IO;
using UnityEngine;

/// <summary>F12 salva uma imagem da tela na pasta Prints (útil para o README do projeto).</summary>
public class CapturaDeTela : MonoBehaviour
{
    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.F12)) return;
        string pasta = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Prints"));
        Directory.CreateDirectory(pasta);
        string arquivo = Path.Combine(pasta, "print_" + System.DateTime.Now.ToString("HHmmss") + ".png");
        ScreenCapture.CaptureScreenshot(arquivo);
        Debug.Log("Print salvo em " + arquivo);
    }
}
