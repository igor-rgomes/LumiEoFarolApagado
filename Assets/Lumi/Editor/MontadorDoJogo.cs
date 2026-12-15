using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Build.Reporting;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

/// <summary>
/// Ferramenta do editor (não vai para o jogo final). Lê as fases desenhadas em texto na pasta Niveis e monta
/// animações, prefabs e cenas. Use o menu "Lumi" no topo da Unity.
/// </summary>
public static class MontadorDoJogo
{
    const string Raiz = "Assets/Lumi/";
    const string Sprites = Raiz + "Sprites/";
    const string Animacoes = Raiz + "Animacoes/";
    const string Prefabs = Raiz + "Prefabs/";
    const string Cenas = Raiz + "Cenas/";
    const string Tiles = Raiz + "Tiles/";
    const int CamadaChao = 8;
    const int CamadaJogador = 9;

    class Fase
    {
        public string cena, arquivo, mundo, musica, nome, frase, proxima;
    }

    static readonly Fase[] Fases =
    {
        new Fase { cena = "Nivel1", arquivo = "nivel1", mundo = "floresta", musica = "musica_nivel1", proxima = "Nivel2",
            nome = "Fase 1 - Bosque Adormecido", frase = "A noite caiu cedo demais. Siga as fagulhas, Lumi." },
        new Fase { cena = "Nivel2", arquivo = "nivel2", mundo = "caverna", musica = "musica_nivel2", proxima = "Nivel3",
            nome = "Fase 2 - Gruta dos Ecos", frase = "As Sombras se escondem onde a luz não chega." },
        new Fase { cena = "Nivel3", arquivo = "nivel3", mundo = "torre", musica = "musica_nivel3", proxima = "Final",
            nome = "Fase 3 - Torre do Amanhecer", frase = "Falta só um farol. O sol está esperando." },
    };

    static readonly Dictionary<char, string> Dicas = new Dictionary<char, string>
    {
        { '1', "Use as SETAS ou A e D para andar." },
        { '2', "ESPAÇO pula. Segure para pular mais alto." },
        { '3', "Pule em cima das Sombras para derrotá-las. Encostar de lado machuca!" },
        { '4', "Segure SHIFT para correr. Pulos correndo vão mais longe." },
        { '5', "Segure SETA PARA CIMA ou W no cipó para escalar." },
        { '6', "Lampiões acesos guardam o seu caminho." },
        { '7', "Espinhos tiram uma vida. Olhe antes de pular." },
        { '8', "A plataforma vai e volta. Espere o momento certo." },
        { '9', "Estas tábuas caem. Não fique parado!" },
    };

    // ======================= MENU =======================

    [InitializeOnLoadMethod]
    static void PerguntarNaPrimeiraVez()
    {
        EditorApplication.delayCall += () =>
        {
            if (Application.isBatchMode || File.Exists(Cenas + "Menu.unity") || SessionState.GetBool("lumi_perguntou", false)) return;
            SessionState.SetBool("lumi_perguntou", true);
            if (EditorUtility.DisplayDialog("Lumi e o Farol Apagado",
                "As cenas do jogo ainda não foram montadas. Montar agora?", "Montar", "Depois")) Montar();
        };
    }

    [MenuItem("Lumi/1 - Montar o jogo")]
    public static void Montar()
    {
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("Lumi", "Pare o jogo (botão Play) antes de montar.", "OK");
            return;
        }
        if (File.Exists(Cenas + "Menu.unity") && !Application.isBatchMode &&
            !EditorUtility.DisplayDialog("Lumi", "Montar de novo apaga as mudanças feitas nas cenas, nos prefabs e nas animações. Continuar?", "Sim", "Não"))
            return;

        try
        {
            Barra("Configurando o projeto", 0.05f);
            ConfigurarProjeto();
            foreach (string pasta in new[] { Animacoes, Prefabs, Cenas, Tiles })
            {
                AssetDatabase.DeleteAsset(pasta.TrimEnd('/'));
                Directory.CreateDirectory(pasta);
            }
            AssetDatabase.Refresh();

            Barra("Importando sprites", 0.15f);
            ConfigurarSprites();
            Barra("Criando animações", 0.4f);
            CriarAnimacoes();
            Barra("Criando prefabs", 0.5f);
            CriarPrefabs();
            AssetDatabase.SaveAssets();

            List<EditorBuildSettingsScene> lista = new List<EditorBuildSettingsScene>();
            Barra("Montando o menu", 0.6f);
            lista.Add(new EditorBuildSettingsScene(CriarMenu(), true));
            for (int i = 0; i < Fases.Length; i++)
            {
                Barra("Montando " + Fases[i].nome, 0.65f + i * 0.1f);
                lista.Add(new EditorBuildSettingsScene(CriarFase(Fases[i]), true));
            }
            Barra("Montando o final", 0.95f);
            lista.Add(new EditorBuildSettingsScene(CriarFinal(), true));
            EditorBuildSettings.scenes = lista.ToArray();
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(Cenas + "Menu.unity");
        }
        finally { EditorUtility.ClearProgressBar(); }

        Debug.Log("Lumi: jogo montado. Aperte Play para testar.");
        if (!Application.isBatchMode && !VerificarTeclado())
            EditorUtility.DisplayDialog("Lumi", "Pronto! Aperte o botão Play, no topo da Unity, para testar.", "OK");
    }

    [MenuItem("Lumi/2 - Gerar o executável")]
    public static void GerarExecutavel()
    {
        if (!File.Exists(Cenas + "Menu.unity"))
        {
            EditorUtility.DisplayDialog("Lumi", "Use primeiro o menu Lumi > 1 - Montar o jogo.", "OK");
            return;
        }

        BuildTarget alvo = BuildTarget.StandaloneWindows64;
        string sistema = "Windows", arquivo = "LumiEoFarolApagado.exe";
        if (Application.platform == RuntimePlatform.OSXEditor)
        { alvo = BuildTarget.StandaloneOSX; sistema = "Mac"; arquivo = "LumiEoFarolApagado.app"; }
        else if (Application.platform == RuntimePlatform.LinuxEditor)
        { alvo = BuildTarget.StandaloneLinux64; sistema = "Linux"; arquivo = "LumiEoFarolApagado.x86_64"; }

        string pasta = "Build/Lumi-" + sistema;
        if (Directory.Exists(pasta)) Directory.Delete(pasta, true);
        Directory.CreateDirectory(pasta);

        BuildPlayerOptions opcoes = new BuildPlayerOptions
        {
            scenes = System.Array.ConvertAll(EditorBuildSettings.scenes, s => s.path),
            locationPathName = pasta + "/" + arquivo,
            target = alvo,
            options = BuildOptions.None
        };
        BuildReport relatorio = BuildPipeline.BuildPlayer(opcoes);
        if (relatorio.summary.result != BuildResult.Succeeded)
        {
            EditorUtility.DisplayDialog("Lumi", "O executável não foi gerado. Veja as mensagens em vermelho na janela Console.", "OK");
            return;
        }

        foreach (string extra in Directory.GetDirectories(pasta, "*DoNotShip*")) Directory.Delete(extra, true);

        // O .zip do .NET não guarda a permissão de execução, que o Mac e o Linux exigem.
        string aviso = "Pasta gerada: " + pasta + "\n\nCompacte essa pasta pelo próprio sistema antes de enviar.";
        if (alvo == BuildTarget.StandaloneWindows64)
        {
            string zip = pasta + ".zip";
            if (File.Exists(zip)) File.Delete(zip);
            ZipFile.CreateFromDirectory(pasta, zip);
            aviso = "Arquivo pronto para entregar:\n" + zip;
        }
        EditorUtility.DisplayDialog("Lumi", aviso, "OK");
        EditorUtility.RevealInFinder(pasta);
    }

    static void Barra(string texto, float valor) { EditorUtility.DisplayProgressBar("Montando o jogo", texto, valor); }

    // ======================= PROJETO =======================

    static void ConfigurarProjeto()
    {
        PlayerSettings.productName = "Lumi e o Farol Apagado";
        PlayerSettings.companyName = "Projeto Lumi";
        PlayerSettings.runInBackground = true;
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;

        Object[] tags = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
        if (tags.Length == 0) return;
        SerializedObject so = new SerializedObject(tags[0]);
        SerializedProperty camadas = so.FindProperty("layers");
        if (camadas == null || camadas.arraySize <= CamadaJogador) return;
        camadas.GetArrayElementAtIndex(CamadaChao).stringValue = "Chao";
        camadas.GetArrayElementAtIndex(CamadaJogador).stringValue = "Jogador";
        so.ApplyModifiedProperties();
    }

    /// <summary>O jogo usa a classe Input. Se o projeto estiver só com o sistema novo, corrige e reabre a Unity.</summary>
    static bool VerificarTeclado()
    {
#if ENABLE_LEGACY_INPUT_MANAGER
        return false;
#else
        Object[] ajustes = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
        SerializedProperty entrada = ajustes.Length > 0 ? new SerializedObject(ajustes[0]).FindProperty("activeInputHandler") : null;
        if (entrada == null)
        {
            EditorUtility.DisplayDialog("Lumi", "Em Edit > Project Settings > Player > Other Settings, mude \"Active Input Handling\" para \"Both\".", "OK");
            return true;
        }
        entrada.intValue = 2; // 2 = Both
        entrada.serializedObject.ApplyModifiedProperties();
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Lumi", "Jogo montado! A Unity vai reabrir uma vez para ativar o teclado. Depois é só apertar Play.", "OK");
        EditorApplication.OpenProject(Directory.GetCurrentDirectory());
        return true;
#endif
    }

    static void ConfigurarSprites()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { Sprites.TrimEnd('/') }))
        {
            string caminho = AssetDatabase.GUIDToAssetPath(guid);
            TextureImporter imp = AssetImporter.GetAtPath(caminho) as TextureImporter;
            if (imp == null) continue;

            TextureImporterSettings cfg = new TextureImporterSettings();
            imp.ReadTextureSettings(cfg);
            cfg.textureType = TextureImporterType.Sprite;
            cfg.spriteMode = (int)SpriteImportMode.Single;
            cfg.spritePixelsPerUnit = 16f;
            cfg.spriteMeshType = SpriteMeshType.FullRect;
            cfg.spriteBorder = caminho.Contains("/UI/painel") || caminho.Contains("/UI/botao") ? Vector4.one * 7f : Vector4.zero;
            cfg.filterMode = FilterMode.Point;
            cfg.wrapMode = TextureWrapMode.Clamp;
            cfg.mipmapEnabled = false;
            cfg.alphaIsTransparency = true;
            imp.SetTextureSettings(cfg);
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.SaveAndReimport();
        }
    }

    static T Carregar<T>(string caminho) where T : Object
    {
        T asset = AssetDatabase.LoadAssetAtPath<T>(caminho);
        if (asset == null) Debug.LogError("Lumi: arquivo não encontrado: " + caminho);
        return asset;
    }

    static Sprite Spr(string nome) { return Carregar<Sprite>(Sprites + nome + ".png"); }
    static AudioClip Clipe(string nome) { return Carregar<AudioClip>(Raiz + "Audio/" + nome); }
    static GameObject Prefab(string nome) { return Carregar<GameObject>(Prefabs + nome + ".prefab"); }
    static Font Fonte(bool negrito) { return Carregar<Font>(Raiz + "Fontes/PixelifySans-" + (negrito ? "Bold" : "Regular") + ".ttf"); }

    // ======================= ANIMAÇÕES =======================

    static AnimationClip CriarClipe(string nome, string prefixo, int quadros, float fps, bool repetir = true)
    {
        AnimationClip clipe = new AnimationClip { frameRate = fps };
        ObjectReferenceKeyframe[] chaves = new ObjectReferenceKeyframe[quadros + 1];
        for (int i = 0; i <= quadros; i++)
            chaves[i] = new ObjectReferenceKeyframe { time = i / fps, value = Spr(prefixo + "_" + Mathf.Min(i, quadros - 1)) };
        AnimationUtility.SetObjectReferenceCurve(clipe, EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite"), chaves);

        AnimationClipSettings cfg = AnimationUtility.GetAnimationClipSettings(clipe);
        cfg.loopTime = repetir;
        AnimationUtility.SetAnimationClipSettings(clipe, cfg);
        AssetDatabase.CreateAsset(clipe, Animacoes + nome + ".anim");
        return clipe;
    }

    static void CriarAnimacoes()
    {
        // Jogador: uma transição de "Any State" para cada estado, escolhida pelo inteiro "Estado".
        AnimatorController jogador = AnimatorController.CreateAnimatorControllerAtPath(Animacoes + "Jogador.controller");
        jogador.AddParameter("Estado", AnimatorControllerParameterType.Int);
        AnimatorStateMachine maquina = jogador.layers[0].stateMachine;
        string[] nomes = { "parado", "andar", "correr", "pular", "cair", "escalar", "dano" };
        int[] quadros = { 4, 6, 6, 2, 2, 4, 1 };
        float[] fps = { 5f, 10f, 14f, 8f, 8f, 8f, 5f };
        for (int i = 0; i < nomes.Length; i++)
        {
            AnimatorState estado = maquina.AddState(nomes[i], new Vector3(320f, i * 60f, 0f));
            estado.motion = CriarClipe("jogador_" + nomes[i], "Jogador/" + nomes[i], quadros[i], fps[i]);
            AnimatorStateTransition t = maquina.AddAnyStateTransition(estado);
            t.AddCondition(AnimatorConditionMode.Equals, i, "Estado");
            t.duration = 0f;
            t.hasExitTime = false;
            t.canTransitionToSelf = false;
            if (i == 0) maquina.defaultState = estado;
        }
        EditorUtility.SetDirty(jogador);

        CriarControladorSimples("Sombra", "Inimigos/sombra", 4, 7f);
        CriarControladorSimples("Morcego", "Inimigos/morcego", 4, 10f);
        CriarControladorSimples("Fagulha", "Itens/fagulha", 4, 8f);
        CriarControladorSimples("Cristal", "Itens/cristal", 4, 6f);
        CriarControladorSimples("Coracao", "Itens/coracao", 2, 3f);
    }

    static void CriarControladorSimples(string nome, string prefixo, int quadros, float fps)
    {
        AnimatorController c = AnimatorController.CreateAnimatorControllerAtPath(Animacoes + nome + ".controller");
        AnimatorState estado = c.layers[0].stateMachine.AddState(nome);
        estado.motion = CriarClipe(nome.ToLowerInvariant(), prefixo, quadros, fps);
        c.layers[0].stateMachine.defaultState = estado;
        EditorUtility.SetDirty(c);
    }

    static void Animar(GameObject go, string controlador)
    {
        Animator a = go.GetComponent<Animator>();
        if (a == null) a = go.AddComponent<Animator>();
        a.runtimeAnimatorController = Carregar<RuntimeAnimatorController>(Animacoes + controlador + ".controller");
    }

    // ======================= PREFABS =======================

    static GameObject Objeto(string nome, string sprite, int ordem)
    {
        GameObject go = new GameObject(nome);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Spr(sprite);
        sr.sortingOrder = ordem;
        return go;
    }

    static BoxCollider2D Caixa(GameObject go, float largura, float altura, float x, float y, bool gatilho)
    {
        BoxCollider2D c = go.GetComponent<BoxCollider2D>();
        if (c == null) c = go.AddComponent<BoxCollider2D>();
        c.size = new Vector2(largura, altura);
        c.offset = new Vector2(x, y);
        c.isTrigger = gatilho;
        return c;
    }

    static Rigidbody2D CorpoCinematico(GameObject go)
    {
        Rigidbody2D rb = go.GetComponent<Rigidbody2D>();
        if (rb == null) rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        return rb;
    }

    static void Salvar(GameObject go)
    {
        PrefabUtility.SaveAsPrefabAsset(go, Prefabs + go.name + ".prefab");
        Object.DestroyImmediate(go);
    }

    static GameObject Brilho(Transform pai, Vector3 posicao, float escala, int ordem)
    {
        GameObject b = Objeto("Brilho", "Cenario/brilho", ordem);
        b.transform.SetParent(pai, false);
        b.transform.localPosition = posicao;
        b.transform.localScale = Vector3.one * escala;
        return b;
    }

    static void CriarPrefabs()
    {
        PhysicsMaterial2D semAtrito = new PhysicsMaterial2D("SemAtrito") { friction = 0f, bounciness = 0f };
        AssetDatabase.CreateAsset(semAtrito, Prefabs + "SemAtrito.physicsMaterial2D");

        // Jogador
        GameObject go = Objeto("Jogador", "Jogador/parado_0", 10);
        go.layer = CamadaJogador;
        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
        Caixa(go, 0.6f, 1.25f, 0f, -0.0625f, false).sharedMaterial = semAtrito;
        go.AddComponent<JogadorController>().camadaChao = 1 << CamadaChao;
        go.AddComponent<JogadorVida>();
        Animar(go, "Jogador");
        go.AddComponent<JogadorAnimacao>();
        Brilho(go.transform, Vector3.zero, 1.1f, 6);
        Salvar(go);

        // Inimigos
        go = Objeto("Sombra", "Inimigos/sombra_0", 9);
        CorpoCinematico(go);
        Caixa(go, 0.8f, 0.8f, 0f, -0.1f, true);
        Sombra sombra = go.AddComponent<Sombra>();
        sombra.camadaChao = 1 << CamadaChao;
        sombra.spriteDerrotado = Spr("Inimigos/sombra_morta");
        Animar(go, "Sombra");
        Salvar(go);

        go = Objeto("Morcego", "Inimigos/morcego_0", 9);
        CorpoCinematico(go);
        Caixa(go, 0.9f, 0.6f, 0f, 0f, true);
        go.AddComponent<Morcego>();
        Animar(go, "Morcego");
        Salvar(go);

        // Itens
        CriarItem("Fagulha", "Itens/fagulha_0", TipoColetavel.Fagulha);
        CriarItem("Cristal", "Itens/cristal_0", TipoColetavel.Cristal);
        CriarItem("Coracao", "Itens/coracao_0", TipoColetavel.Coracao);

        // Cenário
        go = Objeto("Espinho", "Cenario/espinho", 2);
        Caixa(go, 0.7f, 0.5f, 0f, -0.2f, true);
        go.AddComponent<Espinho>();
        Salvar(go);

        go = Objeto("Lampiao", "Cenario/lampiao_0", 2);
        Caixa(go, 1f, 2f, 0f, 0f, true);
        Lampiao lampiao = go.AddComponent<Lampiao>();
        lampiao.aceso = Spr("Cenario/lampiao_1");
        lampiao.brilho = Brilho(go.transform, new Vector3(0f, 0.6f, 0f), 0.8f, 6);
        lampiao.brilho.SetActive(false);
        Salvar(go);

        go = Objeto("Farol", "Cenario/farol_0", 2);
        Caixa(go, 1.6f, 5f, 0f, -0.5f, true);
        Farol farol = go.AddComponent<Farol>();
        farol.aceso = Spr("Cenario/farol_1");
        farol.brilho = Brilho(go.transform, new Vector3(0f, 1.7f, 0f), 2.5f, 6);
        farol.brilho.SetActive(false);
        Salvar(go);

        go = Objeto("Placa", "Cenario/placa", 2);
        Caixa(go, 2.5f, 3f, 0f, 1f, true);
        go.AddComponent<Placa>();
        Salvar(go);

        go = Objeto("PlataformaMovel", "Cenario/plataforma_movel", 3);
        go.layer = CamadaChao;
        CorpoCinematico(go);
        Caixa(go, 3f, 0.625f, 0f, 0f, false);
        go.AddComponent<PlataformaMovel>();
        Salvar(go);

        go = Objeto("PlataformaQueCai", "Cenario/plataforma_cai", 3);
        go.layer = CamadaChao;
        CorpoCinematico(go).interpolation = RigidbodyInterpolation2D.None;
        Caixa(go, 2f, 0.625f, 0f, 0f, false);
        go.AddComponent<PlataformaQueCai>();
        Salvar(go);
    }

    static void CriarItem(string nome, string sprite, TipoColetavel tipo)
    {
        GameObject go = Objeto(nome, sprite, 8);
        CircleCollider2D c = go.AddComponent<CircleCollider2D>();
        c.radius = 0.45f;
        c.isTrigger = true;
        go.AddComponent<Coletavel>().tipo = tipo;
        Animar(go, nome);
        Salvar(go);
    }

    // ======================= CENAS =======================

    static Camera NovaCena(string mundo, string musica)
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject camGo = new GameObject("Camera Principal") { tag = "MainCamera" };
        camGo.transform.position = new Vector3(15f, 8.4375f, -10f);
        Camera cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 8.4375f; // 270 pixels de altura a 16 pixels por unidade
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.07f, 0.06f, 0.15f);
        camGo.AddComponent<AudioListener>();

        // Três camadas de fundo, cada uma com quatro cópias lado a lado.
        float[] fatores = { 0.97f, 0.85f, 0.7f };
        GameObject fundos = new GameObject("Fundos");
        for (int i = 0; i < 3; i++)
        {
            GameObject camada = new GameObject("Fundo " + i);
            camada.transform.SetParent(fundos.transform);
            camada.transform.position = new Vector3(15f, 8.4375f, 0f);
            camada.AddComponent<Parallax>().fator = fatores[i];
            for (int k = -1; k <= 2; k++)
            {
                GameObject parte = Objeto("Parte " + k, "Fundos/" + mundo + "_" + i, -100 + i);
                parte.transform.SetParent(camada.transform, false);
                parte.transform.localPosition = new Vector3(k * 30f, 0f, 0f);
            }
        }

        GameObject sistema = new GameObject("Sistema");
        AudioManager audio = sistema.AddComponent<AudioManager>();
        audio.musica = sistema.AddComponent<AudioSource>();
        audio.musica.clip = Clipe(musica + ".ogg");
        audio.musica.loop = true;
        audio.musica.volume = 0.45f;
        audio.efeitos = sistema.AddComponent<AudioSource>();
        audio.efeitos.playOnAwake = false;
        audio.efeitos.volume = 0.8f;
        string[] sons = { "pulo", "coleta", "cristal", "vida", "dano", "pisao", "checkpoint", "clique", "queda", "vitoria", "gameover" };
        audio.clipes = System.Array.ConvertAll(sons, s => Clipe(s + ".wav"));
        sistema.AddComponent<CapturaDeTela>();
        return cam;
    }

    static string SalvarCena(string nome)
    {
        string caminho = Cenas + nome + ".unity";
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), caminho);
        return caminho;
    }

    static TileBase TileDoMundo(string mundo, int mascara)
    {
        string caminho = Tiles + mundo + "_" + mascara.ToString("00") + ".asset";
        Tile tile = AssetDatabase.LoadAssetAtPath<Tile>(caminho);
        if (tile != null) return tile;
        tile = ScriptableObject.CreateInstance<Tile>();
        tile.sprite = Spr("Tiles/" + mundo + "_" + mascara.ToString("00"));
        tile.colliderType = Tile.ColliderType.Grid;
        AssetDatabase.CreateAsset(tile, caminho);
        return tile;
    }

    static GameObject Colocar(string prefab, float x, float y, Transform pai)
    {
        GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(Prefab(prefab));
        go.transform.SetParent(pai);
        go.transform.position = new Vector3(x, y, 0f);
        return go;
    }

    static string CriarFase(Fase fase)
    {
        string[] linhas = File.ReadAllText(Raiz + "Niveis/" + fase.arquivo + ".txt").Replace("\r", "").Trim('\n').Split('\n');
        int altura = linhas.Length, largura = linhas[0].Length;
        // y = 0 é a linha de baixo do arquivo.
        System.Func<int, int, char> em = (x, y) =>
            x < 0 || x >= largura || y < 0 ? '#' : y >= altura ? '.' : linhas[altura - 1 - y][x];

        Camera cam = NovaCena(fase.mundo, fase.musica);
        CameraSegue segue = cam.gameObject.AddComponent<CameraSegue>();
        segue.tamanhoDaFase = new Vector2(largura, altura);

        GameObject sombraTela = Objeto("Escuridao", "Cenario/pixel", 5);
        sombraTela.transform.SetParent(cam.transform, false);
        sombraTela.transform.localPosition = new Vector3(0f, 0f, 10f);
        sombraTela.transform.localScale = new Vector3(240f, 100f, 1f);
        SpriteRenderer escuridao = sombraTela.GetComponent<SpriteRenderer>();
        escuridao.color = new Color(0.03f, 0.02f, 0.1f, 0.45f);

        // Terreno: um Tilemap com os colisores unidos em um só (evita tropeçar na emenda dos blocos).
        GameObject grade = new GameObject("Grade");
        grade.AddComponent<Grid>();
        GameObject terreno = new GameObject("Terreno") { layer = CamadaChao };
        terreno.transform.SetParent(grade.transform);
        Tilemap mapa = terreno.AddComponent<Tilemap>();
        terreno.AddComponent<TilemapRenderer>().sortingOrder = 0;
        for (int y = 0; y < altura; y++)
            for (int x = 0; x < largura; x++)
            {
                if (em(x, y) != '#') continue;
                int mascara = (em(x, y + 1) != '#' ? 1 : 0) | (em(x + 1, y) != '#' ? 2 : 0) |
                              (em(x, y - 1) != '#' ? 4 : 0) | (em(x - 1, y) != '#' ? 8 : 0);
                mapa.SetTile(new Vector3Int(x, y, 0), TileDoMundo(fase.mundo, mascara));
            }
        Rigidbody2D corpo = terreno.AddComponent<Rigidbody2D>();
        corpo.bodyType = RigidbodyType2D.Static;
        CompositeCollider2D composto = terreno.AddComponent<CompositeCollider2D>();
        composto.geometryType = CompositeCollider2D.GeometryType.Polygons;
        TilemapCollider2D colisor = terreno.AddComponent<TilemapCollider2D>();
        colisor.compositeOperation = Collider2D.CompositeOperation.Merge;
        colisor.ProcessTilemapChanges();
        composto.GenerateGeometry();

        // Paredes invisíveis nas pontas da fase.
        for (int lado = 0; lado < 2; lado++)
        {
            GameObject parede = new GameObject("Limite") { layer = CamadaChao };
            parede.transform.position = new Vector3(lado == 0 ? -0.5f : largura + 0.5f, altura, 0f);
            Caixa(parede, 1f, altura * 4f, 0f, 0f, false);
        }

        Transform objetos = new GameObject("Objetos").transform;
        Transform enfeites = new GameObject("Enfeites").transform;
        Transform jogador = null;

        for (int y = 0; y < altura; y++)
            for (int x = 0; x < largura; x++)
            {
                float cx = x + 0.5f, cy = y + 0.5f;
                char c = em(x, y);
                switch (c)
                {
                    case 'P': jogador = Colocar("Jogador", cx, y + 0.7f, null).transform; break;
                    case 'o': Colocar("Fagulha", cx, cy, objetos); break;
                    case 'C': Colocar("Cristal", cx, cy, objetos); break;
                    case '+': Colocar("Coracao", cx, cy, objetos); break;
                    case 'E': Colocar("Sombra", cx, cy, objetos); break;
                    case 'B': Colocar("Morcego", cx, cy, objetos); break;
                    case '^': Colocar("Espinho", cx, cy, objetos); break;
                    case 'L': Colocar("Lampiao", cx, y + 1f, objetos); break;
                    case 'F': Colocar("Farol", cx, y + 3f, objetos); break;
                    case 'M': Colocar("PlataformaMovel", x + 1.5f, y + 0.6875f, objetos); break;
                    case 'V':
                        Colocar("PlataformaMovel", x + 1.5f, y + 0.6875f, objetos)
                            .GetComponent<PlataformaMovel>().deslocamento = new Vector2(0f, 5f);
                        break;
                    case 'Q': Colocar("PlataformaQueCai", x + 1f, y + 0.6875f, objetos); break;
                    case 'H': if (em(x, y - 1) != 'H') CriarCipo(x, y, em, objetos); break;
                    case '*':
                        GameObject deco = Objeto("Enfeite", "Cenario/deco_" + fase.mundo + "_" + (x * 7 + y * 3) % 2, 1);
                        deco.transform.SetParent(enfeites);
                        deco.transform.position = new Vector3(cx, cy, 0f);
                        break;
                    default:
                        if (Dicas.ContainsKey(c)) Colocar("Placa", cx, cy, objetos).GetComponent<Placa>().mensagem = Dicas[c];
                        break;
                }
            }
        segue.alvo = jogador;

        GameObject regras = new GameObject("GameManager");
        GameManager gm = regras.AddComponent<GameManager>();
        gm.nomeDaFase = fase.nome;
        gm.fraseDaFase = fase.frase;
        gm.proximaCena = fase.proxima;
        gm.escuridao = escuridao;
        Efeitos fx = regras.AddComponent<Efeitos>();
        fx.pixel = Spr("Cenario/pixel");
        fx.mais100 = Spr("UI/mais100");
        fx.mais200 = Spr("UI/mais200");
        fx.mais500 = Spr("UI/mais500");
        fx.maisVida = Spr("UI/mais1");
        gm.hud = CriarHUD(gm);

        return SalvarCena(fase.cena);
    }

    static void CriarCipo(int x, int y, System.Func<int, int, char> em, Transform pai)
    {
        int n = 0;
        GameObject cipo = new GameObject("Cipo");
        cipo.transform.SetParent(pai);
        cipo.transform.position = new Vector3(x + 0.5f, y, 0f);
        while (em(x, y + n) == 'H')
        {
            GameObject parte = Objeto("Parte", "Cenario/cipo", 2);
            parte.transform.SetParent(cipo.transform, false);
            parte.transform.localPosition = new Vector3(0f, n + 0.5f, 0f);
            n++;
        }
        Caixa(cipo, 0.6f, n, 0f, n * 0.5f, true);
        cipo.AddComponent<Cipo>();
    }

    // ======================= INTERFACE =======================

    static readonly Color Creme = new Color(1f, 0.95f, 0.81f);
    static readonly Color Amarelo = new Color(1f, 0.88f, 0.45f);

    static Transform CriarCanvas()
    {
        GameObject go = new GameObject("Interface");
        Canvas canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler escala = go.AddComponent<CanvasScaler>();
        escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escala.referenceResolution = new Vector2(1280f, 720f);
        escala.matchWidthOrHeight = 0.5f;
        go.AddComponent<GraphicRaycaster>();

        GameObject eventos = new GameObject("EventSystem");
        eventos.AddComponent<EventSystem>();
        eventos.AddComponent<StandaloneInputModule>();
        return go.transform;
    }

    /// <summary>Cria um retângulo de interface. A âncora (0 a 1) diz a que ponto do pai ele fica preso.</summary>
    static RectTransform Ret(string nome, Transform pai, Vector2 ancora, float x, float y, float largura, float altura)
    {
        GameObject go = new GameObject(nome, typeof(RectTransform));
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(pai, false);
        rt.anchorMin = rt.anchorMax = rt.pivot = ancora;
        rt.anchoredPosition = new Vector2(x, y);
        rt.sizeDelta = new Vector2(largura, altura);
        return rt;
    }

    static Text Texto(string nome, Transform pai, Vector2 ancora, float x, float y, float largura, float altura,
        string conteudo, int tamanho, Color cor, TextAnchor alinhamento, bool negrito = false)
    {
        Text t = Ret(nome, pai, ancora, x, y, largura, altura).gameObject.AddComponent<Text>();
        t.font = Fonte(negrito);
        t.fontSize = tamanho;
        t.color = cor;
        t.alignment = alinhamento;
        t.text = conteudo;
        t.raycastTarget = false;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        Shadow sombra = t.gameObject.AddComponent<Shadow>();
        sombra.effectColor = new Color(0.08f, 0.05f, 0.15f, 0.9f);
        sombra.effectDistance = new Vector2(2f, -2f);
        return t;
    }

    static Image Imagem(string nome, Transform pai, Vector2 ancora, float x, float y, float largura, float altura, string sprite)
    {
        Image img = Ret(nome, pai, ancora, x, y, largura, altura).gameObject.AddComponent<Image>();
        img.sprite = Spr(sprite);
        if (sprite == "UI/painel" || sprite == "UI/botao")
        {
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 2f;
        }
        return img;
    }

    static void Botao(string texto, Transform pai, float x, float y, UnityAction acao)
    {
        Image img = Imagem("Botao " + texto, pai, new Vector2(0.5f, 0.5f), x, y, 280f, 60f, "UI/botao");
        Button b = img.gameObject.AddComponent<Button>();
        ColorBlock cores = b.colors;
        cores.normalColor = new Color(0.88f, 0.88f, 0.88f);
        cores.highlightedColor = Color.white;
        cores.selectedColor = Color.white;
        cores.pressedColor = new Color(0.7f, 0.7f, 0.7f);
        b.colors = cores;
        UnityEventTools.AddPersistentListener(b.onClick, acao);
        Texto("Texto", img.transform, new Vector2(0.5f, 0.5f), 0f, 3f, 270f, 50f, texto, 28, Color.white, TextAnchor.MiddleCenter, true);
    }

    static GameObject Tela(string nome, Transform canvas, string titulo, float altura)
    {
        Image fundo = Imagem(nome, canvas, new Vector2(0.5f, 0.5f), 0f, 0f, 4000f, 4000f, "Cenario/pixel");
        fundo.color = new Color(0.05f, 0.03f, 0.12f, 0.65f);
        Image painel = Imagem("Painel", fundo.transform, new Vector2(0.5f, 0.5f), 0f, 0f, 560f, altura, "UI/painel");
        Texto("Titulo", painel.transform, new Vector2(0.5f, 1f), 0f, -30f, 520f, 60f, titulo, 44, Amarelo, TextAnchor.MiddleCenter, true);
        return fundo.gameObject;
    }

    static HUD CriarHUD(GameManager gm)
    {
        Transform canvas = CriarCanvas();
        HUD hud = canvas.gameObject.AddComponent<HUD>();
        Vector2 esquerda = new Vector2(0f, 1f), direita = new Vector2(1f, 1f), meio = new Vector2(0.5f, 0.5f);

        hud.clarao = Imagem("Clarao", canvas, meio, 0f, 0f, 4000f, 4000f, "Cenario/pixel");
        hud.clarao.color = new Color(1f, 0.2f, 0.25f, 0f);
        hud.clarao.raycastTarget = false;

        Imagem("Icone Vida", canvas, esquerda, 24f, -20f, 42f, 39f, "Itens/coracao_0");
        hud.vidas = Texto("Vidas", canvas, esquerda, 74f, -18f, 100f, 42f, "x3", 34, Creme, TextAnchor.MiddleLeft, true);
        Imagem("Icone Fagulha", canvas, esquerda, 170f, -20f, 40f, 40f, "Itens/fagulha_2");
        hud.fagulhas = Texto("Fagulhas", canvas, esquerda, 218f, -18f, 130f, 42f, "0/0", 34, Creme, TextAnchor.MiddleLeft, true);
        Imagem("Icone Cristal", canvas, esquerda, 350f, -18f, 38f, 43f, "Itens/cristal_0");
        hud.cristais = Texto("Cristais", canvas, esquerda, 398f, -18f, 120f, 42f, "0/3", 34, Creme, TextAnchor.MiddleLeft, true);
        hud.pontos = Texto("Pontos", canvas, direita, -24f, -18f, 260f, 42f, "000000", 38, Amarelo, TextAnchor.MiddleRight, true);

        RectTransform titulo = Ret("Titulo da Fase", canvas, meio, 0f, 150f, 1100f, 140f);
        hud.titulo = titulo.gameObject.AddComponent<CanvasGroup>();
        hud.titulo.blocksRaycasts = false;
        hud.tituloNome = Texto("Nome", titulo, new Vector2(0.5f, 1f), 0f, 0f, 1100f, 70f, "", 52, Amarelo, TextAnchor.MiddleCenter, true);
        hud.tituloFrase = Texto("Frase", titulo, new Vector2(0.5f, 0f), 0f, 10f, 1100f, 50f, "", 28, Creme, TextAnchor.MiddleCenter);

        Image dica = Imagem("Dica", canvas, new Vector2(0.5f, 0f), 0f, 30f, 900f, 80f, "UI/painel");
        hud.caixaDica = dica.gameObject;
        hud.textoDica = Texto("Texto", dica.transform, meio, 0f, 0f, 860f, 70f, "", 26, Creme, TextAnchor.MiddleCenter);
        hud.caixaDica.SetActive(false);

        hud.telaPausa = Tela("Tela Pausa", canvas, "Pausa", 400f);
        Transform p = hud.telaPausa.transform.GetChild(0);
        Botao("Continuar", p, 0f, 50f, gm.AlternarPausa);
        Botao("Reiniciar fase", p, 0f, -30f, gm.ReiniciarFase);
        Botao("Menu", p, 0f, -110f, gm.VoltarAoMenu);
        hud.telaPausa.SetActive(false);

        hud.telaFimDeJogo = Tela("Tela Fim de Jogo", canvas, "A luz se apagou...", 340f);
        p = hud.telaFimDeJogo.transform.GetChild(0);
        Botao("Tentar de novo", p, 0f, 10f, gm.ReiniciarFase);
        Botao("Menu", p, 0f, -75f, gm.VoltarAoMenu);
        hud.telaFimDeJogo.SetActive(false);

        hud.telaConclusao = Tela("Tela Conclusao", canvas, "Farol aceso!", 420f);
        p = hud.telaConclusao.transform.GetChild(0);
        hud.resumo = Texto("Resumo", p, meio, 0f, 20f, 500f, 170f, "", 30, Creme, TextAnchor.MiddleCenter);
        Botao("Continuar", p, 0f, -140f, gm.ProximaFase);
        hud.telaConclusao.SetActive(false);
        return hud;
    }

    static void CenarioDeMenu(string mundo, bool farolAceso)
    {
        for (int x = -6; x < 36; x++)
            for (int y = 0; y < 2; y++)
                Objeto("Chao", "Tiles/" + mundo + (y == 1 ? "_01" : "_00"), 0).transform.position = new Vector3(x + 0.5f, y + 0.5f, 0f);

        GameObject farol = Objeto("Farol", "Cenario/farol_" + (farolAceso ? 1 : 0), 2);
        farol.transform.position = new Vector3(25.5f, 5f, 0f);
        if (farolAceso) Brilho(farol.transform, new Vector3(0f, 1.7f, 0f), 3f, 3);

        GameObject lumi = Objeto("Lumi", "Jogador/parado_0", 10);
        lumi.transform.position = new Vector3(21.5f, 2.7f, 0f);
        Animar(lumi, "Jogador");
        Brilho(lumi.transform, Vector3.zero, 1.2f, 3);
    }

    static string CriarMenu()
    {
        NovaCena("floresta", "musica_menu");
        CenarioDeMenu("floresta", false);
        Transform canvas = CriarCanvas();
        MenuPrincipal menu = canvas.gameObject.AddComponent<MenuPrincipal>();
        Vector2 meio = new Vector2(0.5f, 0.5f);

        Texto("Titulo", canvas, meio, 0f, 250f, 1200f, 100f, "Lumi e o Farol Apagado", 78, Amarelo, TextAnchor.MiddleCenter, true);
        Texto("Historia", canvas, meio, 0f, 165f, 1000f, 80f,
            "As Sombras roubaram a luz dos três faróis.\nSó o pequeno guardião Lumi pode trazer o amanhecer de volta.",
            26, Creme, TextAnchor.MiddleCenter);
        Botao("Jogar", canvas, 0f, 50f, menu.Jogar);
        Botao("Como jogar", canvas, 0f, -25f, menu.AlternarComoJogar);
        Botao("Sair", canvas, 0f, -100f, menu.Sair);
        menu.textoPontuacao = Texto("Recorde", canvas, meio, 0f, -170f, 600f, 40f, "", 28, Amarelo, TextAnchor.MiddleCenter);

        menu.painelComoJogar = Tela("Como Jogar", canvas, "Como jogar", 520f);
        Transform p = menu.painelComoJogar.transform.GetChild(0);
        Texto("Texto", p, meio, 0f, 20f, 500f, 320f,
            "Andar: setas ou A / D\nCorrer: segure Shift\nPular: Espaço\nEscalar: cima / baixo no cipó\nPausar: Esc     Som: M\n\n" +
            "Colete fagulhas para clarear a fase\ne acenda o farol no final.",
            28, Creme, TextAnchor.MiddleCenter);
        Botao("Voltar", p, 0f, -200f, menu.AlternarComoJogar);
        menu.painelComoJogar.SetActive(false);
        return SalvarCena("Menu");
    }

    static string CriarFinal()
    {
        NovaCena("torre", "musica_menu");
        CenarioDeMenu("torre", true);
        Transform canvas = CriarCanvas();
        MenuPrincipal menu = canvas.gameObject.AddComponent<MenuPrincipal>();
        menu.telaFinal = true;
        Vector2 meio = new Vector2(0.5f, 0.5f);
        Texto("Titulo", canvas, meio, 0f, 240f, 1200f, 100f, "O sol voltou!", 78, Amarelo, TextAnchor.MiddleCenter, true);
        Texto("Historia", canvas, meio, 0f, 150f, 1000f, 80f,
            "Com os três faróis acesos, as Sombras se desfizeram\ne a floresta acordou. Obrigado por jogar!", 28, Creme, TextAnchor.MiddleCenter);
        menu.textoPontuacao = Texto("Pontuacao", canvas, meio, 0f, 30f, 800f, 130f, "", 34, Creme, TextAnchor.MiddleCenter, true);
        Botao("Jogar de novo", canvas, 0f, -90f, menu.Jogar);
        Botao("Menu", canvas, 0f, -165f, menu.IrParaMenu);
        return SalvarCena("Final");
    }
}
