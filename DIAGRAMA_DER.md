# Modelo de Dados — TechRepair

Documento técnico com o **Diagrama Entidade-Relação (DER)**, o **modelo
relacional**, o **dicionário de dados** e as **regras de integridade** da base
de dados `techrepair.db` (SQLite).

---

## Índice

1. [Diagrama Entidade-Relação](#1-diagrama-entidade-relação)
2. [Modelo relacional](#2-modelo-relacional)
3. [Dicionário de dados](#3-dicionário-de-dados)
4. [Catálogo de estados da reparação](#4-catálogo-de-estados-da-reparação)
5. [Regras de integridade referencial](#5-regras-de-integridade-referencial)
6. [Índices](#6-índices)
7. [Consultas de referência](#7-consultas-de-referência)
8. [Script SQL completo](#8-script-sql-completo)

---

## 1. Diagrama Entidade-Relação

```mermaid
erDiagram
    CLIENTES ||--o{ EQUIPAMENTOS : "possui"
    EQUIPAMENTOS ||--o{ REPARACOES : "é objeto de"
    TECNICOS ||--o{ REPARACOES : "executa"
    REPARACOES ||--o{ INTERVENCOES : "regista"

    CLIENTES {
        INTEGER IdCliente PK "Chave primária, auto-incrementada"
        TEXT    Nome        "Nome completo — obrigatório"
        TEXT    NIF         "Número de identificação fiscal — opcional; validado quando preenchido"
        TEXT    Telefone    "9 a 15 dígitos"
        TEXT    Email       "Formato validado"
        TEXT    Morada      "Morada completa"
        TEXT    DataRegisto "Data/hora de criação (auto)"
    }

    EQUIPAMENTOS {
        INTEGER IdEquipamento PK "Chave primária, auto-incrementada"
        INTEGER IdCliente     FK "→ Clientes.IdCliente"
        TEXT    TipoEquipamento "Lista fechada de 12 tipos"
        TEXT    Marca         "Obrigatório"
        TEXT    Modelo        "Opcional"
        TEXT    NumeroSerie   "Opcional — não pode duplicar"
        TEXT    Descricao     "Opcional"
        TEXT    DataRegisto   "Data/hora de criação (auto)"
    }

    TECNICOS {
        INTEGER IdTecnico   PK "Chave primária, auto-incrementada"
        TEXT    Nome        "Obrigatório"
        TEXT    Telefone    "9 a 15 dígitos"
        TEXT    Email       "Formato validado"
        TEXT    Especialidade "ex.: Hardware, Redes"
        INTEGER Ativo       "1 = ativo, 0 = desativado"
    }

    REPARACOES {
        INTEGER IdReparacao   PK "Chave primária, auto-incrementada"
        INTEGER IdEquipamento FK "→ Equipamentos.IdEquipamento"
        INTEGER IdTecnico     FK "→ Tecnicos.IdTecnico (opcional)"
        TEXT    DataEntrada   "Obrigatório"
        TEXT    DataConclusao "Preenchida nos estados finais"
        TEXT    DescricaoAvaria "Avaria comunicada — obrigatório"
        TEXT    Diagnostico   "Diagnóstico técnico"
        TEXT    Estado        "CHECK: um dos 5 estados oficiais"
        TEXT    Observacoes   "Notas internas"
    }

    INTERVENCOES {
        INTEGER IdIntervencao     PK "Chave primária, auto-incrementada"
        INTEGER IdReparacao       FK "→ Reparacoes.IdReparacao"
        TEXT    DataIntervencao   "Obrigatório"
        TEXT    DescricaoTrabalho "Obrigatório"
        TEXT    PecasUtilizadas   "Peças empregues"
        REAL    TempoTrabalhoHoras "CHECK >= 0"
        REAL    CustoPecas         "CHECK >= 0"
        REAL    CustoMaoObra       "CHECK >= 0"
        TEXT    Observacoes        "Notas"
    }
```

### Cartão de cardinalidades

| Relação | Cardinalidade | Significado |
|---|---|---|
| Cliente → Equipamento | **1 : N** | Um cliente tem vários equipamentos; cada equipamento pertence a um único cliente. |
| Equipamento → Reparação | **1 : N** | Um equipamento pode ter várias reparações ao longo do tempo; cada reparação diz respeito a um único equipamento. |
| Técnico → Reparação | **1 : N (opcional)** | Um técnico executa várias reparações; uma reparação pode não ter técnico atribuído (`IdTecnico = NULL`). |
| Reparação → Intervenção | **1 : N** | Uma reparação tem zero ou mais intervenções; cada intervenção pertence a uma única reparação. |

> **Nomes sem acentos nos atributos:** por convenção de diagramas DER, os
> identificadores e nomes de relações aparecem sem acentos; os textos
> descritivos é que são apresentados na forma correta.

---

## 2. Modelo relacional

```
Clientes ( IdCliente PK, Nome, NIF, Telefone, Email, Morada, DataRegisto )
        │
        │ 1 : N   (IdCliente, ON DELETE RESTRICT)
        ▼
Equipamentos ( IdEquipamento PK, IdCliente FK, TipoEquipamento, Marca, Modelo,
               NumeroSerie, Descricao, DataRegisto )
        │
        │ 1 : N   (IdEquipamento, ON DELETE RESTRICT)
        ▼
Reparacoes ( IdReparacao PK, IdEquipamento FK, IdTecnico FK, DataEntrada,
             DataConclusao, DescricaoAvaria, Diagnostico, Estado, Observacoes )
        │                                        ▲
        │ 1 : N                        IdTecnico FK│  N : 1
        │  (IdReparacao, ON DELETE CASCADE)      │
        ▼                                        │
Intervencoes ( IdIntervencao PK, IdReparacao FK, DataIntervencao,
               DescricaoTrabalho, PecasUtilizadas, TempoTrabalhoHoras,
               CustoPecas, CustoMaoObra, Observacoes )
        │
        │  N : 1
        ▼
Tecnicos ( IdTecnico PK, Nome, Telefone, Email, Especialidade, Ativo )
```

### Convenções

* **Chave primária**: `INTEGER PRIMARY KEY AUTOINCREMENT` em todas as tabelas.
* **Chaves estrangeiras**: com `ON DELETE RESTRICT` (Clientes, Equipamentos,
  Técnicos, Reparacoes) ou `ON DELETE CASCADE` (Intervencoes).
* `ON UPDATE CASCADE` em todas as chaves estrangeiras.
* **Datas**: armazenadas como `TEXT` no formato ISO `yyyy-MM-dd HH:mm:ss`
  (permite ordenação cronológica correta em SQL).
* **Booleanos**: `INTEGER` com `CHECK (... IN (0, 1))`.
* **Dinheiro**: `REAL` (o valor é apresentado arredondado a 2 casas).

---

## 3. Dicionário de dados

### 3.1 Tabela `Clientes`

| Campo | Tipo | Nul? | Default | Descrição |
|---|---|---|---|---|
| `IdCliente` | INTEGER | Não | AUTOINCREMENT | Identificador único do cliente. |
| `Nome` | TEXT | **Não** | — | Nome completo do cliente. |
| `NIF` | TEXT | Sim | NULL | Número de identificação fiscal (9 dígitos, dígito de controlo validado). |
| `Telefone` | TEXT | Sim | NULL | Contacto telefónico (9 a 15 dígitos). |
| `Email` | TEXT | Sim | NULL | Endereço de correio eletrónico (formato validado). |
| `Morada` | TEXT | Sim | NULL | Morada completa. |
| `DataRegisto` | TEXT | **Não** | `datetime('now','localtime')` | Data e hora de criação do registo. |

### 3.2 Tabela `Equipamentos`

| Campo | Tipo | Nul? | Default | Descrição |
|---|---|---|---|---|
| `IdEquipamento` | INTEGER | **Não** | AUTOINCREMENT | Identificador único do equipamento. |
| `IdCliente` | INTEGER | **Não** | — | **FK** → `Clientes.IdCliente`. Cliente proprietário. |
| `TipoEquipamento` | TEXT | **Não** | — | Lista fechada: *Computador portátil, Computador de secretária, Servidor, Impressora, Scanner, Monitor, Tablet, Telemóvel, Consola de jogos, Equipamento de rede, Periférico, Outro*. |
| `Marca` | TEXT | **Não** | — | Marca do fabricante. |
| `Modelo` | TEXT | Sim | NULL | Modelo comercial. |
| `NumeroSerie` | TEXT | Sim | NULL | Número de série (não pode estar duplicado). |
| `Descricao` | TEXT | Sim | NULL | Descrição ou tipo específico do equipamento. |
| `DataRegisto` | TEXT | **Não** | `datetime('now','localtime')` | Data e hora de criação do registo. |

### 3.3 Tabela `Tecnicos`

| Campo | Tipo | Nul? | Default | Descrição |
|---|---|---|---|---|
| `IdTecnico` | INTEGER | **Não** | AUTOINCREMENT | Identificador único do técnico. |
| `Nome` | TEXT | **Não** | — | Nome do técnico. |
| `Telefone` | TEXT | Sim | NULL | Contacto telefónico. |
| `Email` | TEXT | Sim | NULL | Endereço de correio eletrónico. |
| `Especialidade` | TEXT | Sim | NULL | Especialidade (ex.: *Hardware*, *Redes*, *Software*). |
| `Ativo` | INTEGER | **Não** | 1 | `1` = ativo (disponível para novas atribuições); `0` = desativado (mantém-se no histórico). `CHECK (Ativo IN (0,1))`. |

### 3.4 Tabela `Reparacoes`

| Campo | Tipo | Nul? | Default | Descrição |
|---|---|---|---|---|
| `IdReparacao` | INTEGER | **Não** | AUTOINCREMENT | Identificador único da ordem de reparação. |
| `IdEquipamento` | INTEGER | **Não** | — | **FK** → `Equipamentos.IdEquipamento`. Equipamento a reparar. |
| `IdTecnico` | INTEGER | Sim | NULL | **FK** → `Tecnicos.IdTecnico`. `NULL` = por atribuir. |
| `DataEntrada` | TEXT | **Não** | — | Data de entrada do equipamento (data de abertura da ordem). |
| `DataConclusao` | TEXT | Sim | NULL | Preenchida automaticamente nos estados *Concluída* e *Entregue ao cliente*; limpa ao sair desses estados. Nunca anterior a `DataEntrada`. |
| `DescricaoAvaria` | TEXT | **Não** | — | Avaria comunicada pelo cliente. |
| `Diagnostico` | TEXT | Sim | NULL | Diagnóstico técnico. |
| `Estado` | TEXT | **Não** | — | Estado da ordem. `CHECK` com os 5 valores oficiais (ver [capítulo 4](#4-catálogo-de-estados-da-reparação)). |
| `Observacoes` | TEXT | Sim | NULL | Observações internas. |

### 3.5 Tabela `Intervencoes`

| Campo | Tipo | Nul? | Default | Descrição |
|---|---|---|---|---|
| `IdIntervencao` | INTEGER | **Não** | AUTOINCREMENT | Identificador único da intervenção. |
| `IdReparacao` | INTEGER | **Não** | — | **FK** → `Reparacoes.IdReparacao`. |
| `DataIntervencao` | TEXT | **Não** | — | Data da intervenção. |
| `DescricaoTrabalho` | TEXT | **Não** | — | Descrição do trabalho executado. |
| `PecasUtilizadas` | TEXT | Sim | NULL | Peças empregues na intervenção. |
| `TempoTrabalhoHoras` | REAL | **Não** | 0 | Horas de trabalho. `CHECK (>= 0)`. |
| `CustoPecas` | REAL | **Não** | 0 | Custo das peças em euros. `CHECK (>= 0)`. |
| `CustoMaoObra` | REAL | **Não** | 0 | Custo da mão de obra em euros. `CHECK (>= 0)`. |
| `Observacoes` | TEXT | Sim | NULL | Observações da intervenção. |

> **Custo da intervenção** = `CustoPecas + CustoMaoObra`
> **Custo total da reparação** = `SUM(CustoPecas + CustoMaoObra)` de todas as
> intervenções da reparação — calculado pela aplicação, nunca armazenado.

---

## 4. Catálogo de estados da reparação

O campo `Reparacoes.Estado` só pode conter um destes cinco valores:

| Valor na base de dados | Nome do *enum* em C# | Ordem no fluxo | Data de conclusão |
|---|---|---|---|
| `A aguardar diagnóstico` | `EstadoReparacao.AguardarDiagnostico` | 1 | — |
| `Em reparação` | `EstadoReparacao.EmReparacao` | 2 | — |
| `A aguardar peças` | `EstadoReparacao.AguardarPecas` | 3 | — |
| `Concluída` | `EstadoReparacao.Concluida` | 4 | **Preenchida** |
| `Entregue ao cliente` | `EstadoReparacao.EntregueAoCliente` | 5 | **Preenchida** |

**Notas de implementação**

* A aplicação guarda **sempre o texto oficial em português** (e não o nome
  interno do *enum*), o que permite ler e compreender o ficheiro SQLite
  diretamente, sem depender do código.
* A conversão entre o *enum* e o texto é feita de forma **tolerante** por
  `EstadoReparacaoHelper.FromTexto` (ignora acentos, maiúsculas e pontuação),
  pelo que «Aguardar diagnostico» e «a aguardar diagnóstico» são reconhecidos
  como o mesmo estado.
* A *constraint* `CHECK` na base de dados é a **última linha de defesa**: mesmo
  que uma inserção manual tentasse gravar um estado inválido, o SQLite
  recusaria a operação.
* A lista de estados é apresentada ao utilizador num **`ComboBox`**
  (lista de seleção) — nunca num campo de texto livre.

---

## 5. Regras de integridade referencial

| Chave estrangeira | Tabela referenciada | `ON DELETE` | Efeito |
|---|---|---|---|
| `Equipamentos.IdCliente` | `Clientes` | **RESTRICT** | Não é possível eliminar um cliente que tenha equipamentos. |
| `Reparacoes.IdEquipamento` | `Equipamentos` | **RESTRICT** | Não é possível eliminar um equipamento que tenha reparações. |
| `Reparacoes.IdTecnico` | `Tecnicos` | **RESTRICT** | Não é possível eliminar um técnico que tenha reparações atribuídas. |
| `Intervencoes.IdReparacao` | `Reparacoes` | **CASCADE** | Ao eliminar uma reparação, as intervenções são eliminadas na mesma transação. |

**Aplicação das regras**

* A base de dados aplica `PRAGMA foreign_keys = ON` em **todas** as ligações
  (`DatabaseContext.OpenConnection`), porque no SQLite esta pragma está
  desligada por omissão.
* A camada de serviços valida a regra **antes** de chegar à base de dados e
  apresenta uma **mensagem explicativa** ao utilizador (por exemplo: *«Não é
  possível eliminar o cliente "X" porque existem 2 equipamento(s) e 1
  reparação(s) associados»*), em vez de deixar o utilizador com um erro
  técnico do SQLite.
* As operações que alteram várias tabelas (eliminar uma reparação com as suas
  intervenções) são executadas dentro de uma **transação**, com *rollback* em
  caso de falha.

---

## 6. Índices

| Índice | Tabela | Coluna(s) | Finalidade |
|---|---|---|---|
| `IX_Clientes_Nome` | Clientes | `Nome` | Pesquisa por nome. |
| `IX_Clientes_NIF` | Clientes | `NIF` | Pesquisa por NIF. |
| `IX_Clientes_Email` | Clientes | `Email` | Pesquisa por email. |
| `IX_Equipamentos_Cliente` | Equipamentos | `IdCliente` | Listagem dos equipamentos de um cliente. |
| `IX_Equipamentos_Serie` | Equipamentos | `NumeroSerie` | Verificação de duplicados. |
| `IX_Tecnicos_Nome` | Tecnicos | `Nome` | Pesquisa por nome. |
| `IX_Tecnicos_Ativo` | Tecnicos | `Ativo` | Filtro *apenas ativos / apenas inativos*. |
| `IX_Reparacoes_Equipamento` | Reparacoes | `IdEquipamento` | Histórico de um equipamento. |
| `IX_Reparacoes_Tecnico` | Reparacoes | `IdTecnico` | Reparações de um técnico. |
| `IX_Reparacoes_Estado` | Reparacoes | `Estado` | Filtro e contagem por estado. |
| `IX_Reparacoes_DataEntrada` | Reparacoes | `DataEntrada` | Filtro por intervalo de datas. |
| `IX_Intervencoes_Reparacao` | Intervencoes | `IdReparacao` | Listagem e total de uma reparação. |

---

## 7. Consultas de referência

Consultas equivalentes às usadas pela aplicação (utilizando nomes de campo
em vez dos *aliases*).

### 7.1 Total de cada reparação

```sql
SELECT  r.IdReparacao,
        r.DescricaoAvaria,
        COALESCE(SUM(i.CustoPecas + i.CustoMaoObra), 0) AS Total
FROM    Reparacoes r
LEFT JOIN Intervencoes i ON i.IdReparacao = r.IdReparacao
GROUP BY r.IdReparacao;
```

### 7.2 Contagem e valor por estado

```sql
SELECT  r.Estado,
        COUNT(*)                        AS Quantidade,
        COALESCE(SUM(t.Total), 0)       AS Valor
FROM    Reparacoes r
LEFT JOIN (SELECT IdReparacao,
                  SUM(CustoPecas + CustoMaoObra) AS Total
           FROM   Intervencoes
           GROUP BY IdReparacao) t ON t.IdReparacao = r.IdReparacao
GROUP BY r.Estado
ORDER BY r.Estado;
```

### 7.3 Valor total por técnico

```sql
SELECT  te.Nome AS Tecnico,
        COUNT(r.IdReparacao)                 AS Reparacoes,
        COALESCE(SUM(t.Total), 0)            AS Valor
FROM    Tecnicos te
LEFT JOIN Reparacoes r      ON r.IdTecnico = te.IdTecnico
LEFT JOIN (SELECT IdReparacao, SUM(CustoPecas + CustoMaoObra) AS Total
           FROM Intervencoes GROUP BY IdReparacao) t ON t.IdReparacao = r.IdReparacao
GROUP BY te.IdTecnico, te.Nome
ORDER BY Valor DESC;
```

### 7.4 Histórico de um equipamento

```sql
SELECT  r.IdReparacao,
        r.DataEntrada,
        r.DescricaoAvaria,
        r.Estado,
        r.DataConclusao,
        te.Nome AS Tecnico,
        COALESCE(SUM(i.CustoPecas + i.CustoMaoObra), 0) AS Total
FROM    Reparacoes r
JOIN    Equipamentos e  ON e.IdEquipamento = r.IdEquipamento
LEFT JOIN Tecnicos te   ON te.IdTecnico = r.IdTecnico
LEFT JOIN Intervencoes i ON i.IdReparacao = r.IdReparacao
WHERE   e.IdEquipamento = @idEquipamento
GROUP BY r.IdReparacao
ORDER BY r.DataEntrada DESC;
```

### 7.5 Pesquisa de reparações com filtros combináveis

```sql
SELECT  r.IdReparacao,
        c.Nome   AS Cliente,
        e.Marca || ' ' || IFNULL(e.Modelo, '') AS Equipamento,
        te.Nome  AS Tecnico,
        r.Estado,
        r.DataEntrada,
        COALESCE(SUM(i.CustoPecas + i.CustoMaoObra), 0) AS Total
FROM    Reparacoes r
JOIN    Equipamentos e ON e.IdEquipamento = r.IdEquipamento
JOIN    Clientes c      ON c.IdCliente = e.IdCliente
LEFT JOIN Tecnicos te   ON te.IdTecnico = r.IdTecnico
LEFT JOIN Intervencoes i ON i.IdReparacao = r.IdReparacao
WHERE   (@texto      = '' OR c.Nome LIKE @texto OR e.Marca LIKE @texto
                        OR e.Modelo LIKE @texto OR r.DescricaoAvaria LIKE @texto
                        OR r.IdReparacao = @numero)
  AND   (@estado     IS NULL OR r.Estado = @estado)
  AND   (@idTecnico  IS NULL OR r.IdTecnico = @idTecnico)
  AND   (@idCliente  IS NULL OR e.IdCliente = @idCliente)
  AND   (@dataDe     IS NULL OR r.DataEntrada >= @dataDe)
  AND   (@dataAte    IS NULL OR r.DataEntrada <= @dataAte)
GROUP BY r.IdReparacao
ORDER BY r.DataEntrada DESC;
```

### 7.6 Verificação da integridade

```sql
PRAGMA integrity_check;     -- integridade física do ficheiro
PRAGMA foreign_key_check;   -- chaves estrangeiras inválidas
```

---

## 8. Script SQL completo

O script executado automaticamente pela aplicação na primeira execução está em
[`TechRepair/Database/schema.sql`](TechRepair/Database/schema.sql) e é
reproduzido aqui.

```sql
PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS Clientes
(
    IdCliente   INTEGER PRIMARY KEY AUTOINCREMENT,
    Nome        TEXT    NOT NULL,
    NIF         TEXT    NULL,
    Telefone    TEXT    NULL,
    Email       TEXT    NULL,
    Morada      TEXT    NULL,
    DataRegisto TEXT    NOT NULL DEFAULT (datetime('now', 'localtime'))
);

CREATE INDEX IF NOT EXISTS IX_Clientes_Nome     ON Clientes (Nome);
CREATE INDEX IF NOT EXISTS IX_Clientes_NIF      ON Clientes (NIF);
CREATE INDEX IF NOT EXISTS IX_Clientes_Email    ON Clientes (Email);

CREATE TABLE IF NOT EXISTS Equipamentos
(
    IdEquipamento   INTEGER PRIMARY KEY AUTOINCREMENT,
    IdCliente       INTEGER NOT NULL,
    TipoEquipamento TEXT    NOT NULL,
    Marca           TEXT    NOT NULL,
    Modelo          TEXT    NULL,
    NumeroSerie     TEXT    NULL,
    Descricao       TEXT    NULL,
    DataRegisto     TEXT    NOT NULL DEFAULT (datetime('now', 'localtime')),

    CONSTRAINT FK_Equipamentos_Cliente
        FOREIGN KEY (IdCliente) REFERENCES Clientes (IdCliente)
        ON DELETE RESTRICT ON UPDATE CASCADE
);

CREATE INDEX IF NOT EXISTS IX_Equipamentos_Cliente   ON Equipamentos (IdCliente);
CREATE INDEX IF NOT EXISTS IX_Equipamentos_Serie     ON Equipamentos (NumeroSerie);

CREATE TABLE IF NOT EXISTS Tecnicos
(
    IdTecnico     INTEGER PRIMARY KEY AUTOINCREMENT,
    Nome          TEXT    NOT NULL,
    Telefone      TEXT    NULL,
    Email         TEXT    NULL,
    Especialidade TEXT    NULL,
    Ativo         INTEGER NOT NULL DEFAULT 1 CHECK (Ativo IN (0, 1))
);

CREATE INDEX IF NOT EXISTS IX_Tecnicos_Nome ON Tecnicos (Nome);
CREATE INDEX IF NOT EXISTS IX_Tecnicos_Ativo ON Tecnicos (Ativo);

CREATE TABLE IF NOT EXISTS Reparacoes
(
    IdReparacao     INTEGER PRIMARY KEY AUTOINCREMENT,
    IdEquipamento   INTEGER NOT NULL,
    IdTecnico       INTEGER NULL,
    DataEntrada     TEXT    NOT NULL,
    DataConclusao   TEXT    NULL,
    DescricaoAvaria TEXT    NOT NULL,
    Diagnostico     TEXT    NULL,
    Estado          TEXT    NOT NULL CHECK (Estado IN
                        ('A aguardar diagnóstico',
                         'Em reparação',
                         'A aguardar peças',
                         'Concluída',
                         'Entregue ao cliente')),
    Observacoes     TEXT    NULL,

    CONSTRAINT FK_Reparacoes_Equipamento
        FOREIGN KEY (IdEquipamento) REFERENCES Equipamentos (IdEquipamento)
        ON DELETE RESTRICT ON UPDATE CASCADE,

    CONSTRAINT FK_Reparacoes_Tecnico
        FOREIGN KEY (IdTecnico) REFERENCES Tecnicos (IdTecnico)
        ON DELETE RESTRICT ON UPDATE CASCADE
);

CREATE INDEX IF NOT EXISTS IX_Reparacoes_Equipamento ON Reparacoes (IdEquipamento);
CREATE INDEX IF NOT EXISTS IX_Reparacoes_Tecnico     ON Reparacoes (IdTecnico);
CREATE INDEX IF NOT EXISTS IX_Reparacoes_Estado      ON Reparacoes (Estado);
CREATE INDEX IF NOT EXISTS IX_Reparacoes_DataEntrada ON Reparacoes (DataEntrada);

CREATE TABLE IF NOT EXISTS Intervencoes
(
    IdIntervencao      INTEGER PRIMARY KEY AUTOINCREMENT,
    IdReparacao        INTEGER NOT NULL,
    DataIntervencao    TEXT    NOT NULL,
    DescricaoTrabalho  TEXT    NOT NULL,
    PecasUtilizadas    TEXT    NULL,
    TempoTrabalhoHoras REAL    NOT NULL DEFAULT 0 CHECK (TempoTrabalhoHoras >= 0),
    CustoPecas         REAL    NOT NULL DEFAULT 0 CHECK (CustoPecas >= 0),
    CustoMaoObra       REAL    NOT NULL DEFAULT 0 CHECK (CustoMaoObra >= 0),
    Observacoes        TEXT    NULL,

    CONSTRAINT FK_Intervencoes_Reparacao
        FOREIGN KEY (IdReparacao) REFERENCES Reparacoes (IdReparacao)
        ON DELETE CASCADE ON UPDATE CASCADE
);

CREATE INDEX IF NOT EXISTS IX_Intervencoes_Reparacao ON Intervencoes (IdReparacao);
```

---

*TechRepair — Modelo de dados. Versão 1.0.0.*
