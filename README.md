# 🎮 Projeto FECAF - Jogo de Plataforma 2D

![Unity](https://img.shields.io/badge/Unity-6.0-black?logo=unity)
![C#](https://img.shields.io/badge/C%23-100%25-blueviolet)
![Git LFS](https://img.shields.io/badge/Git%20LFS-enabled-orange)
![Status](https://img.shields.io/badge/Status-Concluído-brightgreen)

## 📌 Sobre o Projeto

**Projeto FECAF** é um jogo de plataforma 2D desenvolvido na Unity como parte do projeto acadêmico da FECAF. O jogo apresenta uma estética inspirada em clássicos do gênero, com fases temáticas (planície, deserto, etc.), coleta de moedas, inimigos patrulhadores e progressão por níveis.

### 🎯 Proposta
Oferecer uma experiência de plataforma acessível e desafiadora, focada em saltos precisos, coleta de itens e superação de obstáculos, com progressão por fases e identidade visual própria em cada cenário.

---

## 🕹️ Gameplay e Fases

- **Level 1:** Planície com plataformas básicas e introdução às mecânicas de pulo e coleta.
- **Level 2:** Desafios com rampas, escadas e inimigos em posições estratégicas.
- **Level 3:** Cenário desértico com valas, plataformas elevadas, cactos e maior desafio de navegação.

---

## ⚙️ Mecânicas Implementadas

- **Movimento e Pulo:** Física 2D com `Rigidbody2D`, gravidade e detecção de chão.
- **Coleta e Pontuação:** Moedas que incrementam o score exibido no HUD (`GameManager`).
- **Inimigos:** Patrulha com `Mathf.PingPong`, detecção de pisão (Player acima + caindo) e eliminação.
- **Áreas de Perigo:** `DeathArea` para reinício/penalidade ao cair.
- **Câmera:** Seguimento suave do jogador (`Camera`).
- **Transição de Fases:** Gerenciamento de cenas via `SceneManager`.
- **HUD:** Canvas com ícone de moeda e texto de pontuação.

---

## 🧱 Desafios Técnicos Enfrentados

- Configuração de **Custom Physics Shape** em blocos de rampa no `Sprite Editor` para evitar colisões quadradas incorretas.
- Ajuste do **Tilemap Collider 2D** e `Composite Collider 2D` para evitar frestas entre tiles.
- Correção de conflito de nomes (`Camera.cs` vs componente nativo da Unity).
- Recuperação de referências de **Prefabs** quebradas ao copiar objetos entre cenas.
- Ajuste de escala da UI (`CanvasScaler`) para diferentes resoluções.
- Limitação de patrulha de inimigos com `Mathf.PingPong` e ajuste de `distance` por plataforma.

---

## 🎨 Interface, Visual e Som

- **Visual:** Sprites personalizados, paleta de cores temática por fase e animações simples.
- **HUD:** Pontuação em tempo real com ícone de moeda.
- **Áudio:** Música de fundo em loop (Unity Asset Store) e efeitos sonoros de pulo e coleta.

---

## 🚀 Como Executar o Projeto

1. Clone o repositório:
   ```bash
   git clone https://github.com/EvanildoLeal/Projeto-FECAF.git
