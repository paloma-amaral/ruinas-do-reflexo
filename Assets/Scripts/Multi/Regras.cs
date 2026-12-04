using System.Collections.Generic;
using UnityEngine;

// regras do jogo das fases 4 e 5 (multiplayer)
// aqui eu só calculo o próximo estado do jogo, não tem tela nem física
// como não tem nada aleatório, os 2 computadores sempre chegam no mesmo resultado
// (é por isso que funciona pela internet)
//
// resumo das regras:
//  - anda uma casa por vez
//  - quando alguém aperta uma direção o jogador anda e o reflexo anda ESPELHADO
//    (esquerda/direita invertido, cima/baixo igual)
//  - parede bloqueia os dois, só o jogador empurra pedra
//  - se os dois ficam na mesma casa ou trocam de lugar, perde
//  - armadilha só mata o jogador, luz só mata o reflexo
//  - toda pedra cai até achar parede, outra pedra ou o jogador
//    se cair no reflexo perde, se cair na alavanca ela fica em cima e ativa a alavanca
//  - o portal de cada um fica escondido até ele pisar no mecanismo dele
//  - ganha quando cada um está no portal dele (com os dois portais já aparecendo)

public enum Resultado { Nada, Continua, Venceu, Perdeu }

// guarda o mapa de uma fase (isso não muda durante o jogo)
public class Nivel
{
    public const int MEC_JOGADOR = 1, MEC_REFLEXO = 2, ALAVANCA = 4; // cada coisa ativada vira um bit, assim cabe tudo num número só

    public string nome;
    public int largura, altura;
    public bool[,] parede;
    public Vector2Int inicioJogador, inicioReflexo, saidaJogador, saidaReflexo;
    public Vector2Int mecJogador = new Vector2Int(-1, -1);
    public Vector2Int mecReflexo = new Vector2Int(-1, -1);
    public Vector2Int alavanca = new Vector2Int(-1, -1);
    public int exigeJogador, exigeReflexo;       // o que precisa estar ativado pro portal de cada um aparecer
    public List<Vector2Int> armadilhas = new List<Vector2Int>();
    public List<Vector2Int> luzes = new List<Vector2Int>();
    public List<Vector2Int> gemas = new List<Vector2Int>();
    public List<Vector2Int> pedras = new List<Vector2Int>();

    // lê o mapa que eu escrevi em texto (a primeira linha do texto é o TOPO do mapa)
    // legenda:
    //  # parede    . chão    J jogador    R reflexo
    //  m mecanismo do jogador    n mecanismo do reflexo
    //  X saída do jogador    Y saída do reflexo
    //  ^ armadilha    * luz    g gema    O pedra    L alavanca
    public static Nivel Ler(string nome, string[] linhas, int exigeJogador, int exigeReflexo)
    {
        var n = new Nivel { nome = nome, altura = linhas.Length, largura = linhas[0].Length, exigeJogador = exigeJogador, exigeReflexo = exigeReflexo };
        n.parede = new bool[n.largura, n.altura];
        // o texto começa pelo topo, mas o y do jogo começa de baixo, por isso o altura - 1 - i
        for (int i = 0; i < linhas.Length; i++)
        {
            int y = n.altura - 1 - i;
            for (int x = 0; x < n.largura; x++)
            {
                var p = new Vector2Int(x, y);
                switch (linhas[i][x])
                {
                    case '#': n.parede[x, y] = true; break;
                    case 'J': n.inicioJogador = p; break;
                    case 'R': n.inicioReflexo = p; break;
                    case 'm': n.mecJogador = p; break;
                    case 'n': n.mecReflexo = p; break;
                    case 'X': n.saidaJogador = p; break;
                    case 'Y': n.saidaReflexo = p; break;
                    case '^': n.armadilhas.Add(p); break;
                    case '*': n.luzes.Add(p); break;
                    case 'g': n.gemas.Add(p); break;
                    case 'O': n.pedras.Add(p); break;
                    case 'L': n.alavanca = p; break;
                }
            }
        }
        return n;
    }

    // true se a casa é parede ou está fora do mapa
    public bool EhParede(Vector2Int c)
    {
        return c.x < 0 || c.y < 0 || c.x >= largura || c.y >= altura || parede[c.x, c.y];
    }

    // o portal só aparece quando tudo que ele pede já foi ativado
    public bool PortalJogadorAtivo(int gatilhos) { return (gatilhos & exigeJogador) == exigeJogador; }
    public bool PortalReflexoAtivo(int gatilhos) { return (gatilhos & exigeReflexo) == exigeReflexo; }

    // só parede bloqueia (a casa da saída é chão normal até o portal aparecer)
    public bool Bloqueado(Vector2Int c) { return EhParede(c); }
}

// guarda o que muda durante a partida
public class EstadoJogo
{
    public Vector2Int jogador, reflexo;
    public int gatilhos;                 // o que já foi ativado (mecanismos e alavanca)
    public List<Vector2Int> pedras;
    public bool[] gemaPega;
    public int passos;
    public Resultado fim = Resultado.Nada;
    public string motivo;

    public static EstadoJogo Novo(Nivel n)
    {
        var s = new EstadoJogo { jogador = n.inicioJogador, reflexo = n.inicioReflexo, pedras = new List<Vector2Int>(n.pedras), gemaPega = new bool[n.gemas.Count] };
        return s;
    }

    public EstadoJogo Copiar()
    {
        return new EstadoJogo { jogador = jogador, reflexo = reflexo, gatilhos = gatilhos, pedras = new List<Vector2Int>(pedras), gemaPega = (bool[])gemaPega.Clone(), passos = passos, fim = fim, motivo = motivo };
    }

    public int GemasPegas { get { int c = 0; foreach (bool b in gemaPega) if (b) c++; return c; } }

    // faz um número que resume o estado do jogo
    // a cada passo os 2 computadores comparam esse número, se for diferente é porque ficaram diferentes (dessincronizou)
    public int Resumo()
    {
        unchecked   // o int pode estourar, mas aqui não tem problema
        {
            int h = 17;
            h = h * 31 + jogador.x; h = h * 31 + jogador.y;
            h = h * 31 + reflexo.x; h = h * 31 + reflexo.y;
            h = h * 31 + gatilhos;
            foreach (var p in pedras) { h = h * 31 + p.x; h = h * 31 + p.y; }
            return h;
        }
    }
}

public static class Regras
{
    // esquerda vira direita e direita vira esquerda, cima e baixo ficam iguais
    public static Vector2Int Espelhar(Vector2Int d) { return new Vector2Int(-d.x, d.y); }

    // gravidade: toda pedra cai uma casa por vez até ter algo embaixo
    // (parede, outra pedra, o jogador) ou chegar na alavanca (aí ela para em cima)
    // se a pedra cair em cima do reflexo retorna true (derrota)
    // as pedras de baixo caem primeiro, assim a de cima já encontra ela no lugar
    static bool Gravidade(Nivel n, EstadoJogo s)
    {
        bool esmagou = false;
        var ordem = new List<Vector2Int>(s.pedras);
        // ordena da linha de baixo pra cima
        ordem.Sort((a, b) => a.y != b.y ? a.y.CompareTo(b.y) : a.x.CompareTo(b.x));
        foreach (var inicio in ordem)
        {
            s.pedras.Remove(inicio);   // tira da lista pra pedra não bater nela mesma
            Vector2Int c = inicio;
            while (c != n.alavanca)   // vai descendo até a alavanca
            {
                Vector2Int abaixo = new Vector2Int(c.x, c.y - 1);
                if (n.Bloqueado(abaixo) || s.pedras.Contains(abaixo) || abaixo == s.jogador) break;   // tem algo embaixo, parou
                c = abaixo;
                if (c == s.reflexo) { esmagou = true; break; }   // caiu no reflexo
            }
            s.pedras.Add(c);   // coloca de volta onde parou
        }
        return esmagou;
    }

    // faz UM passo do jogo. Retorna Nada se nada mudou (ex: os dois bateram na parede)
    public static Resultado Passo(Nivel n, EstadoJogo s, Vector2Int direcao)
    {
        if (s.fim == Resultado.Perdeu || s.fim == Resultado.Venceu) return Resultado.Nada;

        var antes = s.Copiar();
        string derrota = null;

        // 1) o jogador anda e depois o reflexo anda espelhado (quem 0 = jogador, quem 1 = reflexo)
        for (int quem = 0; quem < 2; quem++)
        {
            bool ehJogador = quem == 0;
            Vector2Int dir = ehJogador ? direcao : Espelhar(direcao);
            Vector2Int de = ehJogador ? s.jogador : s.reflexo;
            Vector2Int alvo = de + dir;

            if (n.Bloqueado(alvo)) continue;

            if (s.pedras.Contains(alvo))
            {
                if (!ehJogador) continue;                          // reflexo não empurra pedra
                Vector2Int alem = alvo + dir;
                if (n.Bloqueado(alem) || s.pedras.Contains(alem)) continue;

                s.pedras.Remove(alvo);
                s.pedras.Add(alem);
                s.jogador = alvo;                                  // o jogador entra no lugar onde a pedra estava
                if (alem == s.reflexo) derrota = "A pedra caiu em cima do Reflexo!";
                continue;
            }

            if (ehJogador) s.jogador = alvo; else s.reflexo = alvo;
        }

        // 2) depois que os dois andaram as pedras caem (se uma cair na alavanca ela fica lá e ativa)
        if (Gravidade(n, s) && derrota == null) derrota = "A pedra caiu em cima do Reflexo!";
        if (s.pedras.Contains(n.alavanca)) s.gatilhos |= Nivel.ALAVANCA;

        // 3) vê se perdeu
        if (derrota == null)
        {
            if (s.jogador == s.reflexo) derrota = "Vocês se cruzaram!";
            else if (s.jogador == antes.reflexo && s.reflexo == antes.jogador) derrota = "Vocês trocaram de lugar!";
            else if (n.armadilhas.Contains(s.jogador)) derrota = "O Jogador caiu na armadilha!";
            else if (n.luzes.Contains(s.reflexo)) derrota = "O Reflexo foi apagado pela luz!";
        }

        // 4) vê se pisou em mecanismo ou pegou gema
        if (s.jogador == n.mecJogador) s.gatilhos |= Nivel.MEC_JOGADOR;
        if (s.reflexo == n.mecReflexo) s.gatilhos |= Nivel.MEC_REFLEXO;
        for (int g = 0; g < n.gemas.Count; g++)
            if (n.gemas[g] == s.jogador || n.gemas[g] == s.reflexo) s.gemaPega[g] = true;

        // 5) se não mudou nada o passo não conta
        bool mudou = s.jogador != antes.jogador || s.reflexo != antes.reflexo || s.gatilhos != antes.gatilhos || s.pedras.Count != antes.pedras.Count;
        if (!mudou) for (int i = 0; i < s.pedras.Count; i++) if (!antes.pedras.Contains(s.pedras[i])) mudou = true;
        if (!mudou && derrota == null) return Resultado.Nada;

        s.passos++;
        if (derrota != null) { s.fim = Resultado.Perdeu; s.motivo = derrota; return Resultado.Perdeu; }
        // ganhou: cada um no portal dele e os dois portais já aparecendo
        bool jogadorNoPortal = s.jogador == n.saidaJogador && n.PortalJogadorAtivo(s.gatilhos);
        bool reflexoNoPortal = s.reflexo == n.saidaReflexo && n.PortalReflexoAtivo(s.gatilhos);
        if (jogadorNoPortal && reflexoNoPortal) { s.fim = Resultado.Venceu; return Resultado.Venceu; }
        return Resultado.Continua;
    }
}
