using TechRepair.Models;

namespace TechRepair.Services;

/// <summary>
/// Insercao de dados de demonstracao. A operacao e idempotente: pode ser
/// executada varias vezes sem duplicar registos.
/// </summary>
public sealed class DadosDemonstracaoService
{
    private readonly ContextoAplicacao _contexto;

    public DadosDemonstracaoService(ContextoAplicacao contexto)
    {
        _contexto = contexto;
    }

    /// <summary>
    /// Verifica se os dados de demonstracao ja existem na base de dados.
    /// </summary>
    public bool DadosJaExistem()
    {
        // O primeiro cliente funciona como marcador para evitar voltar a inserir o conjunto de exemplo.
        Cliente? cliente = _contexto.ClienteRepository.ObterPorId(1);
        return cliente is not null && cliente.Nome == "Ana Ribeiro";
    }

    /// <summary>Insere o conjunto de dados de demonstracao, se ainda nao existir.</summary>
    public ResultadoOperacao Inserir()
    {
        if (DadosJaExistem())
        {
            return ResultadoOperacao.Falha(
                "Os dados de demonstracao ja estao presentes na base de dados. Nao foram criados duplicados.");
        }

        try
        {
            // --- Cliente 1 ---
            int idCliente1 = _contexto.ClienteRepository.Inserir(new Cliente
            {
                Nome = "Ana Ribeiro",
                Nif = "123456789",
                Telefone = "912345678",
                Email = "ana.ribeiro@empresa.pt",
                Morada = "Rua das Flores, 25 - Lisboa",
                DataRegisto = DateTime.Today.AddDays(-40)
            });

            // --- Cliente 2 ---
            int idCliente2 = _contexto.ClienteRepository.Inserir(new Cliente
            {
                Nome = "Carlos Menezes",
                Nif = "234567899",
                Telefone = "936654321",
                Email = "carlos.menezes@empresa.pt",
                Morada = "Av. da Republica, 140 - Porto",
                DataRegisto = DateTime.Today.AddDays(-30)
            });

            // --- Cliente 3 ---
            int idCliente3 = _contexto.ClienteRepository.Inserir(new Cliente
            {
                Nome = "Sofia Almeida",
                Nif = null,
                Telefone = "955887744",
                Email = "sofia.almeida@empresa.pt",
                Morada = "Rua do Comercio, 8 - Aveiro",
                DataRegisto = DateTime.Today.AddDays(-15)
            });

            // --- Equipamentos ---
            int equip1 = _contexto.EquipamentoRepository.Inserir(new Equipamento
            {
                IdCliente = idCliente1,
                TipoEquipamento = "Computador portátil",
                Marca = "Lenovo",
                Modelo = "ThinkPad T480",
                NumeroSerie = "PF1LNX9T",
                Descricao = "Portatil corporativo, 16 GB RAM, SSD 512 GB",
                DataRegisto = DateTime.Today.AddDays(-40)
            });

            int equip2 = _contexto.EquipamentoRepository.Inserir(new Equipamento
            {
                IdCliente = idCliente1,
                TipoEquipamento = "Impressora",
                Marca = "HP",
                Modelo = "LaserJet Pro M404",
                NumeroSerie = "HPSN220044",
                Descricao = "Impressora a laser monocromatica de rede",
                DataRegisto = DateTime.Today.AddDays(-25)
            });

            int equip3 = _contexto.EquipamentoRepository.Inserir(new Equipamento
            {
                IdCliente = idCliente2,
                TipoEquipamento = "Computador de secretária",
                Marca = "Dell",
                Modelo = "OptiPlex 3080",
                NumeroSerie = "DL7788991",
                Descricao = "PC de escritorio, i5, 8 GB RAM, SSD 256 GB",
                DataRegisto = DateTime.Today.AddDays(-28)
            });

            int equip4 = _contexto.EquipamentoRepository.Inserir(new Equipamento
            {
                IdCliente = idCliente3,
                TipoEquipamento = "Monitor",
                Marca = "Samsung",
                Modelo = "S24R350",
                NumeroSerie = null,
                Descricao = "Monitor 24 polegadas com saida HDMI avariada",
                DataRegisto = DateTime.Today.AddDays(-12)
            });

            // --- Tecnicos ---
            int tecnico1 = _contexto.TecnicoRepository.Inserir(new Tecnico
            {
                Nome = "Joao Ferreira",
                Telefone = "961234567",
                Email = "joao.ferreira@techrepair.pt",
                Especialidade = "Hardware e portateis",
                Ativo = true
            });

            int tecnico2 = _contexto.TecnicoRepository.Inserir(new Tecnico
            {
                Nome = "Marta Santos",
                Telefone = "962345678",
                Email = "marta.santos@techrepair.pt",
                Especialidade = "Impressoras e perifericos",
                Ativo = true
            });

            int tecnico3 = _contexto.TecnicoRepository.Inserir(new Tecnico
            {
                Nome = "Rui Pereira",
                Telefone = "963456789",
                Email = "rui.pereira@techrepair.pt",
                Especialidade = "Redes e servidores",
                Ativo = false
            });

            // --- Reparacoes ---
            int reparacao1 = _contexto.ReparacaoRepository.Inserir(new Reparacao
            {
                IdEquipamento = equip1,
                IdTecnico = tecnico1,
                DataEntrada = DateTime.Today.AddDays(-20),
                DataConclusao = null,
                DescricaoAvaria = "O equipamento nao arranca e sobreaquece no-processador.",
                Diagnostico = "Massa termica em mau estado e ventoinha do processador bloqueada.",
                Estado = EstadoReparacao.EmReparacao,
                Observacoes = "Cliente sem contacto durante 3 dias."
            });

            int reparacao2 = _contexto.ReparacaoRepository.Inserir(new Reparacao
            {
                IdEquipamento = equip2,
                IdTecnico = tecnico2,
                DataEntrada = DateTime.Today.AddDays(-10),
                DataConclusao = DateTime.Today.AddDays(-7),
                DescricaoAvaria = "A impressora nao imprime e apresenta luz vermelha intermitente.",
                Diagnostico = "Rolo de fusao danificado e fusivel obstruido.",
                Estado = EstadoReparacao.EntregueAoCliente,
                Observacoes = "Garantia de 6 meses aplicada."
            });

            int reparacao3 = _contexto.ReparacaoRepository.Inserir(new Reparacao
            {
                IdEquipamento = equip3,
                IdTecnico = null,
                DataEntrada = DateTime.Today.AddDays(-4),
                DataConclusao = null,
                DescricaoAvaria = "O PC reinicia de forma aleatoria e emite um bip ao iniciar.",
                Diagnostico = null,
                Estado = EstadoReparacao.AguardarDiagnostico,
                Observacoes = "Aguarda triagem de hardware."
            });

            int reparacao4 = _contexto.ReparacaoRepository.Inserir(new Reparacao
            {
                IdEquipamento = equip4,
                IdTecnico = tecnico2,
                DataEntrada = DateTime.Today.AddDays(-2),
                DataConclusao = null,
                DescricaoAvaria = "O monitor mostra imagem sem sinal na entrada HDMI.",
                Diagnostico = "Porta HDMI danificada.",
                Estado = EstadoReparacao.AguardarPecas,
                Observacoes = "Peca encomendada ao fornecedor."
            });

            // --- Intervencoes ---
            _contexto.IntervencaoRepository.Inserir(new Intervencao
            {
                IdReparacao = reparacao1,
                DataIntervencao = DateTime.Today.AddDays(-19),
                DescricaoTrabalho = "Limpeza profunda, substituicao de pasta termica e ventoinha.",
                PecasUtilizadas = "Pasta termica Arctic MX-4; Ventoinha Cooler Master V12",
                TempoTrabalhoHoras = 2.5,
                CustoPecas = 48.90m,
                CustoMaoObra = 60.00m,
                Observacoes = "Teste de estabilidade durante 2 horas sem erros."
            });

            _contexto.IntervencaoRepository.Inserir(new Intervencao
            {
                IdReparacao = reparacao1,
                DataIntervencao = DateTime.Today.AddDays(-18),
                DescricaoTrabalho = "Substituicao da bateria e teste de leitura de memoria.",
                PecasUtilizadas = "Bateria original Lenovo 01AV421",
                TempoTrabalhoHoras = 1.0,
                CustoPecas = 89.50m,
                CustoMaoObra = 35.00m,
                Observacoes = null
            });

            _contexto.IntervencaoRepository.Inserir(new Intervencao
            {
                IdReparacao = reparacao2,
                DataIntervencao = DateTime.Today.AddDays(-8),
                DescricaoTrabalho = "Substituicao do kit de fusao e limpeza do mecanismo.",
                PecasUtilizadas = "Kit fusao RM1-2413; Rolo pickup",
                TempoTrabalhoHoras = 1.5,
                CustoPecas = 72.40m,
                CustoMaoObra = 45.00m,
                Observacoes = "Impressao de teste sem falhas."
            });

            _contexto.IntervencaoRepository.Inserir(new Intervencao
            {
                IdReparacao = reparacao4,
                DataIntervencao = DateTime.Today.AddDays(-1),
                DescricaoTrabalho = "Diagnostico da placa e encomenda da placa de interface HDMI.",
                PecasUtilizadas = "Nenhuma (peca encomendada)",
                TempoTrabalhoHoras = 0.5,
                CustoPecas = 0m,
                CustoMaoObra = 20.00m,
                Observacoes = "Valor final acrescido apos a entrega da peca."
            });

            return ResultadoOperacao.Ok(
                "Dados de demonstracao inseridos com sucesso: 3 clientes, 4 equipamentos, 3 tecnicos, " +
                "4 reparacoes e 4 intervencoes.");
        }
        catch (Exception ex)
        {
            // Devolve a falha ao chamador sem ocultar a mensagem da exceção original.
            return ResultadoOperacao.Falha($"Nao foi possivel inserir os dados de demonstracao: {ex.Message}");
        }
    }
}
