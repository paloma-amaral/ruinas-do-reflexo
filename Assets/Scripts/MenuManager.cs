using Photon.Pun;
using UnityEngine;
using UnityEngine.SceneManagement;

// menu principal. cada botão chama um desses métodos
public class MenuManager : MonoBehaviour
{
    void Start()
    {
        PhotonNetwork.OfflineMode = false;
        Som.Musica("musica_menu");
    }

    // botão "Iniciar": começa pela Fase 1 (um jogador)
    public void IniciarJogo()
    {
        Som.Tocar("clique");
        SceneManager.LoadScene("Game");
    }

    // botão "Multiplayer online": vai pro lobby (criar sala / entrar com código)
    public void IniciarFase4()
    {
        Som.Tocar("clique");
        SceneManager.LoadScene("Lobby");
    }

    // botão "Dois jogadores no mesmo PC": joga a Fase 4 sem internet
    // cria uma sala "de mentira" no próprio computador (modo offline do photon)
    public void IniciarLocal()
    {
        Som.Tocar("clique");
        PhotonNetwork.OfflineMode = true;
        PhotonNetwork.CreateRoom("local");
        SceneManager.LoadScene("Fase4");
    }
}
