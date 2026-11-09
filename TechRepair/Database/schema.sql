-- ============================================================================
--  TechRepair - Sistema de Gestao de Reparacoes de Equipamentos Informaticos
--  Script SQL de criacao / recriacao do esquema da base de dados
--  Base de dados: techrepair.db   (SQLite)
--
--  Como usar:
--    1) sqlite3 techrepair.db < schema.sql
--    2) Ou abrir o ficheiro no SQLiteStudio / DB Browser for SQLite
--    3) A aplicacao executa este script automaticamente na 1a execucao,
--       caso a base de dados ainda nao exista.
-- ============================================================================

PRAGMA foreign_keys = ON;

-- ---------------------------------------------------------------------------
--  TABELA: Clientes
-- ---------------------------------------------------------------------------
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

-- ---------------------------------------------------------------------------
--  TABELA: Equipamentos
-- ---------------------------------------------------------------------------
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

-- ---------------------------------------------------------------------------
--  TABELA: Tecnicos
-- ---------------------------------------------------------------------------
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

-- ---------------------------------------------------------------------------
--  TABELA: Reparacoes
-- ---------------------------------------------------------------------------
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

-- ---------------------------------------------------------------------------
--  TABELA: Intervencoes
-- ---------------------------------------------------------------------------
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

-- ============================================================================
--  CONSULTAS UTEIS DE VERIFICACAO DA ESTRUTURA
-- ============================================================================
--  .tables
--  .schema Clientes
--  PRAGMA foreign_key_list(Reparacoes);
--  PRAGMA table_info(Equipamentos);
--  PRAGMA integrity_check;
