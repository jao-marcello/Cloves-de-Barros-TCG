# Documentação do Projeto: Jogo Mobile de Cartas (Rogue-like & Lovecraft)

Este repositório contém a documentação estruturada e o planejamento de um jogo mobile de cartas no estilo *rogue-like*, projetado com uma interface vertical e inspirado em obras de horror cósmico (Lovecraft) e cultura clássica. 

---

## 📑 Sumário
1. [Entendimento do Problema e Contexto](#1-entendimento-do-problema-e-contexto)
2. [Entendimento do Usuário e Requisitos](#2-entendimento-do-usuário-e-requisitos)
3. [Projetando Soluções](#3-projetando-soluções)
4. [Análise de mercado e prototipação](#4-análise-de-mercado-e-prototipação)
5. ?
6. [Validação e Entrega](#6-validação-e-entrega)
7. [Planejamento de Manutenção](#7-planejamento-e-manutenção)
8. [Planejamento de Escalabilidade](#8-planejamento-de-escalabilidade)
9. [Controle de Versões e Atualizações](#9-controle-de-versões-e-atualizações)
10. [Monitoramento e Identificação de Problemas](#10-monitoramento-e-identificação-de-problemas)
11. [Planejamento de Continuidade e Recuperação](#11-planejamento-de-continuidade-e-recuperação)
12. [Critérios de Avaliação da Manutenção e Escalabilidade](#12-critérios-de-avaliação-da-manutenção-e-escalabilidade)

---

## 1. Entendimento do Problema e Contexto

### 1.1 - Quem é o usuário?
* **Usuários principais:** Jogadores de smartphones interessados em jogos de estratégia baseados em cartas, especialmente entusiastas de *card games*, *deck-builders* e *roguelikes*.

### 1.2 - Qual problema seu projeto resolve?
Muitos jogos utilizam individualmente elementos como card games, roguelikes, deck-building ou narrativa. Este projeto investiga a **combinação desses elementos** em uma experiência criada prioritariamente para smartphones, com o aparelho utilizado na **vertical**.

O sistema integra:
* Combate estratégico baseado em cartas;
* Construção e evolução do Grimório (deck);
* Progressão baseada em Jornadas, Atos e Fragmentos;
* Decisões dinâmicas que modificam a progressão da partida;
* Elementos de *roguelike/deckbuilder*;
* Narrativa e ambientação de horror cósmico;
* Interação adaptada ao formato mobile vertical.

### 1.3 - Quem são os interessados (Stakeholders)?
* **Principais:**
  * Jogadores e usuários finais;
  * Desenvolvedor responsável pelo projeto;
  * Professor orientador;
  * Instituição de ensino / banca avaliadora.
* **Secundários / Potenciais:**
  * Plataformas de distribuição mobile (Google Play e App Store);
  * Testadores do protótipo;
  * Serviços externos utilizados pelo jogo (se aplicável futuramente).

### 1.4 - Por que seu projeto gera valor?
* Oferece uma experiência de entretenimento estratégico portátil e fluida;
* Une progressão *roguelike*, gestão de Grimório e narrativa coesa;
* Garante alta rejogabilidade por meio de diferentes Jornadas, escolhas de Fragmentos e composições de deck;
* Atua como aplicação prática de engenharia de software, arquitetura de sistemas, design de interfaces, persistência de dados e desenvolvimento de jogos.

---

## 2. Entendimento do Usuário e Requisitos

> **Disclaimer:** 
> A persona foi inicialmente elaborada com base no público-alvo definido para o projeto e poderá ser refinada posteriormente por meio de validação com usuários. 

### 2.1 - Criação da Persona
* **Nome fictício:** Lucas Almeida
* **Idade:** 14 anos
* **Ocupação:** Estudante
* **Plataforma principal:** Smartphone
* **Experiência com jogos:** Casual a intermediária
* **Perfil e Hábitos:** Utiliza o celular diariamente em sessões curtas (10 a 20 minutos). Prefere jogos que introduzem mecânicas de forma gradual e permitem aprender jogando.
* **Objetivos:** Entretenimento e desafios estratégicos acessíveis, com interesse em histórias misteriosas descobertas organicamente pelo gameplay (sem textos longos interrompendo a ação).
* **Frustrações:** Excesso de regras iniciais, partidas longas demais, textos excessivos ou sensação de derrota exclusiva por sorte.
* **Necessidades:** Interface legível na vertical, introdução gradual de mecânicas, partidas de até 20 minutos e curva de dificuldade equilibrada.

### 2.2 - Jornada do Usuário (Fluxo Principal)
1. **Acesso ao jogo:** Inicialização na tela principal pelo smartphone.
2. **Seleção de Jornada:** Escolha da temática, narrativa, cartas e Ser Ancestral.
3. **Formação do Grimório Inicial:** Recebimento de 15 cartas (10 fixas + 5 escolhidas pelo jogador a partir do Códice).
4. **Entrada no Ato I:** Apresentação das opções de progresso (Fragmentos).
5. **Escolha de um Fragmento:** Definição do próximo evento (*Confronto*, *Fortúnio* ou *Presságio*).
6. **Resolução do Evento:** Combate tático ou obtenção de recompensas/melhorias.
7. **Gerenciamento do Grimório:** Obtenção e evolução de cartas para o Códice.
8. **Progressão entre Atos:** Avanço pelos 5 Atos com dificuldade progressiva.
9. **Confronto com o Ser Ancestral:** Batalha final do último Ato.
10. **Encerramento:** Conclusão da Jornada (Vitória, Derrota ou Rendição) com salvamento de progressão no Códice.

> **Fluxo Resumido:**  
> Acesso ao jogo $\rightarrow$ Seleção da Jornada $\rightarrow$ Formação do Grimório $\rightarrow$ Ato $\rightarrow$ Escolha de Fragmento $\rightarrow$ Resolução do Evento $\rightarrow$ Progressão $\rightarrow$ Próximo Ato $\rightarrow$ Ser Ancestral $\rightarrow$ Conclusão / Game Over

![Fluxograma: Jornada do usuario](./DiagramasTGC/JornadaDeUsuario.jpeg)

### 2.3 - Requisitos do Sistema

#### 2.3.1 — Requisitos Funcionais (RF)
* **RF01:** Iniciar uma nova Jornada.
* **RF02:** Montar o Grimório inicial da Jornada.
* **RF03:** Continuar uma Jornada previamente interrompida.
* **RF04:** Salvar o progresso da Jornada.
* **RF05:** Exibir e permitir a escolha de Fragmentos.
* **RF06:** Resolver eventos da Jornada.
* **RF07:** Executar confrontos utilizando as regras de combate do jogo.
* **RF08:** Controlar atributos, estados e efeitos das cartas durante os confrontos.
* **RF09:** Gerenciar o Grimório e o Códice.
* **RF10:** Registrar a evolução persistente das cartas.
* **RF11:** Gerenciar a progressão da Jornada entre Atos e Fragmentos.
* **RF12:** Identificar e processar condições de vitória, derrota, empate e rendição.
* **RF13:** Permitir o acesso às configurações do aplicativo.

#### 2.3.2 — Requisitos Não Funcionais (RNF)
* **RNF01:** O jogo deve funcionar offline em suas funcionalidades principais.
* **RNF02:** O sistema deve ser desenvolvido para smartphones com **orientação vertical**.
* **RNF03:** Desempenho otimizado para dispositivos móveis de entrada e intermediários compatíveis.
* **RNF04:** Duração planejada de cada Jornada em **aproximadamente 20 minutos ou menos**.
* **RNF05:** Interface com legibilidade garantida em telas verticais de smartphones.
* **RNF06:** Feedback visual e/ou sonoro claro para ações e consequências.
* **RNF07:** Introdução progressiva das principais mecânicas (*onboarding* natural).
* **RNF08:** Armazenamento consistente para salvamento de partidas e progressão persistente.
* **RNF09:** Aplicação consistente das regras de combate e efeitos das cartas.
* **RNF10:** Tempo de resposta adequado para interações em dispositivos móveis.

### 2.4 - Modelagem de Casos de Uso
* **Ator Principal:** Jogador.
* **Casos de Uso Principais:**
  * `UC01 - Iniciar/Continuar Jornada` (Vinculado a RF01, RF03, RF04)
  * `UC02 - Montar Grimório` (Vinculado a RF02, RF09)
  * `UC03 - Selecionar Fragmento` (Vinculado a RF05, RF11)
  * `UC04 - Realizar Combate / Confronto` (Vinculado a RF06, RF07, RF08)
  * `UC05 - Evoluir Cartas no Códice` (Vinculado a RF09, RF10)

![Modelagem do caso de uso](./DiagramasTGC/CasoDeUso.jpeg)

---

## 3. Projetando Soluções

### 3.1 - Projeto Arquitetural

#### 3.1.1 - Definição da Arquitetura
O projeto adota uma arquitetura em camadas estruturada em componentes independentes para desacoplar a lógica de jogo, interface e persistência, garantindo eficiência em dispositivos móveis:
1. **Camada de Apresentação (UI/UX):** Responsável por renderizar as telas verticais, gerenciar animações de toque e interações táteis (Godot Engine / Unity). Utiliza componentes adaptáveis para diferentes resoluções de smartphones.
2. **Camada de Lógica de Jogo / Domínio:** Concentra as regras de negócio, incluindo a máquina de estados do combate, gestão de turnos, cálculo de efeitos das cartas, árvore de progressão de Atos/Fragmentos e controle do Grimório.
3. **Camada de Persistência de Dados:** Responsável por serializar o estado da Jornada em andamento e salvar a coleção global do jogador (*Códice* e evolução de cartas) utilizando armazenamento local seguro (ex: SQLite ou JSON estrito).

#### 3.1.2 - Diagrama Arquitetural de Camadas (Visão Textual)
```text
[ Camada de Apresentação (UI Mobile Vertical) ]
                      ↓ (Controladores de Eventos)
[ Camada de Domínio / Lógica de Jogo ]
   ├── Gerenciador de Jornada (Atos & Fragmentos)
   ├── Motor de Combate por Turnos
   └── Gerenciador de Grimório e Códice
                      ↓ (Interfaces de Repositório)
[ Camada de Persistência (Armazenamento Local) ]
```

### 3.2 - Diagrama de Classes (Estrutura Básica)

A modelagem orientada a objetos orienta-se em torno das seguintes classes e estruturas essenciais:

* **`Jogador`**
  * Atributos: `id`, `codiceGlobal` (Lista de `Carta`).
  * Métodos: `iniciarJornada()`, `salvarProgresso()`.

* **`Jornada`**
  * Atributos: `idJornada`, `tematica`, `atoAtual` (1 a 5), `serAncestral`.
  * Métodos: `avancarAto()`, `verificarCondicaoFim()`.

* **`Grimorio`**
  * Atributos: `cartasAtivas` (Lista de `Carta`), `limiteMaximo`.
  * Métodos: `adicionarCarta()`, `removerCarta()`, `embaralhar()`.

* **`Carta`**
  * Atributos: `idCarta`, `nome`, `custo`, `efeito`, `nivelEvolucao`.
  * Métodos: `aplicarEfeito()`, `evoluir()`.

* **`Combate`**
  * Atributos: `turno`, `vidaJogador`, `vidaInimigo`, `maoAtual`.
  * Métodos: `comprarCarta()`, `jogarCarta()`, `encerrarTurno()`.

* **`Fragmento`**
  * Atributos: `tipo` (Confronto, Fortúnio, Presságio), `recompensa`.
  * Métodos: `resolverEvento()`.

### 3.3 - Fluxograma e Diagramas de Atividades

![Fluxo de Gameplay: Mapa](./DiagramasTGC/Fluxograma%20do%20mapa.png)

![Fluxo de Gameplay: Batalha](./DiagramasTGC/Fluxograma%20das%20batalhas.png)

---

## 4 - Análise de mercado e prototipação

### 4.1 - Canvas do projeto

https://docs.google.com/presentation/d/1jJEHdUPtM8t6G_P68a-VWNGFCHWJyO9Q/edit?usp=sharing&ouid=106762526168710693673&rtpof=true&sd=true

### 4.2 - Matriz Sw2h

https://docs.google.com/spreadsheets/d/1sSi7lTZR1olC8VpbyIxTk0xA6zX5aWCLdWdl_wd1NJQ/edit?usp=sharing

### 4.3 - Análise de risco

https://docs.google.com/spreadsheets/d/1EJ3GIUGR3uy74NiZqVAJBsXIUmUhU0XWlCSVxX45nGU/edit?usp=sharing

### 4.4 - Prototipo

https://www.figma.com/proto/IYvZGRu2LwQfJEHItbg98L/Prototype-Old-Codex?node-id=3-3&t=Bih5hHm6A68rzA1b-1

### 4.5 - Areas da TI envolvidas 

* Desenvolvimento de jogos;
* Engenharia e arquitetura de Software;
* Modelagem de sistema;
* UX/UI;
* Banco de dados;
* Desenvolvimento mobile;
* Algoritmos;
* Teste de software;

### 4.6: Pitch
* Problema
* mercado/interessados
* Solucao
* Diferencial

https://docs.google.com/presentation/d/1aJvNADIyaCVOLhHqk2rMWiYAyZE3KWxko0lvpyVWjh0/edit?usp=sharing

---

## 6 - Validação e Entrega

### 6.1 - Escopo dos Testes:

Fluxo principal do jogo:

* Inicialização da aplicação e carregamento do menu principal.
* Início de uma nova Jornada e utilização da funcionalidade "Continuar Jornada".
* Formação do Grimório inicial com 10 cartas fixas e 5 escolhidas pelo jogador.
* Progressão pelos cinco Atos da Jornada.
* Apresentação e seleção dos Fragmentos disponíveis.
* Execução dos eventos de Confronto, Fortúnio e Presságio.
* Enfrentamento do Ser Ancestral.
* Encerramento da Jornada por vitória, derrota ou rendição.

Mecânicas de combate:

* Distribuição inicial de quatro cartas e compra durante os turnos.
* Limite máximo de seis cartas na mão.
* Funcionamento das fases de Compra, Main Phase, Battle Phase e End Phase.
* Invocação de criaturas e Estruturas conforme seus Levels e requisitos de sacrifício.
* Aplicação de dano, HP, LP, Armadura e efeitos de cura.
* Utilização de Magias Normais e Magias Rápidas.
* Resolução de correntes de Magias Rápidas em ordem inversa.
* Funcionamento dos Totens e das Cinzas.
* Condições de vitória, derrota, empate e deck-out.

Gerenciamento e evolução de cartas:

* Construção e modificação do Grimório, respeitando o limite de 15 a 30 cartas.
* Armazenamento das cartas desbloqueadas no Códice.
* Persistência das cartas e de seus níveis de evolução entre Jornadas.
* Distribuição de experiência após Confrontos vencidos.
* Evolução das cartas até o Nível 5.
* Aplicação de especializações para criaturas e Estruturas.
* Tratamento especial das Criaturas Lendárias, que não recebem experiência.

Interface e experiência do usuário:

* Funcionamento dos menus, botões e interações por toque.
* Visualização das cartas, atributos e efeitos.
* Legibilidade dos textos e elementos gráficos na orientação vertical.
* Apresentação de informações sobre o estado do combate.
* Feedback visual para ações válidas e inválidas.
* Clareza das escolhas de Fragmentos.

Desempenho e persistência:

* Estabilidade durante partidas prolongadas.
* Tempo de carregamento das telas.
* Consumo de memória e processamento.
* Funcionamento offline.
* Salvamento e recuperação do progresso da Jornada.
* Integridade dos dados persistentes do Códice.

### 6.2 - O que fica fora do escopo:

Não serão contemplados nesta etapa os recursos que não fazem parte do protótipo acadêmico ou que ainda não foram aprovados para implementação.

Entre eles, destacam-se:

* Modo multiplayer, considerado uma possibilidade futura.
* Sistemas de compras internas ou monetização.
* Integrações com serviços online não previstos para o protótipo.
* Jornadas, cartas e conteúdos narrativos planejados exclusivamente para expansões futuras.
* Funcionalidades ainda não implementadas ou formalizadas no escopo da versão avaliada.

### 6.3 - Tipos de Testes Específicos para Jogos

### 6.3.1 - Teste de Fumaça (Smoke Test)

Os testes de fumaça serão realizados após a disponibilização de novas versões executáveis do jogo, com o objetivo de verificar rapidamente se as funcionalidades essenciais continuam operacionais.
Serão verificadas as seguintes operações:

* Inicialização do jogo sem travamentos.
* Carregamento correto do menu principal.
* Início de uma nova Jornada.
* Carregamento do Grimório inicial.
* Apresentação dos Fragmentos disponíveis.
* Inicialização de um Confronto.
* Execução de pelo menos um turno completo.
* Encerramento de um Confronto sem falhas.
* Retorno à progressão da Jornada após uma vitória.

Resultado esperado: o jogador deverá conseguir acessar o jogo, iniciar uma Jornada e realizar um Confronto básico sem erros que impeçam a continuidade.

### 6.3.2 - Testes de Funcionalidade

Os testes funcionais terão como objetivo verificar se as mecânicas implementadas apresentam os comportamentos definidos na documentação do projeto.

| Funcionalidade | Teste                                               | Resultado esperado                                    |
| -------------- | --------------------------------------------------- | ----------------------------------------------------- |
| Grimório       | Tentar adicionar mais de 30 cartas                  | O sistema impede a operação                           |
| Mão do jogador | Ultrapassar seis cartas                             | O jogador deve descartar até retornar ao limite       |
| Invocação      | Invocar criatura Level 4 sem sacrifício             | A ação é impedida                                     |
| Combate        | Atacar uma criatura adversária                      | O dano simultâneo é calculado corretamente            |
| Armadura       | Atacar uma criatura protegida                       | A Armadura recebe dano antes do HP                    |
| Magias Rápidas | Ativar múltiplas respostas                          | Os efeitos são resolvidos em ordem inversa            |
| Deck-out       | Tentar comprar com Grimório vazio na Fase de Compra | O participante é derrotado                            |
| Códice         | Desbloquear uma nova carta                          | A carta permanece registrada entre Jornadas           |
| Evolução       | Utilizar uma carta em Confronto vencido             | A carta recebe XP conforme as regras                  |
| Rendição       | Selecionar a opção de rendição                      | A Jornada termina e a tela de Game Over é apresentada |

Também serão executados testes de situações excepcionais, como ataques sem alvos válidos, efeitos que eliminam simultaneamente ambos os participantes e tentativas de utilizar cartas fora das fases permitidas.

### 6.3.3 - Testes de Regressão

Os testes de regressão serão executados após modificações nas mecânicas ou correções de defeitos.
Seu objetivo será garantir que alterações recentes não comprometam funcionalidades anteriormente validadas.

Por exemplo, após uma alteração no cálculo de dano, deverão ser novamente verificados:

* Dano entre criaturas.
* Dano excedente aplicado aos LP.
* Funcionamento da Armadura.
* Cura de criaturas e Estruturas.
* Destruição e envio de cartas para as Cinzas.
* Efeitos de Magias que modificam atributos.

Os testes de regressão serão priorizados conforme o impacto da alteração realizada.

### 6.3.4 - Testes de Desempenho e Estabilidade

Esses testes avaliarão o comportamento da aplicação durante a execução em smartphones com diferentes capacidades de processamento e memória.

Serão observados:

* Taxa média de quadros por segundo (FPS).
* Quedas bruscas de desempenho durante animações e combates.
* Consumo de memória RAM.
* Tempo de carregamento das Jornadas e Confrontos.
* Estabilidade após múltiplos Confrontos consecutivos.
* Possíveis vazamentos de memória.
* Tempo de resposta aos comandos do jogador.

Como meta inicial sugerida, o protótipo poderá utilizar 30 FPS estáveis como referência mínima de desempenho em dispositivos compatíveis, com posterior validação durante os testes.

### 6.3.5 - Testes de Compatibilidade

Os testes de compatibilidade verificarão o funcionamento do jogo em diferentes configurações de dispositivos móveis.
O foco será a adaptação da interface para smartphones com orientação vertical, considerando diferentes resoluções, tamanhos e proporções de tela.

Serão avaliados:

* Posicionamento correto dos elementos visuais.
* Legibilidade das cartas e dos textos.
* Funcionamento dos comandos por toque.
* Ausência de elementos cortados ou sobrepostos.
* Comportamento em diferentes versões do sistema operacional.
* Funcionamento sem conexão com a internet.
* A relação definitiva de dispositivos e versões de sistema operacional deverá ser estabelecida conforme os equipamentos disponíveis para a equipe.

### 6.3.6 - Testes de Usabilidade e Acessibilidade

Os testes de usabilidade buscarão identificar dificuldades encontradas pelos jogadores durante a utilização do protótipo.

Serão observados aspectos como:

* Facilidade para compreender as regras básicas de combate.
* Clareza das informações apresentadas nas cartas.
* Compreensão dos requisitos de invocação e sacrifício.
* Facilidade para selecionar Fragmentos.
* Compreensão das diferenças entre Grimório e Códice.
* Identificação dos tipos de cartas por cores, ícones e elementos gráficos.
* Clareza dos feedbacks apresentados após ataques, danos e efeitos.
* Adequação da duração das sessões ao público-alvo.
Os testes também deverão observar se jogadores iniciantes conseguem compreender progressivamente as mecânicas sem depender de explicações externas constantes.

### 6.3.7 - Testes de Qualidade Linguística (LQA)

Os testes de qualidade linguística terão como objetivo verificar a clareza e a consistência dos textos apresentados no jogo.

Serão analisados:
- Erros ortográficos e gramaticais.
- Textos cortados ou sobrepostos na interface.
- Consistência dos nomes de mecânicas e elementos do universo.
- Clareza das descrições dos efeitos das cartas.
- Coerência entre textos narrativos e acontecimentos da Jornada.
- Padronização de termos como Jornada, Ato, Fragmento, Grimório, Códice e Ser Ancestral.
Caso sejam adicionados outros idiomas futuramente, os testes também deverão contemplar a qualidade das traduções.

### 6.4 - Ambiente de Testes e Recursos

### 6.4.1 - Hardware e dispositivos

Os testes serão realizados prioritariamente em smartphones, utilizando os dispositivos disponíveis para a equipe de desenvolvimento.
Sempre que possível, serão utilizados aparelhos de diferentes capacidades para avaliar o desempenho do jogo em condições variadas.

Ambiente                                               Finalidade
--------------------------------------------------  || ------------------------------------------------------------------------------
Computador de desenvolvimento	                       Execução de testes técnicos, depuração e análise de falhas
Smartphone de entrada	                               Avaliação do desempenho mínimo e consumo de recursos
Smartphone intermediário	                           Validação do funcionamento e desempenho geral
Smartphone com diferentes dimensões de tela	           Verificação da adaptação da interface vertical

Os modelos específicos dos dispositivos deverão ser registrados durante a execução dos testes.

### 6.4.2 - Ferramentas de rastreamento de bugs

Sugere-se a utilização do GitHub Issues ou Trello para registrar e acompanhar os defeitos identificados.

Cada ocorrência deverá conter:
* Identificador do defeito.
* Descrição do problema.
* Etapas necessárias para reproduzi-lo.
* Resultado esperado e resultado obtido.
* Severidade.
* Versão do jogo em que foi identificado.
* Situação atual da correção.

### 6.4.3 - Ferramentas de automação e testes unitários

As ferramentas utilizadas dependerão da engine e das tecnologias escolhidas para o desenvolvimento.

Sempre que possível, deverão ser implementados testes automatizados para regras determinísticas, como:
* Cálculo de dano e Armadura.
* Validação de invocações e sacrifícios.
* Controle dos limites do Grimório e da mão.
* Distribuição de experiência.
* Resolução de efeitos de Magias.
* Verificação das condições de vitória e derrota.

Também poderão ser utilizadas ferramentas de profiling disponibilizadas pela engine escolhida para monitoramento de memória e processamento.

### 6.5 - Equipe e Papéis

* Considerando o caráter acadêmico do projeto, as responsabilidades de teste poderão ser distribuídas entre os integrantes da equipe de desenvolvimento.
* Coordenador de Testes / QA Lead: responsável por organizar os procedimentos de teste, estabelecer prioridades, acompanhar defeitos e consolidar os resultados.
* Desenvolvedores: responsáveis pela execução de testes unitários, correção de defeitos e validação técnica das funcionalidades implementadas.
* Testadores Manuais: responsáveis por executar os casos de teste definidos e explorar o jogo em busca de comportamentos inesperados.
* Playtesters: jogadores convidados para experimentar o protótipo, fornecendo feedback sobre dificuldade, compreensão das mecânicas, interface e experiência geral.

Os papéis poderão ser acumulados por um mesmo integrante, conforme o tamanho da equipe.

### 6.6 - Critérios de Entrada e Saída

### 6.6.1 - Critérios de Entrada

Os testes de uma nova versão poderão começar quando:
* Uma versão executável do jogo estiver disponível.
* A aplicação puder ser iniciada sem erros de compilação bloqueantes.
* As funcionalidades previstas para a versão estiverem implementadas.
* Os requisitos e comportamentos esperados estiverem documentados.
* O ambiente e os dispositivos necessários estiverem disponíveis.
* Os casos de teste correspondentes estiverem preparados.

### 6.6.2 - Critérios de Saída

Para considerar uma versão do protótipo apta a avançar para a próxima etapa de desenvolvimento ou avaliação acadêmica, propõem-se os seguintes critérios:

Critério	                                                                           Meta proposta
----------------------------------------------------------------------------------- || --------------------------------------------------------------------------------------
Execução dos testes críticos	                                                       100%
Defeitos críticos em aberto	                                                           0
Defeitos de alta severidade que impedem o fluxo principal	                           0
Aprovação dos testes funcionais críticos	                                           100%
Desempenho	                                                                           Meta inicial de 30 FPS, sujeita à validação
Estabilidade	                                                                       Ausência de travamentos reproduzíveis no fluxo principal
Persistência	                                                                       Nenhuma perda ou corrupção de dados nos cenários críticos
Compatibilidade	                                                                       Funcionamento nos dispositivos definidos para o protótipo
Usabilidade	                                                                           Ausência de problemas que impeçam a compreensão das ações essenciais

A versão será considerada aprovada quando os critérios definidos forem atendidos e os defeitos restantes não comprometerem o funcionamento das funcionalidades essenciais.

---

## 7 - Planejamento de Manutenção

### 7.1 - Manutenção Corretiva

A manutenção corretiva será responsável pela identificação e resolução de falhas encontradas durante os testes ou após a disponibilização do protótipo.
As correções terão como prioridade os problemas que comprometam o funcionamento das mecânicas centrais ou impeçam a continuidade da experiência do jogador.

Entre os principais cenários previstos estão:
* Correção de erros nos cálculos de dano, HP, LP e Armadura.
* Correção de falhas nas regras de invocação e sacrifício de cartas.
* Resolução de problemas na execução de Magias Normais e Magias Rápidas.
* Correção de inconsistências na geração procedural dos Fragmentos.
* Resolução de falhas no salvamento e carregamento das Jornadas.
* Correção de problemas na persistência das cartas e de sua evolução no Códice.
* Ajustes em comportamentos inesperados de inimigos e Seres Ancestrais.
* Correção de travamentos, erros visuais e problemas de navegação.

Os defeitos identificados deverão ser registrados e classificados de acordo com sua severidade, permitindo que a equipe priorize aqueles com maior impacto sobre o funcionamento do jogo.

### 7.2 - Manutenção Preventiva

A manutenção preventiva terá como objetivo reduzir a ocorrência de falhas futuras por meio da revisão periódica do código, da documentação e dos componentes do sistema.

Serão adotadas as seguintes práticas:
* Organização e padronização do código-fonte.
* Revisão das funcionalidades implementadas.
* Remoção de códigos obsoletos ou não utilizados.
* Refatoração de componentes com responsabilidades excessivas.
* Utilização de controle de versão para acompanhar alterações.
* Execução de testes de regressão após modificações relevantes.
* Revisão dos mecanismos de persistência de dados.
* Monitoramento do consumo de memória e processamento.

Também será priorizada a separação entre as regras de negócio e os elementos visuais do jogo.
Por exemplo, o cálculo de dano deverá ser realizado por componentes responsáveis pela lógica de combate, evitando que essas regras fiquem diretamente vinculadas às animações ou aos elementos da interface.
Essa abordagem busca facilitar futuras correções e reduzir a possibilidade de efeitos colaterais.

### 7.3 - Manutenção Adaptativa

A manutenção adaptativa será aplicada quando forem necessárias modificações para garantir o funcionamento do jogo em novos ambientes ou condições tecnológicas.

As principais atividades previstas incluem:
* Adequação a novas versões dos sistemas operacionais móveis.
* Ajustes para diferentes resoluções e proporções de tela.
* Atualização de bibliotecas e dependências utilizadas.
* Adaptação a mudanças na engine escolhida.
* Otimização para dispositivos com diferentes capacidades de hardware.
* Ajustes necessários para eventual distribuição em lojas de aplicativos.

Essas alterações deverão preservar, sempre que possível, a compatibilidade com os dispositivos definidos como público-alvo do protótipo.

### 7.4 - Manutenção Evolutiva

A manutenção evolutiva será responsável pela implementação de melhorias e novas funcionalidades que ampliem as possibilidades do jogo.

Entre as expansões consideradas estão:
* Inclusão de novas Jornadas com narrativas e ambientações próprias.
* Adição de novos Atos, Fragmentos e eventos.
* Implementação de novas criaturas, Estruturas e Magias.
* Ampliação das possibilidades de evolução e especialização das cartas.
* Inclusão de novos Presságios e Seres Ancestrais.
* Expansão do Códice com novas cartas desbloqueáveis.
* Implementação de novos efeitos e interações de combate.
* Introdução de novos modos de jogo, como um possível multiplayer.

As funcionalidades futuras deverão ser avaliadas individualmente quanto ao impacto na arquitetura, no desempenho e no balanceamento.

---

## 8 - Planejamento de Escalabilidade

### 8.1 - Objetivo da Escalabilidade

A escalabilidade do projeto consiste na capacidade de ampliar o conteúdo, as funcionalidades e a complexidade do jogo sem comprometer significativamente seu desempenho, sua estabilidade ou sua facilidade de manutenção.
Como o projeto foi concebido inicialmente para funcionar offline, o planejamento priorizará a escalabilidade estrutural e funcional, e não o aumento da capacidade de servidores ou de usuários simultâneos.
A arquitetura deverá permitir que novos elementos sejam incorporados ao jogo de maneira organizada, reduzindo a necessidade de modificar componentes já consolidados.

### 8.2 - Escalabilidade do Sistema de Cartas

O sistema de cartas deverá ser estruturado de forma que novas cartas possam ser adicionadas sem exigir a criação de uma lógica completamente independente para cada uma delas.

As cartas serão organizadas conforme suas categorias e características, incluindo:
* Criaturas comuns.
* Estruturas.
* Totens.
* Magias Normais.
* Magias Rápidas.
* Criaturas Lendárias.

Cada carta poderá apresentar atributos e comportamentos específicos, respeitando as regras de sua categoria.
Recomenda-se que os dados das cartas, como nome, atributos, Level de invocação, descrição e efeitos, sejam separados da lógica responsável por interpretar suas ações.
Dessa forma, a inclusão de uma nova criatura poderá exigir principalmente o cadastro de seus atributos e características, enquanto os efeitos reutilizáveis poderão ser processados pelos sistemas existentes.
Essa organização também facilitará alterações de balanceamento sem a necessidade de modificar diretamente o funcionamento do combate.

### 8.3 - Escalabilidade das Jornadas e Fragmentos

O sistema de Jornadas deverá permitir a inclusão de novos conteúdos narrativos e desafios sem exigir a reconstrução do mecanismo principal de progressão.

Cada Jornada poderá possuir características próprias, como:
* Ambientação e narrativa.
* Conjunto de cartas disponíveis.
* Inimigos e Presságios.
* Ser Ancestral.
* Eventos e recompensas.
* Configurações de geração dos Fragmentos.

O mecanismo responsável pela geração procedural deverá ser desenvolvido de maneira independente dos conteúdos específicos de cada Jornada.
Assim, novas Jornadas poderão reutilizar as regras gerais de progressão, utilizando configurações próprias para determinar os eventos e desafios apresentados.
Essa abordagem busca facilitar a expansão do conteúdo e preservar a consistência das mecânicas existentes.

### 8.4 - Escalabilidade do Sistema de Combate

O sistema de combate deverá ser desenvolvido com componentes organizados por responsabilidades.

Recomenda-se a separação das seguintes funcionalidades:
Componente	Responsabilidade
Gerenciador de Combate	Controlar o início, andamento e encerramento dos Confrontos
Gerenciador de Turnos	Controlar as fases e a alternância dos participantes
Sistema de Cartas	Validar a utilização e as propriedades das cartas
Sistema de Efeitos	Processar Magias, habilidades e modificadores
Sistema de Dano	Calcular dano, HP, LP e Armadura
Sistema de Invocação	Validar Levels, sacrifícios e espaços disponíveis
Sistema de Vitória	Verificar vitória, derrota, empate e deck-out

Essa divisão representa uma proposta de organização arquitetural, podendo ser adaptada conforme a engine e a arquitetura de software escolhidas.

### 8.5 - Escalabilidade do Códice e da Persistência

O Códice representa a coleção persistente de cartas desbloqueadas pelo jogador e poderá crescer conforme novas Jornadas e recompensas forem adicionadas.

O sistema de persistência deverá ser preparado para armazenar informações relacionadas a:
* Cartas desbloqueadas.
* Níveis de evolução.
* Experiência acumulada.
* Especializações escolhidas.
* Progresso das Jornadas.
* Dados necessários para continuar uma Jornada interrompida.
Recomenda-se utilizar identificadores únicos para as cartas, evitando que alterações em seus nomes comprometam os dados armazenados.

Também deverá ser considerada a utilização de versões para os dados de salvamento, permitindo futuras adaptações na estrutura sem provocar perda de progresso.

A solução definitiva de armazenamento será estabelecida durante a definição da arquitetura do projeto.

### 8.6 - Escalabilidade de Desempenho

A ampliação do conteúdo do jogo não deverá provocar crescimento descontrolado do consumo de memória ou processamento.

Para isso, serão consideradas práticas como:
* Carregamento apenas dos recursos necessários para a tela ou Confronto atual.
* Reutilização de elementos visuais quando tecnicamente adequado.
* Liberação de recursos que não estejam mais sendo utilizados.
* Otimização de imagens, animações e efeitos.
* Redução de cálculos desnecessários durante os turnos.
* Organização eficiente das estruturas de dados utilizadas para cartas e eventos.
* Monitoramento do desempenho após a inclusão de novos conteúdos.
Como o jogo utiliza um tabuleiro com quantidade limitada de espaços, a complexidade do combate deverá ser controlada principalmente pelo número de efeitos simultâneos e pelas interações entre cartas.

A validação dessas otimizações será realizada por meio dos testes de desempenho definidos no Plano de Testes.

---

## 9 - Controle de Versões e Atualizações

### 9.1 - Versionamento do Projeto

Será utilizado um sistema de controle de versão, preferencialmente Git, para registrar as alterações realizadas durante o desenvolvimento.
O versionamento permitirá acompanhar a evolução do código, identificar mudanças que introduziram defeitos e recuperar versões anteriores quando necessário.
Recomenda-se a utilização de um repositório centralizado, como GitHub, para organizar o histórico do projeto.

### 9.2 - Organização das Atualizações

As atualizações poderão ser classificadas em três categorias:

Tipo	    Descrição	                                     Exemplo
--------- || --------------------------------------------- || ----------------------------------------------------------------------
Correção	Resolução de falhas existentes	                 Corrigir cálculo incorreto de Armadura
Melhoria	Aperfeiçoamento de funcionalidades	             Otimizar a interface do Grimório
Expansão	Inclusão de novos recursos	                     Adicionar uma nova Jornada

Antes da integração de alterações relevantes, deverão ser executados testes correspondentes às funcionalidades modificadas.

### 9.3 - Documentação das Alterações

Cada atualização relevante deverá possuir um registro contendo:
* Versão do projeto.
* Data da alteração.
* Funcionalidades modificadas.
* Defeitos corrigidos.
* Novos recursos implementados.
* Possíveis impactos sobre outras mecânicas.
* Testes realizados para validar as modificações.

Essa documentação facilitará a manutenção e permitirá acompanhar a evolução técnica do projeto durante o desenvolvimento acadêmico.

---

## 10. Monitoramento e Identificação de Problemas

### 10.1 - Monitoramento Técnico

Durante o desenvolvimento e os testes, serão acompanhados indicadores relacionados à estabilidade e ao desempenho do jogo.

Entre os principais indicadores estão:
- Quantidade de falhas identificadas por versão.
- Frequência de travamentos.
- Consumo de memória.
- Taxa média de FPS.
- Tempo de carregamento.
- Ocorrência de falhas no salvamento.
- Quantidade de testes executados e aprovados.

Os resultados serão utilizados para identificar componentes que necessitam de otimização ou refatoração.

### 10.2 - Registro e Priorização de Defeitos

Os problemas encontrados serão classificados conforme sua severidade.

Severidade	        Descrição	                                                   Exemplo
----------------- || ---------------------------------------------------------- || -----------------------------------------------------------------
Crítica	            Impede a utilização ou provoca perda de dados	               Corrupção do Códice
Alta	            Compromete uma funcionalidade essencial	                       Impossibilidade de finalizar um Confronto
Média	            Afeta uma funcionalidade sem impedir completamente o jogo	   Efeito visual incorreto após uma Magia
Baixa	            Problema de pequeno impacto	                                   Desalinhamento de texto em uma carta

Defeitos críticos e de alta severidade terão prioridade sobre melhorias estéticas ou expansões de conteúdo.

### 10.3 - Feedback dos Jogadores

Durante os testes do protótipo, os participantes poderão relatar problemas relacionados à experiência de utilização.

Serão considerados especialmente:
* Dificuldades na compreensão das regras.
* Problemas de legibilidade.
* Comportamentos inesperados das cartas.
* Situações de desequilíbrio nos Confrontos.
* Dificuldades na navegação entre telas.
* Problemas relacionados à duração das Jornadas.

Essas informações poderão orientar tanto manutenções corretivas quanto melhorias evolutivas.

---

## 11 - Planejamento de Continuidade e Recuperação

### 11.1 - Proteção dos Dados

Como o jogo possui progressão persistente, a integridade dos dados do jogador será considerada uma prioridade.
O sistema deverá buscar evitar perdas de informações relacionadas ao Códice, à evolução das cartas e ao progresso das Jornadas.

Serão consideradas as seguintes medidas:
* Validação dos dados antes do salvamento.
* Tratamento de falhas durante operações de leitura e escrita.
* Verificação da integridade dos arquivos de progresso.
* Utilização de mecanismos de recuperação quando tecnicamente viáveis.
* Testes de interrupção inesperada da aplicação.

### 11.2 - Recuperação de Falhas

O sistema deverá tratar situações inesperadas de maneira a reduzir os impactos sobre o progresso do jogador.

Entre os cenários a serem avaliados estão:
* Fechamento inesperado da aplicação.
* Interrupção durante o salvamento.
* Falha no carregamento de uma Jornada.
* Dados persistentes incompatíveis com uma versão atualizada.
* Interrupção do jogo durante um Confronto.

O comportamento de recuperação dependerá das regras definitivas de salvamento e continuidade da Jornada.

### 11.3. Continuidade do Desenvolvimento

Para reduzir riscos relacionados à perda do código-fonte e dos materiais do projeto, recomenda-se manter o repositório atualizado e realizar cópias de segurança dos arquivos essenciais.
A documentação técnica também deverá acompanhar as alterações relevantes na arquitetura e nas mecânicas.

## 12 - Critérios de Avaliação da Manutenção e Escalabilidade

A eficácia das estratégias adotadas será avaliada por meio de critérios técnicos e funcionais.

Critério	                             Resultado esperado
-------------------------------------- || ------------------------------------------------------------------------------------------------------------------
Manutenibilidade	                     Possibilidade de corrigir defeitos sem alterar componentes não relacionados
Modularidade	                         Separação clara das responsabilidades dos sistemas
Reutilização	                         Aproveitamento de regras e componentes existentes
Extensibilidade	                         Inclusão de novas cartas e Jornadas sem reconstruir sistemas centrais
Compatibilidade	                         Funcionamento nos dispositivos definidos para o protótipo
Desempenho	                             Manutenção dos indicadores estabelecidos no Plano de Testes
Integridade	                             Preservação dos dados persistentes do jogador
Confiabilidade	                         Ausência de falhas críticas nas funcionalidades principais
Documentação	                         Registro das alterações e decisões arquiteturais relevantes