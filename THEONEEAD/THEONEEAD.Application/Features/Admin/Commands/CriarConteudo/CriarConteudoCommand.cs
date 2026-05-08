using MediatR;
using THEONEEAD.Application.Contracts.Repositories;
using THEONEEAD.Domain.Entities;
using THEONEEAD.Domain.Enums;

namespace THEONEEAD.Application.Features.Admin.Commands.CriarConteudo;

public sealed record CriarConteudoCommand(
    int DisciplinaEadId,
    string Titulo,
    TipoConteudo Tipo,
    int Ordem,
    string? UrlVideo,
    string? UrlSlides,
    string? ConteudoTexto,
    int? DuracaoSegundos) : IRequest<int>;

public sealed class CriarConteudoCommandHandler : IRequestHandler<CriarConteudoCommand, int>
{
    private readonly IDisciplinaEadRepository _disciplinas;
    private readonly IConteudoRepository _conteudos;
    private readonly IUnitOfWork _uow;

    public CriarConteudoCommandHandler(IDisciplinaEadRepository disciplinas, IConteudoRepository conteudos, IUnitOfWork uow)
    {
        _disciplinas = disciplinas;
        _conteudos = conteudos;
        _uow = uow;
    }

    public async Task<int> Handle(CriarConteudoCommand request, CancellationToken cancellationToken)
    {
        var disciplina = await _disciplinas.ObterPorIdAsync(request.DisciplinaEadId, cancellationToken)
                         ?? throw new InvalidOperationException("Disciplina EAD não encontrada.");

        var conteudo = Conteudo.Criar(
            disciplina.Id,
            request.Titulo,
            request.Tipo,
            request.Ordem,
            request.UrlVideo,
            request.UrlSlides,
            request.ConteudoTexto,
            request.DuracaoSegundos);

        await _conteudos.AdicionarAsync(conteudo, cancellationToken);
        await _uow.SalvarAsync(cancellationToken);

        return conteudo.Id;
    }
}
