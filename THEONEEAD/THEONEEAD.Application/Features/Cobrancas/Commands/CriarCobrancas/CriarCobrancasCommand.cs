using FluentValidation;
using MediatR;
using System.Linq;
using THEONEEAD.Application.Common.Interfaces;
using THEONEEAD.Application.Contracts.Repositories;
using THEONEEAD.Application.Features.Cobrancas.Dtos;

namespace THEONEEAD.Application.Features.Cobrancas.Commands.CriarCobrancas;

/// <param name="Tipo">"unica" ou "recorrente".</param>
public sealed record CriarCobrancasCommand(
    int EstudanteId,
    int CursoAcademicoId,
    string Tipo,
    string Titulo,
    long? ValorCentavos,
    DateTime? DataVencimento,
    DateTime? DataInicioCobranca,
    DateTime? DataFimRecorrencia) : IRequest<IReadOnlyList<long>>;

public sealed class CriarCobrancasCommandValidator : AbstractValidator<CriarCobrancasCommand>
{
    public CriarCobrancasCommandValidator()
    {
        RuleFor(x => x.EstudanteId).GreaterThan(0);
        RuleFor(x => x.CursoAcademicoId).GreaterThan(0);
        RuleFor(x => x.Tipo).NotEmpty().Must(t => t is "unica" or "recorrente").WithMessage("Tipo deve ser 'unica' ou 'recorrente'.");
        RuleFor(x => x.Titulo).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ValorCentavos).GreaterThanOrEqualTo(0).When(x => x.ValorCentavos.HasValue);

        When(x => x.Tipo == "unica", () =>
        {
            RuleFor(x => x.DataVencimento).NotNull().WithMessage("Informe a data de vencimento para cobrança única.");
        });

        When(x => x.Tipo == "recorrente", () =>
        {
            RuleFor(x => x.DataVencimento).Null().WithMessage("Para recorrente não informe dataVencimento.");
        });
    }
}

public sealed class CriarCobrancasCommandHandler : IRequestHandler<CriarCobrancasCommand, IReadOnlyList<long>>
{
    private const byte TipoUnica = 0;
    private const byte TipoRecorrente = 1;

    private readonly IAcademicReadRepository _academico;
    private readonly ICobrancaRepository _cobranca;
    private readonly ICobrancaCalendarioSincronizador _sync;

    public CriarCobrancasCommandHandler(
        IAcademicReadRepository academico,
        ICobrancaRepository cobranca,
        ICobrancaCalendarioSincronizador sync)
    {
        _academico = academico;
        _cobranca = cobranca;
        _sync = sync;
    }

    public async Task<IReadOnlyList<long>> Handle(CriarCobrancasCommand request, CancellationToken cancellationToken)
    {
        if (!await _academico.CursoAcademicoEhEadAsync(request.CursoAcademicoId, cancellationToken))
            throw new InvalidOperationException("Curso acadêmico inválido ou não é EAD.");

        if (!await _cobranca.ExisteMatriculaCursoEadAsync(request.EstudanteId, request.CursoAcademicoId, cancellationToken))
            throw new InvalidOperationException("Estudante não possui matrícula ativa neste curso EAD.");

        var grupo = Guid.NewGuid();
        var titulo = request.Titulo.Trim();
        var agora = DateTime.UtcNow;
        IReadOnlyList<CobrancaParcelaInsercao> insercoes;

        if (request.Tipo == "unica")
        {
            var v = request.DataVencimento!.Value.Date;
            insercoes = new[]
            {
                new CobrancaParcelaInsercao
                {
                    EstudanteId = request.EstudanteId,
                    CursoAcademicoId = request.CursoAcademicoId,
                    GrupoId = grupo,
                    TipoCobranca = TipoUnica,
                    IndiceParcela = 1,
                    Titulo = titulo,
                    ValorCentavos = request.ValorCentavos,
                    DataVencimentoUtc = DateTime.SpecifyKind(v, DateTimeKind.Utc),
                },
            };
        }
        else
        {
            var inicioPeriodo = (request.DataInicioCobranca?.Date) ?? agora.Date;
            var vencimentos = CobrancaRecorrenciaDatas.CalcularVencimentosMensais(
                inicioPeriodo,
                request.DataFimRecorrencia,
                agora);

            if (vencimentos.Count == 0)
                throw new InvalidOperationException("Não foi possível gerar parcelas: ajuste as datas de início e fim da recorrência.");

            insercoes = vencimentos
                .Select((d, i) => new CobrancaParcelaInsercao
                {
                    EstudanteId = request.EstudanteId,
                    CursoAcademicoId = request.CursoAcademicoId,
                    GrupoId = grupo,
                    TipoCobranca = TipoRecorrente,
                    IndiceParcela = i + 1,
                    Titulo = titulo,
                    ValorCentavos = request.ValorCentavos,
                    DataVencimentoUtc = DateTime.SpecifyKind(d, DateTimeKind.Utc),
                })
                .ToList();
        }

        var ids = await _cobranca.InserirParcelasAsync(insercoes, cancellationToken);
        await _sync.SincronizarParcelasAsync(ids, cancellationToken);
        return ids;
    }
}
