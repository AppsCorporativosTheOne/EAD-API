using MediatR;
using THEONEEAD.Application.Common.Exceptions;
using THEONEEAD.Application.Contracts.Repositories;
namespace THEONEEAD.Application.Features.Forum.Queries.ObterContextoForumConteudo;

public sealed record ForumConteudoContextoDto(
    int ConteudoId,
    string TituloConteudo,
    int DisciplinaEadId,
    string NomeDisciplina,
    int CursoEadId,
    string NomeCurso,
    int CursoAcademicoId);

public sealed record ObterContextoForumConteudoQuery(int ConteudoId) : IRequest<ForumConteudoContextoDto>;

public sealed class ObterContextoForumConteudoQueryHandler : IRequestHandler<ObterContextoForumConteudoQuery, ForumConteudoContextoDto>
{
    private readonly IConteudoRepository _conteudos;
    private readonly IDisciplinaEadRepository _disciplinas;
    private readonly ICursoEadRepository _cursosEad;

    public ObterContextoForumConteudoQueryHandler(
        IConteudoRepository conteudos,
        IDisciplinaEadRepository disciplinas,
        ICursoEadRepository cursosEad)
    {
        _conteudos = conteudos;
        _disciplinas = disciplinas;
        _cursosEad = cursosEad;
    }

    public async Task<ForumConteudoContextoDto> Handle(ObterContextoForumConteudoQuery request, CancellationToken cancellationToken)
    {
        var conteudo = await _conteudos.ObterPorIdAsync(request.ConteudoId, cancellationToken)
                       ?? throw new NotFoundException("Conteúdo não encontrado.");

        var disciplina = await _disciplinas.ObterPorIdAsync(conteudo.DisciplinaEadId, cancellationToken)
                         ?? throw new NotFoundException("Disciplina não encontrada.");

        var curso = await _cursosEad.ObterPorIdAsync(disciplina.CursoEadId, cancellationToken)
                    ?? throw new NotFoundException("Curso EAD não encontrado.");

        return new ForumConteudoContextoDto(
            conteudo.Id,
            conteudo.Titulo,
            disciplina.Id,
            disciplina.Nome,
            curso.Id,
            curso.Nome,
            curso.CursoId);
    }
}
