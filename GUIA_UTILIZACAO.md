# Guia de Utilização — TechRepair

Guia prático das Funcionalidades do sistema de gestão de reparações **TechRepair**.
Siga-o na ordem indicada para tirar o máximo partido da aplicação.

> **Antes de começar:** a aplicação cria automaticamente a base de dados
> `techrepair.db` na primeira execução. Se a base de dados ainda estiver vazia,
> vá a **Base de dados → Inserir dados de demonstração** (ou ao botão
> *Inserir dados de demonstração* no Painel inicial) para ter dados com que
> trabalhar. A operação é **idempotente**: pode repeti-la sem duplicar nada.

---

## Índice

1. [Primeiros passos](#1-primeiros-passos)
2. [A janela principal](#2-a-janela-principal)
3. [Painel inicial](#3-painel-inicial)
4. [Clientes](#4-clientes)
5. [Equipamentos](#5-equipamentos)
6. [Técnicos](#6-técnicos)
7. [Reparações](#7-reparações)
8. [Intervenções técnicas](#8-intervenções-técnicas)
9. [Consultas e relatórios](#9-consultas-e-relatórios)
10. [Base de dados](#10-base-de-dados)
11. [Mensagens e erros](#11-mensagens-e-erros)
12. [Dúvidas frequentes](#12-dúvidas-frequentes)

---

## 1. Primeiros passos

### 1.1 Executar a aplicação

1. Abra o `TechRepair.sln` no Visual Studio 2022.
2. Restaure os pacotes NuGet (*Gerir → Restaurar pacotes NuGet*).
3. Defina `TechRepair` como **projeto de arranque**.
4. Prima **F5**.

### 1.2 Onde ficam os dados

O ficheiro `techrepair.db` é criado na mesma pasta do executável:

```
TechRepair\bin\Debug\net10.0-windows\techrepair.db
```

É um ficheiro SQLite normal: pode copiá-lo para fazer cópias de segurança, ou
apagá-lo para recomeçar de zero (a aplicação criará um novo na próxima
execução).

### 1.3 Backups recomendados

| Ação | Ficheiro a copiar |
|---|---|
| Cópia de segurança dos dados | `techrepair.db` |
| Cópia de segurança do código | toda a pasta `vbeta2` |

---

## 2. A janela principal

```
┌──────────────┬──────────────────────────────────────────────────┐
│  TECHREPAIR  │  Topo: título da página + barra de ações        │
│              │──────────────────────────────────────────────────│
│  ▸ Painel    │                                                  │
│  ▸ Clientes  │            Área de conteúdo da página            │
│  ▸ Equipam.  │                                                  │
│  ▸ Técnicos  │                                                  │
│  ▸ Reparaç.  │                                                  │
│  ▸ Relatórios│                                                  │
│  ▸ Base BD   │                                                  │
│              │──────────────────────────────────────────────────│
│  (rodapé)    │  Barra de estado                                │
└──────────────┴──────────────────────────────────────────────────┘
```

* **Menu lateral esquerdo** — clique num item para abrir a respetiva página. O
  item ativo fica destacado.
* **Barra superior** — mostra o nome da página e contém os botões de ação
  dessa página (por exemplo *Novo cliente*, *Atualizar*, *Exportar CSV*).
* **Área de conteúdo** — a página ativa.
* **Barra de estado** — mensagem da última operação executada.

---

## 3. Painel inicial

Vista geral do negócio, calculada **a partir dos dados reais** da base de dados.

### 3.1 Indicadores (cartões no topo)

| Cartão | O que mostra |
|---|---|
| **Clientes** | Número total de clientes registados |
| **Equipamentos** | Número total de equipamentos registados |
| **Técnicos ativos** | Número de técnicos com estado *Ativo* |
| **Reparações em curso** | Reparações em *A aguardar diagnóstico*, *Em reparação* ou *A aguardar peças* |
| **Reparações com peças pendentes** | Reparações em *A aguardar peças* |
| **Reparações concluídas** | Reparações em *Concluída* ou *Entregue ao cliente* |
| **Valor total registado** | Soma dos custos de todas as intervenções |

### 3.2 Tabelas

* **Reparações mais recentes** — as 8 últimas ordens abertas, com número,
  cliente, equipamento, estado, data de entrada e valor.
* **Reparações por estado** — contagem e valor acumulado de cada estado.

### 3.3 Botão «Inserir dados de demonstração»

Cria 3 clientes, 4 equipamentos, 3 técnicos, 4 reparações e 4 intervenções, com
valores em euros. É **idempotente**: premir o botão outra vez não duplica nada
(mantém a base de dados como estava).

---

## 4. Clientes

### 4.1 Registar um cliente

1. Menu **Clientes**.
2. Barra superior → **Novo cliente**.
3. Preencher:

| Campo | Obrigatório | Regras |
|---|---|---|
| **Nome** | Sim | Não pode ficar vazio |
| **NIF** | Não | 9 dígitos; o dígito de controlo é validado |
| **Telefone** | Não | 9 a 15 dígitos |
| **Email** | Não | Formato válido (ex.: `nome@empresa.pt`) |
| **Morada** | Não | Texto livre |

4. **Guardar**. A janela fecha e a lista é atualizada.
5. **Cancelar** fecha sem guardar.

### 4.2 Editar / eliminar

* Selecionar a linha → **Editar** (ou duplo clique na linha).
* **Eliminar** exige **confirmação** e apresenta o número de equipamentos e de
  reparações associados.

### 4.3 Eliminar um cliente com histórico

A eliminação é **bloqueada** e a aplicação explica porquê:

> *Não é possível eliminar o cliente "…" porque existem 2 equipamento(s) e 1
> reparação(s) associados. Elimine ou reatribua esses registos primeiro.*

Isto mantém a integridade referencial da base de dados.

### 4.4 Consultar a ficha do cliente

Selecionar a linha → **Ver ficha**. Abre uma janela com:

* **Cabeçalho** — nome, NIF, telefone, email, morada e data de registo.
* **Equipamentos do cliente** — marca, modelo, tipo, número de série.
* **Reparações dos equipamentos** — número, equipamento, avaria, estado, datas e
  valor.
* **Total** — valor acumulado das reparações do cliente.

### 4.5 Pesquisar

A barra de pesquisa filtra a lista enquanto se escreve, procurando em: **nome,
NIF, telefone, email e morada**.

---

## 5. Equipamentos

### 5.1 Registar um equipamento

1. Menu **Equipamentos** → **Novo equipamento**.
2. Preencher:

| Campo | Obrigatório | Regras |
|---|---|---|
| **Cliente proprietário** | Sim | Obrigatório escolher um cliente da lista |
| **Tipo de equipamento** | Sim | Lista fechada: Computador portátil, Computador de secretária, Servidor, Impressora, Scanner, Monitor, Tablet, Telemóvel, Consola de jogos, Equipamento de rede, Periférico, Outro |
| **Marca** | Sim | Texto livre |
| **Modelo** | Não | Texto livre |
| **Número de série** | Não | **Não pode estar duplicado** |
| **Descrição** | Não | Texto livre |

3. **Guardar**.

### 5.2 Editar / eliminar

* **Editar** abre o formulário com os dados carregados.
* **Eliminar** pede confirmação. É bloqueado se o equipamento tiver reparações
  associadas.

### 5.3 Histórico do equipamento

Selecionar a linha → **Histórico**. Abre uma janela com todas as reparações do
equipamento: número, data de entrada, avaria, técnico, estado, data de conclusão
e total.

### 5.4 Pesquisar e filtrar

* A barra de pesquisa procura em **marca, modelo, número de série, tipo,
  descrição e nome do cliente**.
* O filtro **Todos os clientes** restringe a listagem a um só cliente.

---

## 6. Técnicos

### 6.1 Registar um técnico

1. Menu **Técnicos** → **Novo técnico**.
2. Preencher:

| Campo | Obrigatório | Regras |
|---|---|---|
| **Nome do técnico** | Sim | Não pode ficar vazio |
| **Especialidade** | Não | Texto livre (ex.: *Hardware*, *Redes*, *Software*) |
| **Telefone** | Não | 9 a 15 dígitos |
| **Email** | Não | Formato válido |
| **Estado** | Sim | *Ativo* ou *Inativo* |

3. **Guardar**.

### 6.2 Consultar as reparações atribuídas

Selecionar a linha → **Ver reparações**. Mostra todas as ordens atribuídas ao
técnico, com estado, datas e valor.

### 6.3 Desativar um técnico (recomendado em vez de eliminar)

Selecionar a linha → **Desativar técnico**.

* O técnico **deixa de aparecer** nas listas de atribuição de novas reparações.
* **Continua visível** em todo o histórico das reparações que já lhe foram
  atribuídas — o nome fica associado à ordem, como deve ser.
* Na listagem, o estado passa a *Inativo* e a linha fica assinalada.

> **Porquê desativar em vez de eliminar?** A eliminação é bloqueada para técnicos
> com reparações atribuídas (o histórico deixaria de ser fiável). A desativação
> resolve o mesmo problema — o técnico deixa de estar operacional — sem perder
> a informação do passado.

### 6.4 Filtros

* **Todos os estados** / **Apenas ativos** / **Apenas inativos**.
* Pesquisa por **nome** ou **especialidade**.

---

## 7. Reparações

### 7.1 Abrir uma nova ordem de reparação

1. Menu **Reparações** → **Nova reparação**.
2. Preencher:

| Campo | Obrigatório | Regras |
|---|---|---|
| **Equipamento a reparar** | Sim | Escolher da lista de equipamentos registados |
| **Cliente** | Automático | Preenchido pela aplicação a partir do equipamento (não editável) |
| **Data de entrada** | Sim | Por omissão, a data de hoje |
| **Técnico responsável** | Não | Lista de **técnicos ativos**; *Por atribuir* se nenhum |
| **Descrição da avaria** | Sim | O que o cliente comunhou |
| **Diagnóstico** | Não | Diagnóstico técnico |
| **Estado** | Sim | Lista fechada de 5 valores (ver abaixo) |
| **Observações** | Não | Notas internas |

3. **Guardar**.

### 7.2 Os cinco estados

| Estado | Significado |
|---|---|
| **AguardarDiagnostico** (*A aguardar diagnóstico*) | Ordem aberta, por diagnosticar |
| **EmReparacao** (*Em reparação*) | Trabalho técnico em curso |
| **AguardarPecas** (*A aguardar peças*) | Bloqueada à espera de componentes |
| **Concluida** (*Concluída*) | Trabalho terminado |
| **Entregue** (*Entregue ao cliente*) | Equipamento devolvido |

O estado é **sempre escolhido de uma lista** — é impossível escrever um valor
arbitrário ou inválido.

### 7.3 Data de conclusão

* É **criada automaticamente** (com a data atual) quando a reparação passa a
  *Concluída* ou *Entregue ao cliente*.
* É **removida automaticamente** se a reparação voltar a um estado não final.
* A aplicação impede uma data de conclusão **anterior à data de entrada**.

### 7.4 Alterar o estado

Selecionar a linha → **Alterar estado**. Abre uma janela com:

* o estado atual;
* uma **lista de seleção** com o novo estado;
* a **data de conclusão** (quando aplicável);
* a **data prevista de entrega**;
* **observações** da alteração.

**Aplicar** grava e atualiza a lista. **Cancelar** fecha sem alterar.

### 7.5 Filtros e pesquisa

Barra de pesquisa e filtros combináveis:

| Filtro | Valores |
|---|---|
| Pesquisa textual | Cliente, equipamento, avaria ou **número da reparação** (`12` ou `REP-0012`) |
| **Estado** | Todos os estados + os 5 estados |
| **Técnico** | Todos os técnicos + cada técnico |
| **Cliente** | Todos os clientes + cada cliente |
| **Data de** / **Data até** | Intervalo de datas de entrada |

Os filtros aplicam-se **em conjunto** (condição E). Para limpar tudo, use o
botão **Limpar filtros** (disponível na página de relatórios).

### 7.6 Exportar CSV

**Exportar CSV** grava a listagem filtrada num ficheiro `.csv` (separador `;`,
UTF-8 com BOM) que abre corretamente no Microsoft Excel. O ficheiro é gravado numa pasta à sua escolha;
o nome sugerido inclui a data.

### 7.7 Eliminar uma reparação

**Eliminar** pede confirmação. Ao eliminar, as **intervenções** associadas são
removidas na mesma transação — a base de dados nunca fica com órfãos.

---

## 8. Intervenções técnicas

As intervenções registam **o trabalho efetivamente realizado** numa reparação.

### 8.1 Abrir a janela de intervenções

Na página **Reparações**, selecionar a linha → **Intervenções** (ou duplo
clique na linha). Abre a janela **Detalhe da reparação**, com:

* o cabeçalho (número, cliente, equipamento, estado, datas);
* a **tabela de intervenções**;
* o **custo total** da reparação, sempre visível;
* os botões **Nova intervenção**, **Editar intervenção**, **Eliminar intervenção**,
  **Alterar estado** e **Eliminar reparação**.

### 8.2 Registar uma intervenção

**Nova intervenção** abre o formulário:

| Campo | Obrigatório | Regras |
|---|---|---|
| **Data da intervenção** | Sim | Por omissão, hoje |
| **Descrição do trabalho** | Sim | O que foi feito |
| **Peças utilizadas** | Não | Lista ou descrição das peças |
| **Tempo de trabalho** | Não | Horas (decimal, **nunca negativo**) |
| **Custo das peças** | Não | Em euros, **nunca negativo** |
| **Custo da mão de obra** | Não | Em euros, **nunca negativo** |
| **Observações** | Não | Notas |

### 8.3 Cálculo dos custos

```
Custo da intervenção = Custo das peças + Custo da mão de obra
Custo total da reparação = Σ (todas as intervenções)
```

* O formulário mostra o **custo da intervenção calculado em direto**, à medida
  que se escreve.
* O **total da reparação é recalculado imediatamente** pela aplicação depois
  de cada intervenção guardada, alterada ou eliminada.
* O total **nunca é introduzido manualmente** — é sempre resultado do cálculo.

### 8.4 Alterar e eliminar

* **Editar intervenção** abre o formulário com os dados carregados; o total
  é recalculado.
* **Eliminar intervenção** pede confirmação e recalcula o total.

---

## 9. Consultas e relatórios

### 9.1 Consultas de reparações

Repete os mesmos filtros da página de Reparações (texto, estado, técnico,
cliente e intervalo de datas) e apresenta o resultado com o **valor total** da
consulta. Inclui os botões **Exportar CSV** e **Limpar filtros**.

### 9.2 Resumos e totais

| Tabela | O que apresenta |
|---|---|
| **Reparações por estado** | Quantidade e valor de cada estado |
| **Valores por técnico** | Número de reparações e valor acumulado de cada técnico |
| **Valores por cliente** | Número de reparações e valor acumulado de cada cliente |

### 9.3 Exportar CSV

Gera um ficheiro com os resultados da consulta. Formato:

* separador `;` (padrão do Excel em português);
* codificação **UTF-8 com BOM** (os acentos aparecem corretamente);
* datas em **dd/MM/yyyy**;
* valores numéricos no formato português (vírgula decimal).

---

## 10. Base de dados

Página informativa e de manutenção.

### 10.1 Informações da base de dados

Mostra o **caminho do ficheiro**, o **tamanho**, o **número de tabelas**, o
**número total de registos** por tabela e as **datas de criação/modificação**.

### 10.2 Estrutura das tabelas (schema.sql)

Mostra o **script SQL completo** de criação do esquema, tal como é executado
pela aplicação. É a mesma cópia do ficheiro
`TechRepair\Database\schema.sql`.

### 10.3 Verificar integridade

Executa duas verificações do SQLite:

* `PRAGMA integrity_check` — verifica a integridade física do ficheiro;
* `PRAGMA foreign_key_check` — verifica se existem chaves estrangeiras inválidas.

O resultado é apresentado no rodapé da página, com a indicação *OK* ou a
descrição do problema encontrado.

### 10.4 Inserir dados de demonstração

Cria o conjunto de dados de demonstração descrito no **Painel inicial**.
Idempotente — pode ser executado com segurança várias vezes.

---

## 11. Mensagens e erros

### 11.1 Validações do formulário

Os erros são mostrados **no topo do formulário**, com o campo respetivo
assinalado a vermelho:

* *O campo Nome é obrigatório.*
* *O email introduzido não é válido.*
* *O telefone deve ter entre 9 e 15 dígitos.*
* *O NIF deve ter 9 dígitos.*
* *O dígito de controlo do NIF não é válido.*
* *O custo das peças não pode ser negativo.*
* *A data de conclusão não pode ser anterior à data de entrada.*
* *Já existe um equipamento com o número de série indicado.*
* *O cliente selecionado não existe.*
* *O técnico selecionado está desativado.*

### 11.2 Exceções inesperadas

Se ocorrer um erro não previsto, a aplicação **não fecha**. Aparece uma
caixa de diálogo com a descrição do erro e a aplicação continua a funcionar.

---

## 12. Dúvidas frequentes

**P. A base de dados é criada automaticamente?**
Sim. Na primeira execução é criado o ficheiro `techrepair.db` com todas as
tabelas, índices e restrições.

**P. Como recomeço com a base de dados vazia?**
Feche a aplicação e apague o ficheiro `techrepair.db`. Na próxima execução será
criada uma base de dados nova.

**P. Posso guardar a base de dados noutro sítio?**
Sim. Defina a variável de ambiente `TECHREPAIR_DB` com o caminho completo do
ficheiro pretendido.

**P. Porquê não posso eliminar um cliente/equipamento/técnico?**
Porque existem registos dependentes (equipamentos, reparações ou
intervenções). A eliminação seria feita sem respeitar a integridade da base de
dados. No caso do técnico, use **Desativar técnico** — é a operação correta.

**P. Um técnico desativado continua a aparecer no histórico?**
Sim, e é isso que se pretende: a ordem de reparação tem de continuar associada
ao técnico que a executou.

**P. Como se altera o valor total de uma reparação?**
O total é sempre a soma das intervenções. Para o alterar, edite, acrescente ou
elimine uma intervenção — o total é recalculado de imediato.

**P. A data de conclusão pode ser alterada manualmente?**
Sim, no formulário de *Alterar estado*. Mas nunca pode ser anterior à data de
entrada, e é preenchida automaticamente ao entrar num estado final.

**P. O que acontece se fechar a aplicação a meio de uma edição?**
O formulário é fechado sem guardar. Nada é escrito na base de dados até premir
**Guardar**.

**P. O ficheiro CSV abre no Excel sem problemas?**
Sim. O ficheiro é gravado em UTF-8 com BOM e com `;` como separador, que é o
padrão do Excel em português. Se ainda assim o Windows tentar abrir com outro
programa, escolha *Excel* na lista de programas.

**P. A aplicação funciona noutro sistema operativo?**
Não. É uma aplicação Windows Forms: requer Windows. O código, no entanto, é
portável — a base de dados SQLite funciona em qualquer sistema operativo e
a camada de dados (Modelos, Repositórios, Serviços) não tem dependências do
Windows.

---

*TechRepair — Sistema de Gestão de Reparações. Versão 1.0.0.*
