using MediatR;
using THEONEEAD.Application.Contracts.Repositories;
using THEONEEAD.Domain.Entities;
using THEONEEAD.Domain.Enums;

namespace THEONEEAD.Application.Features.Admin.Commands.DefinirDependencia;

public sealed record DefinirDependenciaCommand(int CursoEadId, TipoDependencia Tipo, int OrigemId, int DestinoId) : IRequest<int>;

public sealed class DefinirDependenciaCommandHandler : IRequestHandler<DefinirDependenciaCommand, int>
{
    private readonly ICursoEadRepository _cursoEad;
    private readonly IDisciplinaEadRepository _disciplinas;
    private readonly IConteudoRepository _conteudos;
    private readonly IDependenciaRepository _dependencias;
    private readonly IUnitOfWork _uow;

    public DefinirDependenciaCommandHandler(
        ICursoEadRepository cursoEad,
        IDisciplinaEadRepository disciplinas,
        IConteudoRepository conteudos,
        IDependenciaRepository dependencias,
        IUnitOfWork uow)
    {
        _cursoEad = cursoEad;
        _disciplinas = disciplinas;
        _conteudos = conteudos;
        _dependencias = dependencias;
        _uow = uow;
    }

    public async Task<int> Handle(DefinirDependenciaCommand request, CancellationToken cancellationToken)
    {
        _ = await _cursoEad.ObterPorIdAsync(request.CursoEadId, cancellationToken)
            ?? throw new InvalidOperationException("Curso EAD não encontrado.");

        Dependencia dep = request.Tipo switch
        {
            TipoDependencia.Disciplina => await ValidarDisciplinasAsync(request, cancellationToken),
            TipoDependencia.Conteudo => await ValidarConteudosAsync(request, cancellationToken),
            _ => throw new InvalidOperationException("Tipo de dependência inválido.")
        };

        await _dependencias.AdicionarAsync(dep, cancellationToken);
        await _uow.SalvarAsync(cancellationToken);

        return dep.Id;
    }

    private async Task<Dependencia> ValidarDisciplinasAsync(DefinirDependenciaCommand request, CancellationToken cancellationToken)
    {
        var lista = await _disciplinas.ListarPorCursoEadIdAsync(request.CursoEadId, cancellationToken);
        var set = lista.Select(x => x.Id).ToHashSet();
        if (!set.Contains(request.OrigemId) || !set.Contains(request.DestinoId))
            throw new InvalidOperationException("Disciplinas de origem e destino devem pertencer ao curso EAD.");
        return Dependencia.CriarDisciplina(request.OrigemId, request.DestinoId);
    }

    private async Task<Dependencia> ValidarConteudosAsync(DefinirDependenciaCommand request, CancellationToken cancellationToken)
    {
        var disciplinas = await _disciplinas.ListarPorCursoEadIdAsync(request.CursoEadId, cancellationToken);
        var disciplinaSet = disciplinas.Select(x => x.Id).ToHashSet();

        var o = await _conteudos.ObterPorIdAsync(request.OrigemId, cancellationToken);
        var d = await _conteudos.ObterPorIdAsync(request.DestinoId, cancellationToken);
        if (o is null || d is null)
            throw new InvalidOperationException("Conteúdos não encontrados.");

        if (!disciplinaSet.Contains(o.DisciplinaEadId) || !disciplinaSet.Contains(d.DisciplinaEadId))
            throw new InvalidOperationException("Conteúdos devem pertencer ao curso EAD.");

        return Dependencia.CriarConteudo(request.OrigemId, request.DestinoId);
    }
}
