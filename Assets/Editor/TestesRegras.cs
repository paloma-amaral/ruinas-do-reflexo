using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// testes automáticos das regras (fases 4 e 5)
// como toda a lógica do jogo está no Regras.cs (sem física e sem sorteio) dá pra testar sem abrir o jogo:
// eu monto um mapa pequeno, ando com letras (U D L R) e confiro o resultado
// pra rodar: menu Ruinas > Rodar testes das regras (o resultado aparece no Console)
public static class TestesRegras
{
    static int passou, falhou;   // contadores de testes

    // anota se o teste passou ou falhou
    static void Checar(bool ok, string nome)
    {
        if (ok) { passou++; Debug.Log("[TESTE] ok: " + nome); }
        else { falhou++; Debug.LogError("[TESTE] FALHOU: " + nome); }
    }

    // ---------------- ajudantes
    // monta um mapa pequeno só pro teste
    static Nivel Mapa(string[] linhas, int exigeJ = Nivel.MEC_JOGADOR, int exigeR = Nivel.MEC_REFLEXO)
    {
        return Nivel.Ler("teste", linhas, exigeJ, exigeR);
    }

    // atalho pra escrever uma posição
    static Vector2Int P(int x, int y) { return new Vector2Int(x, y); }

    // letra vira direção (U cima, D baixo, L esquerda, R direita)
    static Vector2Int Dir(char c)
    {
        switch (c)
        {
            case 'U': return Vector2Int.up;
            case 'D': return Vector2Int.down;
            case 'L': return Vector2Int.left;
            default: return Vector2Int.right;
        }
    }

    // anda vários passos ("RRU" = direita, direita, cima) e devolve o resultado do último
    static Resultado Andar(Nivel n, EstadoJogo s, string passos)
    {
        Resultado r = Resultado.Nada;
        foreach (char c in passos) r = Regras.Passo(n, s, Dir(c));
        return r;
    }

    // mapa usado nos testes dos portais (o topo do mapa é a primeira linha)
    //  X = saída do jogador (1,2)   Y = saída do reflexo (8,2)
    //  m = mecanismo do jogador (3,1)   n = mecanismo do reflexo (5,1)
    static readonly string[] MapaPortais =
    {
        "##########",
        "#X......Y#",
        "#J.m.n..R#",
        "##########"
    };

    // ---------------- aqui começa
    [MenuItem("Ruinas/Rodar testes das regras")]
    public static void Rodar()
    {
        passou = 0; falhou = 0;
        TestarParedes();
        TestarCruzamento();
        TestarArmadilhaELuz();
        TestarPortais();
        TestarMecanismosPorPersonagem();
        TestarPedraEAlavanca();
        TestarGemas();
        TestarResumo();
        TestarFasesReais();
        TestarSemAtravessarParedes();
        Debug.Log("[TESTE] RESULTADO: " + passou + " passaram, " + falhou + " falharam");
    }

    // pra rodar pelo terminal sem abrir a janela: -executeMethod TestesRegras.RodarEFechar
    public static void RodarEFechar()
    {
        Rodar();
        EditorApplication.Exit(falhou == 0 ? 0 : 1);
    }

    // ---------------- 1. paredes
    static void TestarParedes()
    {
        var n = Mapa(new[] { "#######", "#J...R#", "#######" });
        var s = EstadoJogo.Novo(n);
        Checar(Andar(n, s, "L") == Resultado.Nada && s.jogador == P(1, 1) && s.reflexo == P(5, 1), "parede: os dois batem na parede, ninguém anda");
        s = EstadoJogo.Novo(n);
        Checar(Andar(n, s, "U") == Resultado.Nada && s.jogador == P(1, 1) && s.reflexo == P(5, 1), "parede: cima também bloqueia");
        s = EstadoJogo.Novo(n);
        Checar(Andar(n, s, "D") == Resultado.Nada && s.jogador == P(1, 1), "parede: baixo também bloqueia");

        var n2 = Mapa(new[] { "#######", "#J..R.#", "#######" });
        s = EstadoJogo.Novo(n2);
        Resultado r = Andar(n2, s, "L");
        Checar(r == Resultado.Continua && s.jogador == P(1, 1) && s.reflexo == P(5, 1), "parede: Jogador bate e o Reflexo continua andando (espelhado)");

        s = EstadoJogo.Novo(n);
        Andar(n, s, "R");
        Checar(s.jogador == P(2, 1) && s.reflexo == P(4, 1), "movimento: direita move o Jogador para a direita e o Reflexo para a esquerda");
    }

    // ---------------- 2. cruzar e trocar de lugar
    static void TestarCruzamento()
    {
        var n = Mapa(new[] { "#####", "#J.R#", "#####" });
        var s = EstadoJogo.Novo(n);
        Resultado r = Andar(n, s, "R");
        Checar(r == Resultado.Perdeu && s.motivo.Contains("cruzaram"), "cruzar: os dois na mesma casa é derrota");

        var n2 = Mapa(new[] { "######", "#JR..#", "######" });
        s = EstadoJogo.Novo(n2);
        r = Andar(n2, s, "R");
        Checar(r == Resultado.Perdeu && s.motivo.Contains("trocaram"), "trocar de lugar: é derrota");
    }

    // ---------------- 3. armadilha e luz
    static void TestarArmadilhaELuz()
    {
        var n = Mapa(new[] { "#######", "#J^..R#", "#######" });
        var s = EstadoJogo.Novo(n);
        Checar(Andar(n, s, "R") == Resultado.Perdeu && s.motivo.Contains("armadilha"), "armadilha: mata o Jogador");

        n = Mapa(new[] { "#######", "#J..^R#", "#######" });
        s = EstadoJogo.Novo(n);
        Checar(Andar(n, s, "R") == Resultado.Continua && s.reflexo == P(4, 1), "armadilha: o Reflexo passa por cima sem problema");

        n = Mapa(new[] { "#######", "#J..*R#", "#######" });
        s = EstadoJogo.Novo(n);
        Checar(Andar(n, s, "R") == Resultado.Perdeu && s.motivo.Contains("luz"), "zona de luz: mata o Reflexo");

        n = Mapa(new[] { "#######", "#J*..R#", "#######" });
        s = EstadoJogo.Novo(n);
        Checar(Andar(n, s, "R") == Resultado.Continua && s.jogador == P(2, 1), "zona de luz: o Jogador passa por cima sem problema");
    }

    // ---------------- 4. portais (as saídas)
    static void TestarPortais()
    {
        var n = Mapa(MapaPortais);
        var s = EstadoJogo.Novo(n);
        Checar(!n.PortalJogadorAtivo(s.gatilhos) && !n.PortalReflexoAtivo(s.gatilhos), "portal: no começo nenhum dos dois portais aparece");

        // os dois em cima das casas das saídas, mas sem ter pisado nos mecanismos: nada acontece
        Resultado r = Andar(n, s, "U");
        Checar(s.jogador == n.saidaJogador && s.reflexo == n.saidaReflexo && r == Resultado.Continua && s.gatilhos == 0,
               "portal: estar em cima da saída antes do mecanismo não faz nada (não vence)");

        // só o Jogador pisa no mecanismo dele
        s = EstadoJogo.Novo(n);
        Andar(n, s, "RR");
        Checar(s.gatilhos == Nivel.MEC_JOGADOR && n.PortalJogadorAtivo(s.gatilhos) && !n.PortalReflexoAtivo(s.gatilhos),
               "portal: mecanismo do Jogador mostra só o portal do Jogador");

        // Jogador no portal dele, mas o Reflexo ainda não ativou o dele: não vence
        r = Andar(n, s, "ULL");
        Checar(s.jogador == n.saidaJogador && s.reflexo == n.saidaReflexo && r == Resultado.Continua,
               "portal: Jogador no portal dele e Reflexo na saída sem mecanismo: ainda não vence");

        // agora o Reflexo pisa no mecanismo dele (o Jogador sai do portal)
        r = Andar(n, s, "DRRR");
        Checar(s.reflexo == n.mecReflexo && s.gatilhos == (Nivel.MEC_JOGADOR | Nivel.MEC_REFLEXO) && r == Resultado.Continua,
               "portal: mecanismo do Reflexo mostra o portal do Reflexo");

        // com os dois portais aparecendo, só vence quando os dois estão nos portais ao mesmo tempo
        r = Andar(n, s, "ULL");
        Checar(r == Resultado.Continua && s.jogador == P(2, 2) && s.reflexo == P(7, 2), "portal: os dois quase lá, ainda sem vencer");
        r = Andar(n, s, "L");
        Checar(r == Resultado.Venceu && s.jogador == n.saidaJogador && s.reflexo == n.saidaReflexo, "portal: cada um no seu portal, com os dois ativos: vence");

        // o portal aparece e fica: sair do mecanismo não apaga
        s = EstadoJogo.Novo(n);
        Andar(n, s, "RRRR");
        Checar(s.jogador != n.mecJogador && n.PortalJogadorAtivo(s.gatilhos), "portal: depois de aparecer, continua aparecendo mesmo longe do mecanismo");

        // na Fase 5 a alavanca também é exigida
        var n5 = Mapa(MapaPortais, Nivel.MEC_JOGADOR | Nivel.ALAVANCA, Nivel.MEC_REFLEXO | Nivel.ALAVANCA);
        int g = Nivel.MEC_JOGADOR | Nivel.MEC_REFLEXO;
        Checar(!n5.PortalJogadorAtivo(g) && !n5.PortalReflexoAtivo(g), "alavanca: sem a alavanca os portais da Fase 5 não aparecem");
        Checar(n5.PortalJogadorAtivo(g | Nivel.ALAVANCA) && n5.PortalReflexoAtivo(g | Nivel.ALAVANCA), "alavanca: com a alavanca e os mecanismos, os dois portais aparecem");
        Checar(!n5.PortalJogadorAtivo(Nivel.ALAVANCA) && !n5.PortalReflexoAtivo(Nivel.ALAVANCA), "alavanca: só a alavanca, sem mecanismos, não mostra portal");
    }

    // ---------------- 5. cada mecanismo só reconhece o personagem certo
    static void TestarMecanismosPorPersonagem()
    {
        // Jogador (1,1), n = mecanismo do Reflexo (2,1), m = mecanismo do Jogador (5,1), Reflexo (6,1).
        // Ao apertar direita: o Jogador pisa no mecanismo do Reflexo e o Reflexo pisa no mecanismo do Jogador.
        var n = Mapa(new[] { "########", "#Jn..mR#", "########" });
        var s = EstadoJogo.Novo(n);
        Andar(n, s, "R");
        Checar(s.jogador == n.mecReflexo && s.reflexo == n.mecJogador && s.gatilhos == 0, "mecanismo: o personagem errado não ativa o mecanismo do outro");
    }

    // ---------------- 6. pedra, gravidade e alavanca
    static void TestarPedraEAlavanca()
    {
        var n = Mapa(new[] { "#######", "#JO..R#", "#######" });
        var s = EstadoJogo.Novo(n);
        Andar(n, s, "R");
        Checar(s.jogador == P(2, 1) && s.pedras.Contains(P(3, 1)), "pedra: o Jogador empurra a pedra uma casa");

        n = Mapa(new[] { "#######", "#J..OR#", "#######" });
        s = EstadoJogo.Novo(n);
        Andar(n, s, "R");
        Checar(s.reflexo == P(5, 1) && s.pedras.Contains(P(4, 1)), "pedra: o Reflexo não empurra pedra");

        n = Mapa(new[] { "######", "#JO#R#", "######" });
        s = EstadoJogo.Novo(n);
        Resultado r = Andar(n, s, "R");
        Checar(r == Resultado.Nada && s.jogador == P(1, 1) && s.pedras.Contains(P(2, 1)), "pedra: não é empurrada contra a parede");

        n = Mapa(new[] { "#####", "#JO.#", "#.#.#", "#.#R#", "#####" });
        s = EstadoJogo.Novo(n);
        r = Andar(n, s, "R");
        Checar(r == Resultado.Perdeu && s.motivo.Contains("pedra"), "pedra: cai em cima do Reflexo e é derrota");

        n = Mapa(new[] { "#####", "#JO.#", "#.#.#", "#R#L#", "#####" });
        s = EstadoJogo.Novo(n);
        r = Andar(n, s, "R");
        Checar(r == Resultado.Continua && (s.gatilhos & Nivel.ALAVANCA) != 0 && s.pedras.Count == 1 && s.pedras.Contains(P(3, 1)), "alavanca: a pedra cai nela, fica em cima dela e a alavanca fica ativada");
        Andar(n, s, "U");
        Checar((s.gatilhos & Nivel.ALAVANCA) != 0 && s.pedras.Contains(P(3, 1)), "alavanca: a pedra continua em cima da alavanca nos passos seguintes");

        // gravidade: pedra que começa em cima de parede fica parada
        n = Mapa(new[] { "#######", "#J.O..R#", "#######" });
        s = EstadoJogo.Novo(n);
        Andar(n, s, "R");
        Checar(s.pedras.Count == 1 && s.pedras.Contains(P(3, 1)), "gravidade: pedra apoiada na parede não cai");

        // gravidade: pedra no ar cai sozinha, mesmo sem ser empurrada
        n = Mapa(new[] { "#####", "#.O.#", "#J.R#", "#####" });
        s = EstadoJogo.Novo(n);
        Andar(n, s, "U");
        Checar(s.pedras.Count == 1 && s.pedras.Contains(P(2, 1)), "gravidade: pedra no ar cai até a parede");

        // gravidade: pedra sobre pedra não cai
        n = Mapa(new[] { "######", "#.O..#", "#JO.R#", "######" });
        s = EstadoJogo.Novo(n);
        Andar(n, s, "U");
        Checar(s.pedras.Contains(P(2, 1)) && s.pedras.Contains(P(2, 2)), "gravidade: pedra em cima de outra pedra não cai");

        // empurrar a pedra para fora da beirada: ela cai até o chão
        n = Mapa(new[] { "#######", "#JO...#", "#.##..#", "#R#...#", "#######" });
        s = EstadoJogo.Novo(n);
        Andar(n, s, "R");
        Checar(s.pedras.Count == 1 && s.pedras.Contains(P(3, 3)), "gravidade: a pedra empurrada sobre parede continua no alto");
        Andar(n, s, "R");
        Checar(s.jogador == P(3, 3) && s.pedras.Count == 1 && s.pedras.Contains(P(4, 1)), "gravidade: empurrada para fora da beirada, a pedra cai até o chão");

        // a pedra cai em cima de outra pedra e para
        n = Mapa(new[] { "#####", "#JO.#", "#.#.#", "#R#O#", "#####" });
        s = EstadoJogo.Novo(n);
        Andar(n, s, "R");
        Checar(s.pedras.Contains(P(3, 2)) && s.pedras.Contains(P(3, 1)), "gravidade: a pedra que cai para em cima de outra pedra");

        // empurrar a pedra direto para a casa do Reflexo
        n = Mapa(new[] { "#####", "#JOR#", "#####" });
        s = EstadoJogo.Novo(n);
        r = Andar(n, s, "R");
        Checar(r == Resultado.Perdeu && s.motivo.Contains("pedra"), "pedra: empurrada para cima do Reflexo é derrota");
    }

    // ---------------- 7. gemas
    static void TestarGemas()
    {
        var n = Mapa(new[] { "#######", "#Jg..R#", "#######" });
        var s = EstadoJogo.Novo(n);
        Andar(n, s, "R");
        Checar(s.gemaPega[0], "gema: o Jogador pega");

        n = Mapa(new[] { "#######", "#J..gR#", "#######" });
        s = EstadoJogo.Novo(n);
        Andar(n, s, "R");
        Checar(s.gemaPega[0], "gema: o Reflexo também pega");
    }

    // ---------------- 8. resumo do estado (checagem de dessincronia)
    static void TestarResumo()
    {
        var n = Mapa(MapaPortais);
        var a = EstadoJogo.Novo(n);
        var b = EstadoJogo.Novo(n);
        Checar(a.Resumo() == b.Resumo(), "resumo: dois estados iguais dão o mesmo número");
        Andar(n, a, "R");
        Checar(a.Resumo() != b.Resumo(), "resumo: estados diferentes dão números diferentes");
        Andar(n, b, "R");
        Checar(a.Resumo() == b.Resumo(), "resumo: depois da mesma jogada voltam a ser iguais");
    }

    // ---------------- 9. as fases de verdade
    // as soluções foram achadas por um programa de busca. pra cada uma eu confiro:
    // nunca perde, só vence no último passo e os dois portais já apareceram quando vence
    static void TestarFasesReais()
    {
        string[] solucoes =
        {
            "URDDDDDDLDLLLLDLUUDDLLLULUUUUURRUUDDRRRRRRRRUULUL",
            "RRUURRRRRRRRDDLLDLLDRDRRDDRRUUURUURRULLLLLLLLDDLLLLDDDLLDRDRDRDLLD"
        };
        Nivel[] fases = NiveisMulti.Todos();
        for (int i = 0; i < fases.Length; i++)
        {
            var n = fases[i]; var s = EstadoJogo.Novo(n);
            bool perdeu = false, venceuCedo = false; int passoPortalJ = -1, passoPortalR = -1;
            for (int k = 0; k < solucoes[i].Length; k++)
            {
                Resultado r = Regras.Passo(n, s, Dir(solucoes[i][k]));
                if (r == Resultado.Perdeu) perdeu = true;
                if (r == Resultado.Venceu && k < solucoes[i].Length - 1) venceuCedo = true;
                if (passoPortalJ < 0 && n.PortalJogadorAtivo(s.gatilhos)) passoPortalJ = k + 1;
                if (passoPortalR < 0 && n.PortalReflexoAtivo(s.gatilhos)) passoPortalR = k + 1;
            }
            Checar(!perdeu && !venceuCedo && s.fim == Resultado.Venceu && s.passos == solucoes[i].Length,
                   n.nome + ": a solução vence em " + solucoes[i].Length + " passos, sem perder e sem vencer antes");
            if (n.alavanca.x >= 0) Checar(s.pedras.Contains(n.alavanca), n.nome + ": no fim a pedra está em cima da alavanca");
            Checar(passoPortalJ > 0 && passoPortalR > 0, n.nome + ": os dois portais aparecem durante a solução (J no passo " + passoPortalJ + ", R no passo " + passoPortalR + ")");
        }
    }

    // ---------------- 10. jogando aleatório, ninguém pode atravessar parede
    static void TestarSemAtravessarParedes()
    {
        Vector2Int[] dirs = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        foreach (var n in NiveisMulti.Todos())
        {
            var aleatorio = new System.Random(1234);
            var s = EstadoJogo.Novo(n);
            bool ok = true; int passos = 0, partidas = 1;
            for (int i = 0; i < 40000 && ok; i++)
            {
                Resultado r = Regras.Passo(n, s, dirs[aleatorio.Next(4)]);
                passos++;
                if (n.EhParede(s.jogador) || n.EhParede(s.reflexo)) ok = false;
                foreach (var p in s.pedras) if (n.EhParede(p)) ok = false;
                if (r == Resultado.Continua && s.jogador == s.reflexo) ok = false;
                if (r == Resultado.Perdeu || r == Resultado.Venceu) { s = EstadoJogo.Novo(n); partidas++; }
            }
            Checar(ok, n.nome + ": " + passos + " passos aleatórios em " + partidas + " partidas, ninguém atravessou parede nem ficou na mesma casa");
        }
    }
}
