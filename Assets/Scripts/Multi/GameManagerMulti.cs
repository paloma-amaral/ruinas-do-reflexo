using System.Collections;
using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// controla o jogo das fases 4 e 5 (multiplayer)
//
// como funciona:
//  - o reflexo espelha o jogador, igual nas fases 1 a 3
//  - os controles são divididos: o jogador 1 manda na horizontal (A D) e o jogador 2
//    manda na vertical (W S). cada passo move os dois, então eles precisam combinar cada jogada
//
// como funciona a rede (photon):
//  - quem aperta uma tecla manda a direção pro master client (o anfitrião da sala)
//  - o master decide a ordem e manda o mesmo passo pros dois computadores
//  - os dois rodam as mesmas regras e chegam no mesmo resultado
//  - junto com o passo vai um "resumo" do estado do master. se o meu resumo for
//    diferente, deu dessincronia e a fase recomeça
public class GameManagerMulti : MonoBehaviourPunCallbacks
{
    public static GameManagerMulti Instancia;

    [Header("Ligações da cena")]
    public VisaoMulti visao;
    public TMP_Text textoFase, textoGemas, textoPassos, textoPapel, textoMensagem, textoDicas;

    public enum Situacao { Aguardando, Jogando, Venceu, Perdeu, Saiu }

    private Nivel[] niveis;
    private int indiceFase;
    private Nivel nivel;
    private EstadoJogo estado;
    private Situacao situacao = Situacao.Aguardando;
    private int papel = 3;               // 1 = horizontal, 2 = vertical, 3 = os dois (mesmo PC)
    private bool offline;
    private bool jaIniciou;
    private int prontos;                // quantos já carregaram a cena
    private int desincronias;           // quantas vezes deu dessincronia
    private static readonly string[] baloes = { "Espera!", "Agora!", "Cuidado!" };

    // isso aqui só é usado nos testes
    public Situacao SituacaoAtual => situacao;
    public EstadoJogo EstadoAtual => estado;
    public Nivel NivelAtual => nivel;
    public int IndiceFase => indiceFase;
    public int Desincronias => desincronias;
    public int Papel => papel;
    public int TotalFases => niveis.Length;

    void Awake()
    {
        Instancia = this;
        niveis = NiveisMulti.Todos();
    }

    void Start()
    {
        // se abriu a cena direto (sem passar pelo lobby) joga no modo local, sem internet
        if (!PhotonNetwork.InRoom)
        {
            PhotonNetwork.OfflineMode = true;
            PhotonNetwork.CreateRoom("local");
        }
        StartCoroutine(Preparar());
    }

    private IEnumerator Preparar()
    {
        while (!PhotonNetwork.InRoom) yield return null;   // espera entrar na sala
        offline = PhotonNetwork.OfflineMode;
        DefinirPapel();
        Som.Musica("musica_jogo");
        textoDicas.text = "R reinicia   |   ENTER próxima fase   |   1 2 3 balões   |   ESC menu";
        if (!offline && PhotonNetwork.CurrentRoom.PlayerCount < 2) textoMensagem.text = "Esperando o outro jogador...";
        yield return null;
        photonView.RPC(nameof(RPC_Pronto), RpcTarget.MasterClient);   // avisa o master que já carregou
    }

    // quem criou a sala (o master) é o jogador 1 (horizontal), o outro é o jogador 2 (vertical)
    private void DefinirPapel()
    {
        if (offline)
        {
            papel = 3;
            textoPapel.text = "Mesmo PC:  Jogador 1 usa A / D    Jogador 2 usa W / S";
            return;
        }
        papel = PhotonNetwork.IsMasterClient ? 1 : 2;
        textoPapel.text = papel == 1 ? "Você é o Jogador 1: controla ESQUERDA e DIREITA (A / D)"
                                     : "Você é o Jogador 2: controla CIMA e BAIXO (W / S)";
    }

    // ---------------- teclado
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) { Sair(); return; }
        if (nivel == null) return;

        // R reinicia a fase (pede pro master porque os dois têm que reiniciar juntos)
        if (Input.GetKeyDown(KeyCode.R)) photonView.RPC(nameof(RPC_PedirFase), RpcTarget.MasterClient, indiceFase);
        if (situacao == Situacao.Venceu && Input.GetKeyDown(KeyCode.Return)) ProximaFase();
        // teclas 1 2 3 mostram os balões
        for (int i = 0; i < baloes.Length; i++)
            if (Input.GetKeyDown(KeyCode.Alpha1 + i)) photonView.RPC(nameof(RPC_Balao), RpcTarget.All, papel == 2 ? 2 : 1, i);

        if (situacao == Situacao.Jogando)
        {
            Vector2Int d = LerDirecao();
            if (d != Vector2Int.zero) Enviar(d);
        }
    }

    private Vector2Int LerDirecao()
    {
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) return Vector2Int.right;
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) return Vector2Int.left;
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) return Vector2Int.up;
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) return Vector2Int.down;
        return Vector2Int.zero;
    }

    // cada jogador só pode mexer no eixo dele
    private static bool EixoPermitido(int p, Vector2Int d) { return p == 3 || (p == 1 && d.x != 0) || (p == 2 && d.y != 0); }

    // pede pro master fazer um passo. retorna false se esse eixo não é do jogador
    public bool Enviar(Vector2Int direcao)
    {
        if (situacao != Situacao.Jogando) return false;
        if (!EixoPermitido(papel, direcao))
        {
            Som.Tocar("bater", 0.5f);
            Mensagem(papel == 1 ? "Você só controla esquerda/direita!" : "Você só controla cima/baixo!", 1.5f);
            return false;
        }
        photonView.RPC(nameof(RPC_Entrada), RpcTarget.MasterClient, Dir(direcao), PapelDe(PhotonNetwork.LocalPlayer));
        return true;
    }

    private int PapelDe(Player p) { return offline ? 3 : (p.IsMasterClient ? 1 : 2); }

    // ---------------- RPCs
    // RPC é uma função que quando eu chamo ela roda no outro computador também (é a mensagem que vai pela rede)
    [PunRPC]
    private void RPC_Pronto()
    {
        // quando todo mundo avisou que carregou, o master começa a Fase 4
        if (!PhotonNetwork.IsMasterClient) return;
        prontos++;
        int esperados = offline ? 1 : PhotonNetwork.CurrentRoom.PlayerCount;
        if (!jaIniciou && prontos >= esperados)
        {
            jaIniciou = true;
            photonView.RPC(nameof(RPC_CarregarFase), RpcTarget.All, 0);   // começa pela Fase 4
        }
    }

    [PunRPC]
    private void RPC_PedirFase(int indice)
    {
        if (PhotonNetwork.IsMasterClient) photonView.RPC(nameof(RPC_CarregarFase), RpcTarget.All, indice);
    }

    [PunRPC]
    private void RPC_Entrada(int direcao, int quem)
    {
        // só o master recebe isso, confere se o eixo é do jogador e manda o passo pra todo mundo
        if (!PhotonNetwork.IsMasterClient || situacao != Situacao.Jogando) return;
        if (!EixoPermitido(quem, Dir(direcao))) return;
        photonView.RPC(nameof(RPC_Passo), RpcTarget.All, direcao, estado.Resumo(), quem);
    }

    [PunRPC]
    private void RPC_Passo(int direcao, int resumoDoMaster, int quem)
    {
        if (nivel == null || situacao == Situacao.Aguardando || situacao == Situacao.Saiu) return;

        // aqui compara o resumo: o meu estado tem que ser igual ao do master, senão dessincronizou
        if (resumoDoMaster != estado.Resumo())
        {
            desincronias++;
            Debug.LogError("[Rede] Dessincronia detectada! Recomeçando a fase.");
            Mensagem("Dessincronizou! Recomeçando a fase...", 2f);
            photonView.RPC(nameof(RPC_PedirFase), RpcTarget.MasterClient, indiceFase);
            return;
        }
        FazerPasso(Dir(direcao));
    }

    [PunRPC]
    private void RPC_CarregarFase(int indice) { CarregarFase(indice); }

    [PunRPC]
    private void RPC_Balao(int quem, int indice)
    {
        // cria um texto em cima do personagem e some depois de 2 segundos
        Som.Tocar("emote", 0.7f);
        var alvo = quem == 1 ? visao.TransformJogador : visao.TransformReflexo;
        var go = new GameObject("balao");
        go.transform.position = alvo.position + Vector3.up * 0.9f;
        var t = go.AddComponent<TextMeshPro>();
        t.text = baloes[indice]; t.fontSize = 3.5f; t.alignment = TextAlignmentOptions.Center;
        t.color = Color.white; t.fontStyle = FontStyles.Bold;
        t.outlineWidth = 0.25f; t.outlineColor = Color.black;
        go.GetComponent<MeshRenderer>().sortingOrder = 50;
        Destroy(go, 2f);
    }

    // ---------------- o jogo em si
    private void CarregarFase(int indice)
    {
        // monta a fase do zero
        indiceFase = indice;
        nivel = niveis[indice];
        estado = EstadoJogo.Novo(nivel);
        visao.Construir(nivel, estado);
        Enquadrar();
        situacao = Situacao.Jogando;
        textoFase.text = nivel.nome;
        AtualizarTextos();
        Mensagem("Cada um pisa no seu mecanismo: o portal da saída aparece!", 3f);
    }

    private void FazerPasso(Vector2Int direcao)
    {
        var antes = estado.Copiar();   // guarda como era antes pra animar a diferença
        Resultado res = Regras.Passo(nivel, estado, direcao);
        visao.Mostrar(antes, estado, direcao);
        if (res == Resultado.Nada) { Som.Tocar("bater", 0.6f); return; }

        TocarSons(antes, res);
        AtualizarTextos();

        if (res == Resultado.Perdeu)
        {
            situacao = Situacao.Perdeu;
            visao.MostrarDerrota(estado.motivo);
            textoMensagem.text = estado.motivo + "\n(pressione R para tentar de novo)";
            StartCoroutine(Tremer());
        }
        else if (res == Resultado.Venceu)
        {
            situacao = Situacao.Venceu;
            if (indiceFase + 1 < niveis.Length) textoMensagem.text = "VOCÊ VENCEU!\n(pressione ENTER para a próxima fase)";
            else textoMensagem.text = "VOCÊ VENCEU!\nFim do jogo!\n(pressione ENTER para voltar ao menu)";
        }
    }

    private void TocarSons(EstadoJogo antes, Resultado res)
    {
        if (estado.jogador != antes.jogador || estado.reflexo != antes.reflexo) Som.Tocar("passo", 0.6f);
        if (PedrasMudaram(antes)) Som.Tocar("empurrar", 0.8f);
        if (estado.GemasPegas > antes.GemasPegas) Som.Tocar("gema");
        if (estado.gatilhos != antes.gatilhos)
        {
            Som.Tocar("mecanismo");
            bool portalNovo = (nivel.PortalJogadorAtivo(estado.gatilhos) && !nivel.PortalJogadorAtivo(antes.gatilhos))
                           || (nivel.PortalReflexoAtivo(estado.gatilhos) && !nivel.PortalReflexoAtivo(antes.gatilhos));
            if (portalNovo) Som.Tocar("porta");
        }
        if (res == Resultado.Perdeu)
        {
            // o som depende do motivo da derrota
            string m = estado.motivo;
            string som = "cruzar";
            if (m.Contains("armadilha")) som = "armadilha";
            else if (m.Contains("luz")) som = "luz";
            else if (m.Contains("pedra")) som = "pedra_cai";
            Som.Tocar(som);
            Som.Tocar("derrota");
        }
        if (res == Resultado.Venceu) Som.Tocar("vitoria");
    }

    // true se alguma pedra mudou de lugar
    private bool PedrasMudaram(EstadoJogo antes)
    {
        if (antes.pedras.Count != estado.pedras.Count) return true;
        foreach (var p in estado.pedras) if (!antes.pedras.Contains(p)) return true;
        return false;
    }

    public void ProximaFase()
    {
        if (indiceFase + 1 >= niveis.Length) { Sair(); return; }
        photonView.RPC(nameof(RPC_PedirFase), RpcTarget.MasterClient, indiceFase + 1);
    }

    // ---------------- tela
    private void AtualizarTextos()
    {
        textoGemas.text = "Gemas: " + estado.GemasPegas + "/" + nivel.gemas.Count;
        textoPassos.text = "Passos: " + estado.passos;
    }

    // mostra uma mensagem na tela por alguns segundos
    private Coroutine rotinaMensagem;
    private void Mensagem(string texto, float segundos)
    {
        if (rotinaMensagem != null) StopCoroutine(rotinaMensagem);
        rotinaMensagem = StartCoroutine(MensagemTemporaria(texto, segundos));
    }

    private IEnumerator MensagemTemporaria(string texto, float segundos)
    {
        textoMensagem.text = texto;
        yield return new WaitForSeconds(segundos);
        if (situacao == Situacao.Jogando) textoMensagem.text = "";
    }

    // ajusta a câmera pra caber o mapa inteiro
    private void Enquadrar()
    {
        var cam = Camera.main;
        float aspecto = (float)Screen.width / Screen.height;
        cam.orthographicSize = Mathf.Max(nivel.altura / 2f + 1.6f, (nivel.largura / 2f + 1f) / aspecto);
        cam.transform.position = new Vector3(nivel.largura / 2f, nivel.altura / 2f, -10f);
    }

    // a tela treme um pouquinho quando perde
    private IEnumerator Tremer()
    {
        var cam = Camera.main.transform;
        Vector3 origem = cam.position;
        for (float t = 0; t < 0.3f; t += Time.deltaTime)
        {
            cam.position = origem + (Vector3)(Random.insideUnitCircle * 0.15f);
            yield return null;
        }
        cam.position = origem;
    }

    // ---------------- sair
    // o photon chama isso quando o outro jogador sai da sala
    public override void OnPlayerLeftRoom(Player outro)
    {
        if (offline) return;
        situacao = Situacao.Saiu;
        textoMensagem.text = "O outro jogador saiu.\n(pressione ESC para voltar ao menu)";
    }

    public void Sair()
    {
        if (PhotonNetwork.InRoom) PhotonNetwork.LeaveRoom();
        PhotonNetwork.OfflineMode = false;
        if (PhotonNetwork.IsConnected) PhotonNetwork.Disconnect();
        SceneManager.LoadScene("MainMenu");
    }

    // transforma a direção em número pra mandar pela rede (0 cima, 1 baixo, 2 esquerda, 3 direita)
    private static int Dir(Vector2Int d)
    {
        if (d == Vector2Int.up) return 0;
        if (d == Vector2Int.down) return 1;
        if (d == Vector2Int.left) return 2;
        return 3;
    }

    // e volta de número pra direção
    private static Vector2Int Dir(int i)
    {
        if (i == 0) return Vector2Int.up;
        if (i == 1) return Vector2Int.down;
        if (i == 2) return Vector2Int.left;
        return Vector2Int.right;
    }
}
