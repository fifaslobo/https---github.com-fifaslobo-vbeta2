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

-- Ativa a verificação de chaves estrangeiras nesta ligação SQLite.
PRAGMA foreign_keys = ON;

-- ---------------------------------------------------------------------------
--  TABELA: Clientes
--  Regista os dados de identificação, contacto e data de entrada de cada cliente.
-- ---------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Clientes
(
    IdCliente   INTEGER PRIMARY KEY AUTOINCREMENT, -- Identificador único gerado pela base de dados.
    Nome        TEXT    NOT NULL,                  -- Nome obrigatório para identificar o cliente.
    NIF         TEXT    NULL,                      -- Número de identificação fiscal, quando indicado.
    Telefone    TEXT    NULL,                      -- Contacto telefónico opcional.
    Email       TEXT    NULL,                      -- Endereço de correio eletrónico opcional.
    Morada      TEXT    NULL,                      -- Morada postal opcional.
    DataRegisto TEXT    NOT NULL DEFAULT (datetime('now', 'localtime')) -- Data local atribuída por omissão.
);

-- Índices para acelerar pesquisas pelos dados de identificação e contacto.
CREATE INDEX IF NOT EXISTS IX_Clientes_Nome     ON Clientes (Nome);
CREATE INDEX IF NOT EXISTS IX_Clientes_NIF      ON Clientes (NIF);
CREATE INDEX IF NOT EXISTS IX_Clientes_Email    ON Clientes (Email);

-- ---------------------------------------------------------------------------
--  TABELA: Equipamentos
--  Regista os equipamentos e associa cada um ao respetivo proprietário.
-- ---------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Equipamentos
(
    IdEquipamento   INTEGER PRIMARY KEY AUTOINCREMENT, -- Identificador único do equipamento.
    IdCliente       INTEGER NOT NULL,                 -- Cliente proprietário; a relação é obrigatória.
    TipoEquipamento TEXT    NOT NULL,                 -- Categoria do equipamento.
    Marca           TEXT    NOT NULL,                 -- Fabricante ou marca.
    Modelo          TEXT    NULL,                     -- Modelo, quando conhecido.
    NumeroSerie     TEXT    NULL,                     -- Número de série opcional.
    Descricao       TEXT    NULL,                     -- Notas descritivas adicionais.
    DataRegisto     TEXT    NOT NULL DEFAULT (datetime('now', 'localtime')), -- Data local de registo.

    -- Impede apagar clientes com equipamentos e propaga alterações ao identificador.
    CONSTRAINT FK_Equipamentos_Cliente
        FOREIGN KEY (IdCliente) REFERENCES Clientes (IdCliente)
        ON DELETE RESTRICT ON UPDATE CASCADE
);

-- Índices para localizar equipamentos por proprietário ou número de série.
CREATE INDEX IF NOT EXISTS IX_Equipamentos_Cliente   ON Equipamentos (IdCliente);
CREATE INDEX IF NOT EXISTS IX_Equipamentos_Serie     ON Equipamentos (NumeroSerie);

-- ---------------------------------------------------------------------------
--  TABELA: Tecnicos
--  Mantém contactos, especialidade e estado de atividade dos técnicos.
-- ---------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Tecnicos
(
    IdTecnico     INTEGER PRIMARY KEY AUTOINCREMENT, -- Identificador único do técnico.
    Nome          TEXT    NOT NULL,                 -- Nome obrigatório do técnico.
    Telefone      TEXT    NULL,                     -- Contacto telefónico opcional.
    Email         TEXT    NULL,                     -- Endereço de correio eletrónico opcional.
    Especialidade TEXT    NULL,                     -- Área técnica, quando indicada.
    Ativo         INTEGER NOT NULL DEFAULT 1 CHECK (Ativo IN (0, 1)) -- Estado booleano limitado a 0 ou 1.
);

-- Índices para pesquisa por nome e filtragem de técnicos ativos.
CREATE INDEX IF NOT EXISTS IX_Tecnicos_Nome ON Tecnicos (Nome);
CREATE INDEX IF NOT EXISTS IX_Tecnicos_Ativo ON Tecnicos (Ativo);

-- ---------------------------------------------------------------------------
--  TABELA: Reparacoes
--  Regista avarias, diagnóstico, datas, estado e técnico responsável.
-- ---------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Reparacoes
(
    IdReparacao     INTEGER PRIMARY KEY AUTOINCREMENT, -- Identificador único da reparação.
    IdEquipamento   INTEGER NOT NULL,                 -- Equipamento ao qual a reparação diz respeito.
    IdTecnico       INTEGER NULL,                     -- Técnico atribuído, ainda que possa não existir.
    DataEntrada     TEXT    NOT NULL,                 -- Data de receção do equipamento.
    DataConclusao   TEXT    NULL,                     -- Data de conclusão, enquanto aplicável.
    DescricaoAvaria TEXT    NOT NULL,                 -- Descrição obrigatória do problema reportado.
    Diagnostico     TEXT    NULL,                     -- Resultado do diagnóstico, quando disponível.
    -- O estado só pode assumir um dos valores funcionais suportados pela aplicação.
    Estado          TEXT    NOT NULL CHECK (Estado IN
                        ('A aguardar diagnóstico',
                         'Em reparação',
                         'A aguardar peças',
                         'Concluída',
                         'Entregue ao cliente')),
    Observacoes     TEXT    NULL,                     -- Informação complementar sobre a reparação.

    -- Preserva o histórico e impede apagar equipamento ou técnico referenciado.
    CONSTRAINT FK_Reparacoes_Equipamento
        FOREIGN KEY (IdEquipamento) REFERENCES Equipamentos (IdEquipamento)
        ON DELETE RESTRICT ON UPDATE CASCADE,

    CONSTRAINT FK_Reparacoes_Tecnico
        FOREIGN KEY (IdTecnico) REFERENCES Tecnicos (IdTecnico)
        ON DELETE RESTRICT ON UPDATE CASCADE
);

-- Índices para filtrar reparações por equipamento, técnico, estado e data de entrada.
CREATE INDEX IF NOT EXISTS IX_Reparacoes_Equipamento ON Reparacoes (IdEquipamento);
CREATE INDEX IF NOT EXISTS IX_Reparacoes_Tecnico     ON Reparacoes (IdTecnico);
CREATE INDEX IF NOT EXISTS IX_Reparacoes_Estado      ON Reparacoes (Estado);
CREATE INDEX IF NOT EXISTS IX_Reparacoes_DataEntrada ON Reparacoes (DataEntrada);

-- ---------------------------------------------------------------------------
--  TABELA: Intervencoes
--  Detalha os trabalhos, peças, tempos e custos realizados numa reparação.
-- ---------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Intervencoes
(
    IdIntervencao      INTEGER PRIMARY KEY AUTOINCREMENT, -- Identificador único da intervenção.
    IdReparacao        INTEGER NOT NULL,                 -- Reparação a que pertence o trabalho.
    DataIntervencao    TEXT    NOT NULL,                 -- Data em que o trabalho foi realizado.
    DescricaoTrabalho  TEXT    NOT NULL,                 -- Descrição obrigatória da intervenção.
    PecasUtilizadas    TEXT    NULL,                     -- Peças aplicadas, quando existam.
    TempoTrabalhoHoras REAL    NOT NULL DEFAULT 0 CHECK (TempoTrabalhoHoras >= 0), -- Tempo não negativo.
    CustoPecas         REAL    NOT NULL DEFAULT 0 CHECK (CustoPecas >= 0), -- Custo de peças não negativo.
    CustoMaoObra       REAL    NOT NULL DEFAULT 0 CHECK (CustoMaoObra >= 0), -- Mão de obra não negativa.
    Observacoes        TEXT    NULL,                     -- Notas complementares da intervenção.

    -- Ao apagar uma reparação, elimina também as intervenções que lhe pertencem.
    CONSTRAINT FK_Intervencoes_Reparacao
        FOREIGN KEY (IdReparacao) REFERENCES Reparacoes (IdReparacao)
        ON DELETE CASCADE ON UPDATE CASCADE
);

-- Acelera a consulta das intervenções associadas a uma reparação.
CREATE INDEX IF NOT EXISTS IX_Intervencoes_Reparacao ON Intervencoes (IdReparacao);

-- ============================================================================
--  CONSULTAS UTEIS DE VERIFICACAO DA ESTRUTURA
-- ============================================================================
--  .tables
--  .schema Clientes
--  PRAGMA foreign_key_list(Reparacoes);
--  PRAGMA table_info(Equipamentos);
--  PRAGMA integrity_check;
