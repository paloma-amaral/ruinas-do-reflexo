// mapas das fases multiplayer, desenhados com letras (a legenda está no Regras.cs)
// testei cada mapa com um programa que procura a solução, pra ter certeza que dá pra ganhar
// as saídas (X e Y) ficam escondidas, o portal de cada um aparece quando ele pisa no mecanismo dele
public static class NiveisMulti
{
    public static Nivel[] Todos()
    {
        // os dois últimos valores de cada mapa dizem o que cada portal precisa pra aparecer
        return new[]
        {
            // Fase 4: mecanismos + portais + armadilhas e luzes (parecida com a fase 2)
            Nivel.Ler("Fase 4", new[]
            {
                "#############",
                "#g^m#..g#X.Y#",
                "###.###*###.#",
                "#.R.........#",
                "#.###.#####.#",
                "#.#.*.#...#.#",
                "#.#.###*#.#.#",
                "#.#.#..n#^.g#",
                "#.#.#J#.###.#",
                "#..g....^..g#",
                "#############"
            }, Nivel.MEC_JOGADOR, Nivel.MEC_REFLEXO),

            // Fase 5: parecida com a 4, mas os portais só aparecem depois que a pedra cai na alavanca (como na fase 3)
            // a pedra começa em cima de uma parede, no corredor da direita: se empurrar pra direita ela cai pelo buraco até a alavanca
            Nivel.Ler("Fase 5", new[]
            {
                "###############",
                "#..^g.*.....g.#",
                "#.###.#.#####.#",
                "#..J..#^..n..R#",
                "#.#.#####.###.#",
                "#.#g.g..^...#.#",
                "#.#####*#.#.#m#",
                "#...#^..#.#.O.#",
                "###.#.#######.#",
                "#...#.#.*..*#.#",
                "#X###.###g#.#.#",
                "#Y..#....g...L#",
                "###############"
            }, Nivel.MEC_JOGADOR | Nivel.ALAVANCA, Nivel.MEC_REFLEXO | Nivel.ALAVANCA),
        };
    }
}
