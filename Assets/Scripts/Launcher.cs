using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// lobby do multiplayer online
//  jogador 1: clica em "Criar sala" e recebe um CÓDIGO de 4 letras
//  jogador 2: digita o código e clica em "Entrar"
// o photon (um servidor na internet) junta os dois, mesmo em computadores diferentes
// quando os dois estão na sala o anfitrião carrega a Fase 4 pros dois
public class Launcher : MonoBehaviourPunCallbacks
{
    [Header("Ligações da cena")]
    public TMP_Text textoStatus, textoCodigo;
    public TMP_InputField campoCodigo;
    public Button botaoCriar, botaoEntrar;

    private const string LETRAS = "ABCDEFGHJKLMNPQRSTUVWXYZ";   // sem I e O para não confundir com 1 e 0
    private bool carregando;

    void Start()
    {
        PhotonNetwork.AutomaticallySyncScene = true;   // quando o anfitrião muda de cena, o outro vai junto
        PhotonNetwork.OfflineMode = false;
        Som.Musica("musica_menu");

        // os dois precisam usar o mesmo servidor regional (sa = São Paulo) para se encontrarem
        PhotonNetwork.PhotonServerSettings.AppSettings.FixedRegion = "sa";

        botaoCriar.interactable = false;
        botaoEntrar.interactable = false;
        textoCodigo.text = "";
        Status("Conectando ao servidor...");

        if (PhotonNetwork.IsConnected) OnConnectedToMaster();
        else PhotonNetwork.ConnectUsingSettings();
    }

    // ---------------- botões
    public void CriarSala()
    {
        Som.Tocar("clique");
        botaoCriar.interactable = false;
        botaoEntrar.interactable = false;
        // sorteia um código de 4 letras
        string codigo = "";
        for (int i = 0; i < 4; i++) codigo += LETRAS[Random.Range(0, LETRAS.Length)];
        PhotonNetwork.CreateRoom(codigo, new RoomOptions { MaxPlayers = 2 });
    }

    public void EntrarComCodigo()
    {
        Som.Tocar("clique");
        string codigo = campoCodigo.text.Trim().ToUpper();
        if (codigo.Length != 4) { Status("O código tem 4 letras."); return; }
        botaoCriar.interactable = false;
        botaoEntrar.interactable = false;
        Status("Procurando a sala " + codigo + "...");
        PhotonNetwork.JoinRoom(codigo);
    }

    public void Voltar()
    {
        Som.Tocar("clique");
        if (PhotonNetwork.InRoom) PhotonNetwork.LeaveRoom();
        if (PhotonNetwork.IsConnected) PhotonNetwork.Disconnect();
        SceneManager.LoadScene("MainMenu");
    }

    // ---------------- respostas do photon (ele chama esses métodos sozinho)
    public override void OnConnectedToMaster()
    {
        botaoCriar.interactable = true;
        botaoEntrar.interactable = true;
        Status("Conectado! Crie uma sala ou digite o código do seu amigo.");
    }

    public override void OnCreatedRoom()
    {
        textoCodigo.text = "Código da sala: " + PhotonNetwork.CurrentRoom.Name;
        Status("Passe o código para o seu amigo e espere ele entrar...");
    }

    public override void OnPlayerEnteredRoom(Player novo) { ComecarSeEstiverCheia(); }
    public override void OnJoinedRoom() { ComecarSeEstiverCheia(); }

    // sala tem no máximo 2 jogadores, quando encher o master começa o jogo
    private void ComecarSeEstiverCheia()
    {
        if (PhotonNetwork.CurrentRoom.PlayerCount < 2) return;
        Status("Os dois estão aqui! Começando...");
        Som.Tocar("clique");
        if (PhotonNetwork.IsMasterClient && !carregando)
        {
            carregando = true;
            PhotonNetwork.LoadLevel("Fase4");
        }
    }

    public override void OnJoinRoomFailed(short codigo, string mensagem)
    {
        Status("Sala não encontrada. Confira o código.");
        botaoCriar.interactable = true;
        botaoEntrar.interactable = true;
    }

    public override void OnCreateRoomFailed(short codigo, string mensagem)
    {
        Status("Não deu para criar a sala. Tente de novo.");
        botaoCriar.interactable = true;
        botaoEntrar.interactable = true;
    }

    public override void OnDisconnected(DisconnectCause causa)
    {
        if (carregando) return;
        Status("Sem conexão com o servidor (" + causa + "). Confira a internet.");
    }

    // mostra uma mensagem na tela (e no console pra eu conseguir testar)
    private void Status(string mensagem)
    {
        textoStatus.text = mensagem;
        Debug.Log("[Lobby] " + mensagem);
    }
}
