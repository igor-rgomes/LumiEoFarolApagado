# Lumi e o Farol Apagado

Jogo de plataforma 2D feito na **Unity 6** com **C#**. As Sombras roubaram a luz dos três faróis, e o pequeno guardião Lumi precisa atravessar o bosque, a gruta e a torre para trazer o amanhecer de volta. Cada fagulha coletada clareia um pouco mais o cenário.

Projeto da disciplina de Game Development.

## Prints

| Menu | Fase 1 |
|---|---|
| ![Menu](Prints/menu.png) | ![Bosque Adormecido](Prints/fase1.png) |

| Fase 2 | Fase 3 |
|---|---|
| ![Gruta dos Ecos](Prints/fase2.png) | ![Torre do Amanhecer](Prints/fase3.png) |

## Controles

| Ação | Tecla |
|---|---|
| Andar | Setas ou A / D |
| Correr | Segurar Shift |
| Pular | Espaço (segure para pular mais alto) |
| Escalar | Seta para cima / baixo ou W / S no cipó |
| Pausar | Esc |
| Ligar e desligar o som | M |
| Salvar print da tela | F12 |

## Mecânicas

- **Movimento:** andar, correr, pular com altura variável e escalar cipós.
- **Luz:** a fase começa escura e clareia conforme as fagulhas são coletadas.
- **Inimigos:** Sombras patrulham o chão e morcegos voam em onda. Um pulo na cabeça derrota os dois.
- **Obstáculos:** espinhos, abismos, plataformas móveis e tábuas que caem.
- **Lampiões:** funcionam como checkpoints.
- **Pontuação:** fagulha 100, inimigo 200, cristal 500, farol aceso 1000. O recorde fica salvo.

## Fases

1. **Bosque Adormecido:** apresenta os controles com placas de dica.
2. **Gruta dos Ecos:** traz os morcegos, as plataformas móveis e mais escalada.
3. **Torre do Amanhecer:** combina tudo e acrescenta as tábuas que caem.

## Como jogar

1. Baixe a pasta compactada do jogo e extraia tudo.
2. Abra `LumiEoFarolApagado.exe`.

## Como abrir o projeto

1. Clone este repositório.
2. No Unity Hub, use **Add > Add project from disk** e escolha a pasta. O projeto foi feito para a Unity 6.3 LTS.
3. Abra a cena `Assets/Lumi/Cenas/Menu.unity` e aperte **Play**.

Se a pasta `Cenas` não existir, use o menu **Lumi > 1 - Montar o jogo**. Para gerar o executável, use **Lumi > 2 - Gerar o executável**.

## Organização

| Pasta | Conteúdo |
|---|---|
| `Assets/Lumi/Scripts` | Códigos do jogo: Jogador, Inimigos, Cenario e Sistema |
| `Assets/Lumi/Editor` | Ferramenta que monta cenas, prefabs e animações |
| `Assets/Lumi/Niveis` | Desenho das fases em texto |
| `Assets/Lumi/Sprites`, `Audio`, `Fontes` | Arte, sons e fonte |

## Créditos

- Código, sprites, efeitos sonoros e músicas: criados para este projeto com apoio de inteligência artificial (Claude, da Anthropic).
- Fonte: [Pixelify Sans](https://github.com/eifetx/Pixelify-Sans), licença SIL Open Font License 1.1.
