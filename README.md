<h1 align="center">Ruínas do Reflexo</h1>

<p align="center">
  <b>Dois jogadores. Um reflexo. Uma saída.</b><br>
  Um quebra-cabeça 2D em grade, feito na Unity, em que o seu reflexo copia tudo que você faz, só que ao contrário.
</p>

<p align="center">
  <a href="https://paloma-amaral.github.io/ruinas-do-reflexo/"><b>▶ Jogar no navegador</b></a>
  &nbsp;|&nbsp;
  <a href="docs/Documentacao_RuinasDoReflexo.pdf">Documentação (PDF)</a>
  &nbsp;|&nbsp;
  <a href="https://drive.google.com/file/d/164k0xp5fazg5k6FmcrwcFXfEnA3gkJyj/view?usp=sharing">Vídeo de apresentação</a>
  &nbsp;|&nbsp;
  <a href="#como-rodar-o-projeto">Como rodar o projeto</a>
  &nbsp;|&nbsp;
  <a href="#como-o-código-está-organizado">Código</a>
</p>

<p align="center">
  <img src="docs/imagens/06_fase4_jogando.png" alt="Fase 4 do jogo" width="720">
</p>

---

## Sobre o jogo

Esse é o meu projeto final da matéria de Desenvolvimento de Games (UNAERP), feito com **Unity 6** e **C#**.

Você controla um personagem verde e, no mesmo instante, o **Reflexo** (uma cópia escura dele) se mexe também. Quando você vai para a direita, ele vai para a esquerda. Quando você sobe, ele sobe junto. Então cada passo mexe nos dois, e você precisa pensar nos dois caminhos ao mesmo tempo para levar os dois até a saída.

- **Fases 1 a 3:** para um jogador.
- **Fases 4 e 5:** para **dois jogadores**. Um controla só esquerda e direita, e o outro controla só cima e baixo. Os dois precisam combinar cada jogada (tem até balões de aviso para isso).

Dá para jogar online, cada um no seu computador (com um código de sala), ou no mesmo teclado.

## Como jogar

- Cada tecla anda **uma casa**. A parede bloqueia os dois.
- Se o Jogador e o Reflexo ficam na mesma casa ou trocam de lugar, **perde**.
- A **armadilha** só mata o Jogador. A **zona de luz** só mata o Reflexo.
- Nas fases 4 e 5 a **saída é um portal escondido**. Quando o Jogador pisa no mecanismo dele, aparece o portal dele. Quando o Reflexo pisa no mecanismo dele, aparece o portal do Reflexo. Só se vence com **os dois, cada um no seu portal**.
- Na fase 5 tem uma **pedra** e uma **alavanca**. Só o Jogador empurra a pedra, e ela cai por causa da gravidade até achar algo embaixo (parede, outra pedra ou o Jogador). Se cair no Reflexo, perde. Se cair na alavanca, ela fica em cima e ativa a alavanca, e assim os portais aparecem.
- As **gemas** (frutas) são opcionais.

### Controles

| | Fases 1 a 3 | Fases 4 e 5 |
|---|---|---|
| Esquerda e direita | setas ou A D | Jogador 1: setas ou A D |
| Cima e baixo | setas ou W S | Jogador 2: setas ou W S |
| Reiniciar a fase | R | R |
| Próxima fase | automático | ENTER depois de vencer |
| Balões de aviso | | 1 (Espera!), 2 (Agora!), 3 (Cuidado!) |
| Voltar ao menu | | ESC |

No botão **"Dois jogadores no mesmo PC"** todas as teclas funcionam, então uma pessoa usa A D e a outra usa W S.

### Jogando online com um amigo

1. Os dois abrem o jogo e clicam em **Multiplayer online**.
2. Um clica em **Criar sala** e aparece um código de 4 letras.
3. Ele passa o código para o amigo, que digita e clica em **Entrar com o código**.
4. Quando os dois entram, a fase 4 começa. Quem criou a sala controla esquerda e direita, e quem entrou controla cima e baixo.

Se aparecer "Sem conexão com o servidor", pode ser a rede (escola, trabalho ou firewall) bloqueando o servidor do Photon. Tente em outra rede ou use o modo no mesmo PC, que não precisa de internet.

## Prints do jogo

| Menu | Fase 1 | Criando a sala online |
|---|---|---|
| ![Menu](docs/imagens/01_menu.png) | ![Fase 1](docs/imagens/02_fase1.png) | ![Lobby](docs/imagens/03_lobby.png) |

**Fase 4:** no começo não aparece nenhuma saída. Depois que o Reflexo pisa no mecanismo dele, aparece só o portal dele. Quando os dois estão nos portais, vitória.

| Começo | Só o portal do Reflexo | Vitória |
|---|---|---|
| ![Começo da fase 4](docs/imagens/04_fase4_inicio.png) | ![Um portal aparecendo](docs/imagens/06_fase4_jogando.png) | ![Vitória na fase 4](docs/imagens/07_fase4_vitoria.png) |

**Fase 5:** a pedra cai até a alavanca e os portais aparecem.

| Começo | Pedra caindo | Vitória |
|---|---|---|
| ![Começo da fase 5](docs/imagens/08_fase5_inicio.png) | ![Fase 5 jogando](docs/imagens/09_fase5_jogando.png) | ![Vitória na fase 5](docs/imagens/10_fase5_vitoria.png) |

E a derrota quando o Jogador e o Reflexo se cruzam:

![Derrota](docs/imagens/05_fase4_derrota.png)

## Como rodar o projeto

**O que precisa:** [Unity Hub](https://unity.com/download) e a **Unity 6000.5.7f1** (a versão também está em `ProjectSettings/ProjectVersion.txt`). Para gerar a versão de navegador, instale junto o módulo **Web Build Support**.

**1. Clonar o repositório**

```
git clone https://github.com/paloma-amaral/ruinas-do-reflexo.git
```

**2. Abrir na Unity**

No Unity Hub clique em *Add > Add project from disk* e escolha a pasta que foi clonada. Abra com a Unity 6000.5.7f1. Na primeira vez ela importa tudo e demora alguns minutos.

**3. Rodar**

Abra a cena `Assets/Scenes/MainMenu.unity` e aperte o botão **Play**.

**4. Gerar o jogo (compilar)**

Vá em *File > Build Profiles*, escolha **Windows** (ou **Web**) e confira se as cenas estão nesta ordem: `MainMenu`, `Game`, `Fase2`, `Fase3`, `Lobby`, `Fase4`. Depois clique em **Build**. O resultado do Web pode ser colocado em qualquer hospedagem de páginas estáticas, como o GitHub Pages.

**Sobre a rede:** o projeto já tem um App Id gratuito do Photon em `Assets/Photon/PhotonUnityNetworking/Resources/PhotonServerSettings.asset`. Se quiser usar o seu, crie uma conta em photonengine.com, crie um app do tipo *Realtime* e troque o App Id nesse arquivo. O jogo usa a região São Paulo (`sa`), definida no `Launcher.cs`.

## Como o código está organizado

```
Assets/
  Scenes/      MainMenu, Game (fase 1), Fase2, Fase3, Lobby e Fase4 (fases 4 e 5)
  Scripts/     fases 1 a 3, menu (MenuManager) e lobby (Launcher)
    Multi/     o multiplayer das fases 4 e 5
  Editor/      testes automáticos das regras
  Resources/   sons, frutas e portal
  Photon/      biblioteca de rede Photon PUN 2
docs/          documentação em PDF e os prints usados neste README
```

Os arquivos da pasta `Multi`:

| Arquivo | Para que serve |
|---|---|
| `Regras.cs` | Toda a lógica do jogo: andar, espelhar, parede, pedra, gravidade, armadilha e vitória. Não usa física nem sorteio. |
| `NiveisMulti.cs` | Os mapas das fases 4 e 5, desenhados com letras (`#` parede, `.` chão, `J` e `R` início do Jogador e do Reflexo, `m` e `n` mecanismos, `X` e `Y` saídas, `^` armadilha, `*` luz, `g` gema, `O` pedra, `L` alavanca). |
| `VisaoMulti.cs` | Desenha o mapa e faz as animações. Só mostra, não decide nada. |
| `GameManagerMulti.cs` | Teclado, rede, textos, vitória e derrota. |
| `Som.cs` | Sons e música. |

### Como a rede funciona (jeito simples)

O jogo **não manda a posição** dos personagens, só as **jogadas**. É como jogar xadrez por carta: você escreve "movi o cavalo", e não manda a foto do tabuleiro.

1. Quem aperta uma tecla manda a direção para quem criou a sala (o *Master*).
2. O Master decide a ordem e manda o mesmo passo para os dois computadores.
3. Cada computador roda as mesmas regras e chega no mesmo resultado.
4. Junto com cada passo vai um número que resume o estado do jogo. Cada computador compara com o seu. Se for diferente, aparece **"Dessincronizou!"** e a fase recomeça.

Isso está no método `RPC_Passo` do `GameManagerMulti.cs` e no método `Resumo` do `Regras.cs`.

## Testes

As regras das fases 4 e 5 têm **48 testes automáticos** em `Assets/Editor/TestesRegras.cs`. Eles testam parede, cruzar e trocar de lugar, armadilha, zona de luz, portais, mecanismos, pedra, gravidade, alavanca, gemas e as soluções das duas fases (a fase 4 tem solução de 49 passos e a fase 5 de 66).

Para rodar: abra o projeto na Unity e use o menu **Ruinas > Rodar testes das regras**. O resultado aparece no Console.

## Vídeo de apresentação

O vídeo de 5 minutos com a apresentação do jogo e o gameplay está [aqui](https://drive.google.com/file/d/164k0xp5fazg5k6FmcrwcFXfEnA3gkJyj/view?usp=sharing).

## Tecnologias

- Unity 6 (2D, URP) e C#
- Photon PUN 2 (multiplayer online)
- WebGL e GitHub Pages (jogo no navegador)

## Créditos

- Sprites das fases 1 a 3: do projeto.
- Frutas: pacote gratuito *Pixel Adventure*, do Pixel Frog.
- Portal das saídas e sons: feitos para este projeto.
- Rede: Photon PUN 2.

Feito por **Paloma Amaral**, Desenvolvimento de Games, UNAERP.
