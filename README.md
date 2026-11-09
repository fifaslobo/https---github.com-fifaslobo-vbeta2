# TechRepair — Sistema de Gestão de Reparações de Equipamentos Informáticos

Aplicação Windows Forms em C# para a empresa fictícia **TechRepair**, especializada em
assistência técnica e reparação de equipamentos informáticos.

A aplicação é **real e executável**: está ligada a uma base de dados **SQLite**
(`techrepair.db`), todas as operações principais estão implementadas e os dados
mantêm-se depois de fechar e reabrir o programa.

---

## 1. Índice

1. [Tecnologias utilizadas](#2-tecnologias-utilizadas)
2. [Instalação e execução](#3-instalação-e-execução)
3. [Estrutura do projeto](#4-estrutura-do-projeto)
4. [Arquitetura da aplicação](#5-arquitetura-da-aplicação)
5. [Modelo de dados (DER, modelo relacional e dicionário)](#6-modelo-de-dados)
6. [Funcionalidades implementadas](#7-funcionalidades-implementadas)
7. [Validações e regras de negócio](#8-validações-e-regras-de-negócio)
8. [Testes efetuados e resultados](#9-testes-efetuados-e-resultados)
9. [Guia rápido de utilização](#10-guia-rápido-de-utilização)
10. [Dicas para a apresentação](#11-dicas-para-a-apresentação)

---

## 2. Tecnologias utilizadas

| Tecnologia | Versão / Detalhe |
|---|---|
| Linguagem | C# 14 |
| Interface gráfica | Windows Forms (WinForms) |
| Plataforma | .NET 10 (`net10.0-windows`) — compatível com .NET 8+ |
| Base de dados | SQLite (ficheiro `techrepair.db`) |
| Acesso a dados | `Microsoft.Data.Sqlite` 10.0.13 |
| IDE de desenvolvimento | Visual Studio 2022 (17.x) ou superior / Rider / VS Code |
| Idioma da aplicação | Português de Portugal (`pt-PT`) |
| Formato de datas | `dd/MM/yyyy` |
| Formato monetário | `0,00 €` (cultura `pt-PT`) |
| Dependências externas | Apenas o pacote NuGet `Microsoft.Data.Sqlite` |

> **Nota sobre a versão do .NET.** O projeto tem como alvo `net10.0-windows`, versão
> instalada no ambiente de desenvolvimento. Se a máquina de avaliação tiver apenas o
> .NET 8, basta alterar a propriedade `<TargetFramework>` para `net8.0-windows` em
> `TechRepair/TechRepair.csproj` (e `net8.0-windows` no projeto de testes). **Não é
> necessário alterar mais nenhum ficheiro** — todo o código é compatível com .NET 8.

---

## 3. Instalação e execução

### 3.1 Pré-requisitos

* Windows 10 ou superior.
* [.NET Desktop Runtime 8.0 ou superior](https://dotnet.microsoft.com/download/dotnet/8.0)
  (ou o .NET SDK completo, para compilar).
* Visual Studio 2022 com a carga de trabalho **"Desenvolvimento de aplicações .NET de
  ambiente de trabalho"** (para abrir e compilar o projeto).

### 3.2 Abrir e compilar no Visual Studio 2022

1. Abrir o ficheiro **`TechRepair.sln`** (na raiz da entrega).
2. Se o Visual Studio perguntar sobre "restaurar pacotes NuGet", responder **Sim**.
   Em alternativa: menu *Gerir > Restaurar pacotes NuGet*.
3. Confirmar que o projeto **`TechRepair`** está definido como **projeto de arranque**
   (clique com o botão direito no projeto → *Definir como Projeto de Arranque*).
4. Compilar: **Ctrl + Shift + B** (ou *Compilar > Compilar Solução*).
5. Executar: **F5** (ou *Depurar > Iniciar Depuração*).

### 3.3 Compilar e executar pela linha de comandos

```powershell
# Restaurar as dependências
dotnet restore TechRepair.sln

# Compilar
dotnet build TechRepair.sln -c Release

# Executar a aplicação
dotnet run --project TechRepair\TechRepair.csproj

# Executar a suite de testes
dotnet run --project TechRepair.Testes\TechRepair.Testes.csproj
```

### 3.4 Onde fica a base de dados

Na primeira execução, a aplicação cria automaticamente o ficheiro
**`techrepair.db`** na pasta do executável:

```
TechRepair\bin\Debug\net10.0-windows\techrepair.db
```

Para usar outra localização (por exemplo, uma pasta partilhada da rede), defina a
variável de ambiente `TECHREPAIR_DB`:

```powershell
$env:TECHREPAIR_DB = "C:\Dados\TechRepair\techrepair.db"
dotnet run --project TechRepair\TechRepair.csproj
```

### 3.5 Publicação (executável autónomo)

```powershell
dotnet publish TechRepair\TechRepair.csproj -c Release -r win-x64 --self-contained true
```

O ficheiro `TechRepair.exe` e as dependências ficam em
`TechRepair\bin\Release\net10.0-windows\win-x64\publish\`.

---

## 4. Estrutura do projeto

```
gestao/vbeta2/
├── TechRepair.sln                  Solução com os 2 projetos da entrega
├── README.md                       Este documento
├── GUIA_UTILIZACAO.md              Guia de utilização passo a passo
├── DIAGRAMA_DER.md                 DER, modelo relacional e dicionário de dados
│
├── TechRepair/                     Aplicação Windows Forms  ← PROJETO PRINCIPAL
│   ├── TechRepair.csproj           Ficheiro de projeto
│   ├── Program.cs                  Ponto de entrada, tratamento global de erros
│   │
│   ├── Models/                     Classes de domínio (entidades)
│   │   ├── Cliente.cs
│   │   ├── Equipamento.cs
│   │   ├── Tecnico.cs
│   │   ├── Reparacao.cs
│   │   ├── Intervencao.cs
│   │   ├── EstadoReparacao.cs      Enumeração + textos oficiais dos estados
│   │   ├── TiposEquipamento.cs
│   │   ├── FiltroReparacao.cs      Filtros combináveis das consultas
│   │   └── IndicadoresPainel.cs    Indicadores e resumos do painel
│   │
│   ├── Database/                   Infra-estrutura de acesso ao SQLite
│   │   ├── DatabaseContext.cs      Fábrica de ligações (PRAGMA foreign_keys = ON)
│   │   ├── DbInitializer.cs        Criação automática da base de dados
│   │   ├── RepositorioBase.cs      CRUD parametrizado, transações e mapeamento
│   │   └── schema.sql              Script SQL de criação das tabelas
│   │
│   ├── Repositories/               Acesso a dados (padrão Repositório)
│   │   ├── IClienteRepository.cs        + ClienteRepository.cs
│   │   ├── IEquipamentoRepository.cs    + EquipamentoRepository.cs
│   │   ├── ITecnicoRepository.cs        + TecnicoRepository.cs
│   │   ├── IReparacaoRepository.cs      + ReparacaoRepository.cs
│   │   ├── IIntervencaoRepository.cs    + IntervencaoRepository.cs
│   │   ├── IDashboardRepository.cs      + DashboardRepository.cs
│   │   └── IRelatorioRepository.cs      + RelatorioRepository.cs
│   │
│   ├── Services/                   Regras de negócio
│   │   ├── ContextoAplicacao.cs    Composição (ligação BD ↔ repositórios ↔ serviços)
│   │   ├── ClienteService.cs
│   │   ├── EquipamentoService.cs
│   │   ├── TecnicoService.cs
│   │   ├── ReparacaoService.cs
│   │   ├── IntervencaoService.cs
│   │   ├── DashboardService.cs
│   │   ├── RelatorioService.cs
│   │   ├── DadosDemonstracaoService.cs
│   │   └── ResultadoOperacao.cs    Resultado padrão das operações
│   │
│   ├── Forms/
│   │   ├── MainForm.cs             Janela principal (menu lateral + barra superior)
│   │   ├── Paginas/                Uma página (UserControl) por módulo
│   │   │   ├── PaginaBase.cs
│   │   │   ├── PaginaPainel.cs
│   │   │   ├── PaginaClientes.cs
│   │   │   ├── PaginaEquipamentos.cs
│   │   │   ├── PaginaTecnicos.cs
│   │   │   ├── PaginaReparacoes.cs
│   │   │   ├── PaginaRelatorios.cs
│   │   │   └── PaginaBaseDados.cs
│   │   └── Dialogos/               Janelas de edição e consulta
│   │       ├── FormularioBase.cs
│   │       ├── FormularioCliente.cs
│   │       ├── FormularioEquipamento.cs
│   │       ├── FormularioTecnico.cs
│   │       ├── FormularioReparacao.cs
│   │       ├── FormularioIntervencao.cs
│   │       ├── AlterarEstadoForm.cs
│   │       ├── DetalheReparacaoForm.cs
│   │       ├── FichaClienteForm.cs
│   │       └── HistoricoEquipamentoForm.cs
│   │
│   ├── Controls/                   Controlos reutilizáveis com o tema visual
│   │   ├── BotaoTema.cs            Botão com ícone vetorial e estados de rato
│   │   ├── BotaoMenu.cs            Item de navegação do menu lateral
│   │   ├── Cartao.cs               Painel de cartão com moldura
│   │   ├── CartaoIndicador.cs      Cartão de indicador do painel inicial
│   │   ├── BarraPesquisa.cs
│   │   ├── ConstrutorUi.cs         Fábrica de controlos com o tema da aplicação
│   │   └── Icones.cs               Ícones desenhados em GDI+ (sem recursos externos)
│   │
│   └── Helpers/
│       ├── Formatacao.cs           Datas, euros e conversões
│       ├── Validadores.cs          Validações reutilizáveis
│       ├── Tema.cs                 Paleta de cores e tipografia
│       ├── Ui.cs                   Mensagens ao utilizador e tratamento de erros
│       └── CsvExporter.cs          Exportação CSV compatível com o Excel
│
└── TechRepair.Testes/              Suite de testes automatizados
    ├── TechRepair.Testes.csproj
    ├── Program.cs                  Executor da suite
    ├── QuadroTestes.cs             Micro-quadro de asserções
    ├── SuiteTestes.cs              28 casos de teste de negócio/base de dados
    └── SuiteTestesUI.cs            12 casos de teste de interface
```

> **Sobre a pasta `TechTechRepair/`**
>
> A pasta `TechTechRepair\` já existia nesta pasta antes do início do
> trabalho. É um **scaffold ASP.NET Core MVC** criado automaticamente pelo
> comando `dotnet new mvc -au Individual` (tem `Views/`, `wwwroot/bootstrap`,
> `Data/Migrations/` e tabelas do ASP.NET Identity) e **não tem qualquer
> relação** com o sistema de gestão de reparações pedido.
>
> Como o briefing exige **Windows Forms** (e a versão anterior deste projeto,
> em `..\vbeta\TechRepair\`, é também WinForms), a aplicação foi construída no
> projeto **`TechRepair\`**, ao lado dessa pasta. O `TechTechRepair\` **não foi
> alterado** e **não faz parte da entrega** — pode ser apagado sem qualquer
> efeito, ou ignorado. Para abrir o projeto correto no Visual Studio, abra
> **`TechRepair.sln`** (e não a pasta `TechTechRepair`).

**Volume de código entregue:** 82 ficheiros (`.cs` + `.sql`), 10 040 linhas,
distribuídos por 50 ficheiros na aplicação, 24 na suite de testes e 3 nos
ficheiros de esquema.

---

## 5. Arquitetura da aplicação

A aplicação segue uma arquitetura em **camadas**, com separação clara de
responsabilidades:

```
┌──────────────────────────────────────────────────────────────┐
│  INTERFACE GRÁFICA  (Forms + Controls)                       │
│  MainForm · Páginas (UserControl) · Diálogos                  │
└───────────────┬──────────────────────────────────────────────┘
                │ chama apenas métodos de serviço
┌───────────────▼──────────────────────────────────────────────┐
│  SERVIÇOS  (Services)  — regras de negócio e validações     │
│  ClienteService · EquipamentoService · TecnicoService ·       │
│  ReparacaoService · IntervencaoService · RelatorioService ·   │
│  DashboardService · DadosDemonstracaoService                  │
└───────────────┬──────────────────────────────────────────────┘
                │ usa interfaces de repositório
┌───────────────▼──────────────────────────────────────────────┐
│  REPOSITÓRIOS  (Repositories)  — acesso a dados (SQL)        │
│  Interfaces (IClienteRepository, …) + implementações         │
│  Herdam de RepositorioBase (SQL parametrizado + transações)  │
└───────────────┬──────────────────────────────────────────────┘
                │ Microsoft.Data.Sqlite
┌───────────────▼──────────────────────────────────────────────┐
│  BASE DE DADOS  SQLite — techrepair.db                        │
│  Clientes · Equipamentos · Tecnicos · Reparacoes · Intervencoes│
└──────────────────────────────────────────────────────────────┘
```

**Princípios aplicados**

* **Separação de responsabilidades** — nenhuma regra de negócio está nos
  formulários; nenhum formulário escreve SQL.
* **Injeção de dependências simples** — a classe `ContextoAplicacao` (em
  `Services/ContextoAplicacao.cs`) é o ponto único de composição que liga a base
  de dados aos repositórios e aos serviços, e é injetada nas páginas.
* **Herança de formulários** — `PaginaBase` centraliza a criação da barra de
  ferramentas; `FormularioBase` centraliza o cabeçalho e o rodapé dos diálogos.
* **Sem duplicação de código** — controlos, validações, formatação e cores são
  definidos uma única vez (`ConstrutorUi`, `Validadores`, `Formatacao`, `Tema`).
* **Consultas parametrizadas** — todos os valores enviados ao SQLite são
  parâmetros, nunca concatenação de texto (prevenção de SQL injection).

---

## 6. Modelo de dados

O diagrama Entidade-Relação, o modelo relacional e o dicionário de dados
completo estão em **[`DIAGRAMA_DER.md`](DIAGRAMA_DER.md)**.

Resumo das entidades e relações:

| Entidade | Chave primária | Relações |
|---|---|---|
| **Clientes** | `IdCliente` | 1:N Equipamentos |
| **Equipamentos** | `IdEquipamento` | N:1 Clientes · 1:N Reparacoes |
| **Tecnicos** | `IdTecnico` | 1:N Reparacoes |
| **Reparacoes** | `IdReparacao` | N:1 Equipamentos · N:1 Tecnicos · 1:N Intervencoes |
| **Intervencoes** | `IdIntervencao` | N:1 Reparacoes |

---

## 7. Funcionalidades implementadas

### 7.1 Painel inicial (Dashboard)

* Sete indicadores calculados **a partir dos dados reais** da base de dados:
  clientes, equipamentos, técnicos ativos, reparações em curso, reparações a
  aguardar peças, reparações concluídas e valor total registado.
* Tabela com as **8 reparações mais recentes**.
* Tabela com a **contagem de reparações por estado** (valor e quantidade).
* Botão para **inserir dados de demonstração** (idempotente).

### 7.2 Clientes

* Registo, edição, listagem e pesquisa por **nome, NIF, telefone, email ou morada**.
* **Ficha completa do cliente**: dados, lista de equipamentos e lista das
  reparações dos referidos equipamentos, com o valor total.
* Validação de campos obrigatórios, formato de email, telefone e NIF (dígito de
  controlo português).
* **Eliminação bloqueada** quando existem equipamentos ou reparações associados,
  com mensagem explicativa.

### 7.3 Equipamentos

* Registo com **seleção do cliente proprietário** através de lista.
* Tipo (lista fechada de 12 tipos), marca, modelo, número de série e descrição.
* Pesquisa por marca, modelo, número de série, tipo, descrição ou cliente;
  filtro adicional por cliente.
* **Histórico completo** de reparações do equipamento.
* Número de série **não duplicado**; equipamento **sem cliente válido é recusado**.

### 7.4 Técnicos

* Registo, edição, listagem e pesquisa por **nome ou especialidade**.
* Filtro por estado (todos / apenas ativos / apenas inativos).
* **Desativação**: o técnico deixa de aparecer nas novas atribuições, mas
  **permanece identificado no histórico** das reparações anteriores.
* Consulta das **reparações atribuídas** a cada técnico.
* Eliminação bloqueada quando existem reparações atribuídas (sugere desativação).

### 7.5 Reparações

* Abertura de nova ordem de reparação com **seleção do equipamento**; o
  **cliente é apresentado automaticamente**.
* Descrição da avaria comunicada, data de entrada, técnico responsável,
  diagnóstico, estado e observações.
* Os **5 estados obrigatórios** são apresentados numa **lista de seleção**
  (é impossível introduzir valores arbitrários):
  *A aguardar diagnóstico* · *Em reparação* · *A aguardar peças* · *Concluída* ·
  *Entregue ao cliente*.

  > **Como é gravado na base de dados.** O campo `Reparacoes.Estado` guarda
  > **sempre o texto oficial em português** (e não o nome interno do `enum` em
  > C#), para que o ficheiro SQLite possa ser lido e compreendido diretamente,
  > sem depender do código. A correspondência entre o `enum` e o texto é feita
  > pela classe `EstadoReparacaoHelper`
  > (`TechRepair/Models/EstadoReparacao.cs`), de forma tolerante a acentos,
  > maiúsculas e pontuação. A `constraint CHECK` da tabela impõe os cinco
  > valores válidos, como última linha de defesa.
* **Data de conclusão** registada de forma coerente: é criada ao entrar num
  estado final e é removida ao sair desse estado.
* **Total da reparação** calculado pela aplicação a partir das intervenções
  gravadas (nunca introduzido manualmente).
* Pesquisa e filtros combináveis: texto livre (cliente, equipamento, avaria ou
  **número da reparação** — aceita `12` ou `REP-0012`), estado, técnico, cliente
  e intervalo de datas.
* **Exportação para CSV** comparável com o Excel.

### 7.6 Intervenções técnicas

* Cada reparação pode ter **várias intervenções**.
* Data, descrição do trabalho, peças utilizadas, tempo de trabalho (horas),
  custo das peças, custo da mão de obra e observações.
* **Custo da intervenção = custo das peças + custo da mão de obra**.
* O **total da reparação é a soma das intervenções** e é **recalculado
  imediatamente** após cada alteração ou eliminação.
* Custo calculado em direto no formulário enquanto o utilizador escreve.
* Eliminação com confirmação prévia.
* Tempos e custos **negativos são recusados**.

### 7.7 Consultas e relatórios

* Listagem de todas as reparações com **combinação livre de filtros**.
* Contagem de reparações **por estado**, com o valor associado a cada estado.
* Valor total e número de reparações **por técnico** e **por cliente**.
* Valor total das reparações, com filtro opcional por intervalo de datas.
* **Exportação CSV** (separador `;`, UTF-8 com BOM, datas `dd/MM/yyyy` e valores
  em formato numérico português) — abre corretamente no Microsoft Excel.

### 7.8 Base de dados

* Localização, tamanho, tabelas e estatísticas do ficheiro SQLite.
* **Verificação de integridade**: `PRAGMA integrity_check` e
  `PRAGMA foreign_key_check`.
* Visualização do script SQL de criação do esquema.
* Inserção de **dados de demonstração** (idempotente — não duplica registos).

---

## 8. Validações e regras de negócio

| Regra | Onde é aplicada |
|---|---|
| Campos obrigatórios não podem estar vazios | `Validadores.Obrigatorio` + serviços |
| Formato de email válido | `Validadores.Email` (regex) |
| Telefone com 9 a 15 dígitos | `Validadores.Telefone` |
| NIF com 9 dígitos e dígito de controlo correto | `Validadores.Nif` |
| Custos e tempos de trabalho não negativos | `Validadores.ValorNaoNegativo`, `Validadores.HorasNaoNegativas` |
| Datas válidas e não futuras (quando aplicável) | `Validadores.DataValida` |
| Data de conclusão nunca anterior à data de entrada | `Validadores.DataPosterior` |
| Relação com registo inexistente é recusada | `ClienteService`, `EquipamentoService`, `ReparacaoService`, `IntervencaoService` |
| Número de série duplicado é recusado | `EquipamentoService.NumeroSerieEmUso` |
| Técnico desativado não recebe novas atribuições | `ReparacaoService.Guardar` / `AtribuirTecnico` |
| Eliminação com histórico bloqueada e explicada | `ClienteService`, `EquipamentoService`, `TecnicoService` |
| Confirmação antes de operações destrutivas | `Ui.Confirmar` (clientes, equipamentos, reparações, intervenções, técnicos) |
| Erros inesperados não terminam a aplicação | `Program.Main` + `Application.ThreadException` + `AppDomain.UnhandledException` |
| Sem blocos `catch` vazios | Todo o código (o rollback engole a exceção original, que é relançada) |

**Integridade da base de dados**

* `PRAGMA foreign_keys = ON` em **todas** as ligações (`DatabaseContext.OpenConnection`).
* `ON DELETE RESTRICT` em Clientes, Equipamentos, Técnicos e Reparacoes —
  a base de dados recusa, por si própria, a eliminação de registos com histórico.
* `ON DELETE CASCADE` em Intervencoes — as intervenções são removidas na mesma
  transação que elimina a reparação.
* `CHECK` de valores não negativos nos custos e tempos de trabalho.
* `CHECK` na lista de estados válidos da reparação.
* Transações (`EmTransacao`) nas operações que alteram várias tabelas.

---

## 9. Testes efetuados e resultados

A suite de testes está implementada no projeto **`TechRepair.Testes`** e corre
contra uma **base de dados SQLite real** (criada em pasta temporária para cada
caso de teste).

**Comando de execução:**

```powershell
dotnet run --project TechRepair.Testes\TechRepair.Testes.csproj
```

**Resultado obtido na última execução:**

```
Casos de teste: 40   Assercoes: 201   Falhas: 0   Tempo: 7978 ms
RESULTADO: Todos os testes passaram.
```

### 9.1 Testes de negócio e base de dados (28 casos)

| # | Caso de teste | Resultado |
|---|---|---|
| 01 | Cria a base de dados e todas as tabelas automaticamente | OK |
| 02 | Cria um cliente e confirma a persistência | OK |
| 03 | Edita os dados de um cliente | OK |
| 04 | Pesquisa clientes por nome, NIF, telefone e email | OK |
| 05 | Cria um equipamento associado a um cliente válido | OK |
| 06 | Recusa equipamento sem cliente ou com número de série duplicado | OK |
| 07 | Cria um técnico e consulta a lista | OK |
| 08 | Desativa um técnico: some das atribuições novas mas fica no histórico | OK |
| 09 | Abre uma reparação e mostra automaticamente o cliente do equipamento | OK |
| 10 | Atribui um técnico a uma reparação | OK |
| 11 | Regista várias intervenções numa reparação | OK |
| 12 | Calcula corretamente o custo de cada intervenção e o total da reparação | OK |
| 13 | Atualiza o total da reparação após editar e eliminar intervenções | OK |
| 14 | Altera o estado da reparação e regista a data de conclusão | OK |
| 15 | Limpa a data de conclusão quando a reparação deixa de estar concluída | OK |
| 16 | Regista a passagem para «Entregue ao cliente» | OK |
| 17 | Pesquisa reparações por cliente, estado e técnico, combinando filtros | OK |
| 18 | Consulta o histórico de reparações de um equipamento | OK |
| 19 | Mantém os dados após fechar e reabrir a base de dados | OK |
| 20 | Rejeita campos vazios e valores inválidos nos formulários | OK |
| 21 | Impede referências a registos inexistentes (integridade referencial) | OK |
| 22 | Impede a eliminação silenciosa de registos com histórico | OK |
| 23 | Remove em cascata as intervenções ao eliminar a reparação (transação) | OK |
| 24 | Calcula a contagem de reparações por estado e o valor total | OK |
| 25 | Exporta os resultados para CSV compatível com o Excel | OK |
| 26 | Insere os dados de demonstração sem duplicar na segunda execução | OK |
| 27 | Calcula os indicadores do painel a partir dos dados reais | OK |
| 28 | Grava e lê todos os campos de um cliente sem perda de dados | OK |

### 9.2 Testes de interface (12 casos)

| # | Caso de teste | Resultado |
|---|---|---|
| UI-01 | A janela principal abre e apresenta todas as páginas | OK |
| UI-02 | O painel inicial calcula e apresenta os indicadores | OK |
| UI-03 | A página de clientes apresenta a lista de clientes | OK |
| UI-04 | A página de equipamentos apresenta a lista de equipamentos | OK |
| UI-05 | A página de técnicos apresenta a lista de técnicos | OK |
| UI-06 | A página de reparações apresenta a lista de reparações | OK |
| UI-07 | A página de relatórios apresenta os resumos | OK |
| UI-08 | A página da base de dados apresenta as informações do ficheiro | OK |
| UI-09 | A ficha do cliente abre com equipamentos e reparações | OK |
| UI-10 | O detalhe da reparação abre com as intervenções e o total | OK |
| UI-11 | Todos os formulários de edição abrem com os dados carregados | OK |
| UI-12 | O layout principal tem menu lateral, barra superior e painel de conteúdo | OK |

### 9.3 Testes manuais realizados

* Arranque da aplicação a partir do executável: a base de dados é criada
  automaticamente e a janela principal abre **sem qualquer caixa de erro**.
* Navegação por todas as páginas do menu lateral.
* Inserção de dados de demonstração e verificação de que não são duplicados numa
  segunda execução.
* Exportação de um relatório em CSV e abertura do ficheiro no Excel.
* Fechar e reabrir a aplicação: os dados permanecem.

---

## 10. Guia rápido de utilização

O guia completo, com descrição de cada campo e de cada botão, está em
**[`GUIA_UTILIZACAO.md`](GUIA_UTILIZACAO.md)**.

Resumo do fluxo de trabalho típico:

1. **Clientes** → *Novo cliente* → guardar.
2. **Equipamentos** → *Novo equipamento* → escolher o cliente, marca, tipo…
3. **Reparações** → *Nova reparação* → escolher o equipamento (o cliente aparece
   automaticamente) → descrever a avaria → atribuir o técnico → *Guardar*.
4. Clicar duas vezes na reparação (ou no botão *Intervenções*) →
   *Nova intervenção* → descrever o trabalho, peças, horas e custos.
   O **total da reparação é atualizado de imediato**.
5. *Alterar estado* → escolher *Concluída* (a data de conclusão é registada
   automaticamente) e depois *Entregue ao cliente*.
6. **Relatórios** → combinar filtros → *Exportar CSV*.

---

## 11. Dicas para a apresentação

* **Comece pela página «Base de dados»** e clique em *Inserir dados de
  demonstração*: enche a aplicação com 3 clientes, 4 equipamentos, 3 técnicos,
  4 reparações e 4 intervenção, com valores em euros. A operação é idempotente,
  por isso pode ser repetida em frente dos avaliadores sem duplicar nada.
* **Na página «Base de dados»** o botão *Verificar integridade* executa
  `integrity_check` e `foreign_key_check` — demonstra a robustez da base de dados.
* **Mostre o cálculo dos custos**: abra uma reparação, registe uma intervenção com
  peças e mão de obra e veja o total a mudar imediatamente.
* **Mostre as validações**: tente guardar um cliente sem nome ou com email
  inválido, e tente eliminar um cliente que tem equipamentos associados.
* **Mostre a exportação CSV** e abra o ficheiro no Excel.
* **Desative um técnico** e mostre que deixa de aparecer nas novas atribuições
  mas continua identificado no histórico das reparações anteriores.

---

*Documento elaborado para a prova prática de desenvolvimento de software.
Versão 1.0.0 — todas as funcionalidades descritas neste documento estão
implementadas e verificadas pelos testes automatizados da pasta `TechRepair.Testes`.*
