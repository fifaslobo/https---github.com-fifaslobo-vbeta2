using Microsoft.Data.Sqlite;
using TechRepair.Database;
using TechRepair.Helpers;
using TechRepair.Models;
using System.Text.RegularExpressions;

namespace TechRepair.Repositories;

/// <summary>Implementacao das operacoes de acesso a dados da entidade Reparacao.</summary>
public sealed class ReparacaoRepository : RepositorioBase, IReparacaoRepository
{
    // Junta os intervenientes e agrega custos/quantidades para evitar consultas adicionais por ordem.
    private const string SelectBase = @"
        SELECT r.IdReparacao, r.IdEquipamento, r.IdTecnico, r.DataEntrada, r.DataConclusao,
               r.DescricaoAvaria, r.Diagnostico, r.Estado, r.Observacoes,
               c.Nome AS NomeCliente,
               e.Marca || CASE WHEN e.Modelo IS NOT NULL AND e.Modelo <> ''
                               THEN ' ' || e.Modelo ELSE '' END || ' (' || e.TipoEquipamento || ')'
                   AS EquipamentoDescricao,
               e.NumeroSerie,
               t.Nome AS NomeTecnico,
               COALESCE(SUM(i.CustoPecas + i.CustoMaoObra), 0) AS CustoTotal,
               COUNT(i.IdIntervencao) AS TotalIntervencoes
        FROM Reparacoes r
        INNER JOIN Equipamentos e ON e.IdEquipamento = r.IdEquipamento
        INNER JOIN Clientes c ON c.IdCliente = e.IdCliente
        LEFT JOIN Tecnicos t ON t.IdTecnico = r.IdTecnico
        LEFT JOIN Intervencoes i ON i.IdReparacao = r.IdReparacao";

    public ReparacaoRepository(DatabaseContext contexto) : base(contexto) { }

    /// <summary>Constrói uma listagem combinando apenas os critérios de filtro definidos.</summary>
    public List<Reparacao> Listar(FiltroReparacao? filtro = null)
    {
        // Mantém condições e valores em coleções separadas para executar a consulta com parâmetros.
        var condicoes = new List<string>();
        var parametros = new List<(string, object?)>();

        if (filtro is not null)
        {
            if (!string.IsNullOrWhiteSpace(filtro.Texto))
            {
                string texto = filtro.Texto.Trim();
                condicoes.Add("(c.Nome LIKE @texto OR e.Marca LIKE @texto OR e.Modelo LIKE @texto" +
                              " OR e.NumeroSerie LIKE @texto OR r.DescricaoAvaria LIKE @texto" +
                              " OR r.Diagnostico LIKE @texto OR CAST(r.IdReparacao AS TEXT) LIKE @texto)");

                Match numero = Regex.Match(texto, @"^rep[-_ ]?(\d+)$", RegexOptions.IgnoreCase);
                if (numero.Success)
                {
                    // Reconhece o número oficial REP-... como identificador, sem limitar os outros campos pesquisáveis.
                    condicoes[^1] = "(c.Nome LIKE @texto OR e.Marca LIKE @texto OR e.Modelo LIKE @texto" +
                                    " OR e.NumeroSerie LIKE @texto OR r.DescricaoAvaria LIKE @texto" +
                                    " OR r.Diagnostico LIKE @texto OR r.IdReparacao = @numeroReparacao)";
                    parametros.Add(("@numeroReparacao", int.Parse(numero.Groups[1].Value)));
                }

                parametros.Add(("@texto", $"%{texto}%"));
            }

            if (filtro.ClienteId.HasValue)
            {
                condicoes.Add("e.IdCliente = @clienteId");
                parametros.Add(("@clienteId", filtro.ClienteId.Value));
            }

            if (filtro.TecnicoId.HasValue)
            {
                condicoes.Add("r.IdTecnico = @tecnicoId");
                parametros.Add(("@tecnicoId", filtro.TecnicoId.Value));
            }

            if (filtro.Estado.HasValue)
            {
                condicoes.Add("r.Estado = @estado");
                parametros.Add(("@estado", EstadoReparacaoHelper.Texto(filtro.Estado.Value)));
            }

            if (filtro.DataDe.HasValue)
            {
                condicoes.Add("date(r.DataEntrada) >= @dataDe");
                parametros.Add(("@dataDe", Formatacao.ParaBaseDados(filtro.DataDe.Value)));
            }

            if (filtro.DataAte.HasValue)
            {
                condicoes.Add("date(r.DataEntrada) <= @dataAte");
                parametros.Add(("@dataAte", Formatacao.ParaBaseDados(filtro.DataAte.Value)));
            }

            if (filtro.EquipamentoId.HasValue)
            {
                condicoes.Add("r.IdEquipamento = @equipamentoId");
                parametros.Add(("@equipamentoId", filtro.EquipamentoId.Value));
            }
        }

        string sql = SelectBase;
        if (condicoes.Count > 0)
        {
            sql += " WHERE " + string.Join(" AND ", condicoes);
        }

        // Agrupa as intervenções para que os totais agregados correspondam a uma linha por reparação.
        sql += " GROUP BY r.IdReparacao ORDER BY r.DataEntrada DESC, r.IdReparacao DESC";

        return Consultar(sql, Mapear, parametros.ToArray());
    }

    /// <summary>Obtém uma reparação com os dados relacionados e os totais calculados.</summary>
    public Reparacao? ObterPorId(int idReparacao)
    {
        string sql = SelectBase + " WHERE r.IdReparacao = @id GROUP BY r.IdReparacao";
        return ConsultarUm(sql, Mapear, ("@id", idReparacao));
    }

    /// <summary>Devolve o histórico de reparações de um equipamento usando o filtro comum.</summary>
    public List<Reparacao> ListarPorEquipamento(int idEquipamento)
        => Listar(new FiltroReparacao { EquipamentoId = idEquipamento });

    /// <summary>Insere uma ordem e devolve o identificador gerado pelo SQLite.</summary>
    public int Inserir(Reparacao reparacao)
    {
        const string sql = @"
            INSERT INTO Reparacoes (IdEquipamento, IdTecnico, DataEntrada, DataConclusao,
                                    DescricaoAvaria, Diagnostico, Estado, Observacoes)
            VALUES (@idEquipamento, @idTecnico, @dataEntrada, @dataConclusao,
                    @descricaoAvaria, @diagnostico, @estado, @observacoes);
            SELECT last_insert_rowid();";

        using SqliteConnection ligacao = Contexto.OpenConnection();
        using SqliteCommand comando = CriarComando(ligacao, null, sql,
            ("@idEquipamento", reparacao.IdEquipamento),
            ("@idTecnico", reparacao.IdTecnico),
            ("@dataEntrada", Formatacao.ParaBaseDados(reparacao.DataEntrada)),
            ("@dataConclusao", reparacao.DataConclusao.HasValue
                ? Formatacao.ParaBaseDados(reparacao.DataConclusao.Value) : null),
            ("@descricaoAvaria", reparacao.DescricaoAvaria),
            ("@diagnostico", reparacao.Diagnostico),
            ("@estado", EstadoReparacaoHelper.Texto(reparacao.Estado)),
            ("@observacoes", reparacao.Observacoes));

        object? resultado = comando.ExecuteScalar();
        return Convert.ToInt32(resultado ?? 0);
    }

    /// <summary>Atualiza os campos persistidos da ordem.</summary>
    public void Atualizar(Reparacao reparacao)
    {
        const string sql = @"
            UPDATE Reparacoes
               SET IdEquipamento = @idEquipamento, IdTecnico = @idTecnico, DataEntrada = @dataEntrada,
                   DataConclusao = @dataConclusao, DescricaoAvaria = @descricaoAvaria,
                   Diagnostico = @diagnostico, Estado = @estado, Observacoes = @observacoes
             WHERE IdReparacao = @id";

        Executar(sql,
            ("@idEquipamento", reparacao.IdEquipamento),
            ("@idTecnico", reparacao.IdTecnico),
            ("@dataEntrada", Formatacao.ParaBaseDados(reparacao.DataEntrada)),
            ("@dataConclusao", reparacao.DataConclusao.HasValue
                ? Formatacao.ParaBaseDados(reparacao.DataConclusao.Value) : null),
            ("@descricaoAvaria", reparacao.DescricaoAvaria),
            ("@diagnostico", reparacao.Diagnostico),
            ("@estado", EstadoReparacaoHelper.Texto(reparacao.Estado)),
            ("@observacoes", reparacao.Observacoes),
            ("@id", reparacao.IdReparacao));
    }

    /// <summary>Atualiza apenas o estado e a data de conclusão da ordem.</summary>
    public void AtualizarEstado(int idReparacao, EstadoReparacao estado, DateTime? dataConclusao)
    {
        const string sql = @"
            UPDATE Reparacoes
               SET Estado = @estado, DataConclusao = @dataConclusao
             WHERE IdReparacao = @id";

        Executar(sql,
            ("@estado", EstadoReparacaoHelper.Texto(estado)),
            ("@dataConclusao", dataConclusao.HasValue
                ? Formatacao.ParaBaseDados(dataConclusao.Value) : null),
            ("@id", idReparacao));
    }

    /// <summary>Define ou remove a chave do técnico responsável.</summary>
    public void AtribuirTecnico(int idReparacao, int? idTecnico)
    {
        const string sql = "UPDATE Reparacoes SET IdTecnico = @idTecnico WHERE IdReparacao = @id";
        Executar(sql, ("@idTecnico", idTecnico), ("@id", idReparacao));
    }

    /// <summary>Elimina a ordem e as intervenções na mesma transação.</summary>
    public void Eliminar(int idReparacao)
    {
        EmTransacao((ligacao, transacao) =>
        {
            // Remove primeiro os registos dependentes antes de apagar a ordem.
            using (SqliteCommand comandoIntervencoes = CriarComando(ligacao, transacao,
                       "DELETE FROM Intervencoes WHERE IdReparacao = @id", ("@id", idReparacao)))
            {
                comandoIntervencoes.ExecuteNonQuery();
            }

            using (SqliteCommand comando = CriarComando(ligacao, transacao,
                       "DELETE FROM Reparacoes WHERE IdReparacao = @id", ("@id", idReparacao)))
            {
                comando.ExecuteNonQuery();
            }
        });
    }

    /// <summary>Mapeia as colunas, incluindo agregados e dados dos registos relacionados.</summary>
    private static Reparacao Mapear(SqliteDataReader leitor) => new()
    {
        IdReparacao = leitor.GetInt32(0),
        IdEquipamento = leitor.GetInt32(1),
        IdTecnico = leitor.IsDBNull(2) ? null : leitor.GetInt32(2),
        DataEntrada = Data(leitor, 3),
        DataConclusao = DataOpcional(leitor, 4),
        DescricaoAvaria = TextoObrigatorio(leitor, 5),
        Diagnostico = Texto(leitor, 6),
        Estado = EstadoReparacaoHelper.FromTexto(leitor.GetString(7)),
        Observacoes = Texto(leitor, 8),
        NomeCliente = TextoObrigatorio(leitor, 9),
        EquipamentoDescricao = TextoObrigatorio(leitor, 10),
        NumeroSerie = Texto(leitor, 11),
        NomeTecnico = Texto(leitor, 12),
        CustoTotal = ParaDecimal(leitor.GetValue(13)),
        TotalIntervencoes = Convert.ToInt32(leitor.GetValue(14) ?? 0)
    };
}
