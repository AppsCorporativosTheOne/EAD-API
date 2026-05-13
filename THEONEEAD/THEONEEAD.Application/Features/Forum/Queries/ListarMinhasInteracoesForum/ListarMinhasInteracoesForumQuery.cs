using MediatR;
using THEONEEAD.Application.Common.Interfaces;
using THEONEEAD.Application.Contracts.Repositories;
using THEONEEAD.Domain.Entities;
using THEONEEAD.Domain.Enums;

namespace THEONEEAD.Application.Features.Forum.Queries.ListarMinhasInteracoesForum;

public sealed record ForumMinhaInteracaoItemDto(
    string ThreadId,
    string Tipo,
    int ReferenciaId,
    string Mensagem,
    DateTime CriadoEm,
    int RespostasCount,
    int? CursoEadId,
    string? NomeCurso,
    int? DisciplinaEadId,
    string? NomeDisciplina,
    int? ConteudoId,
    string? TituloConteudo);

public sealed record ListarMinhasInteracoesForumQuery(int Limite) : IRequest<IReadOnlyList<ForumMinhaInteracaoItemDto>>;

public sealed class ListarMinhasInteracoesForumQueryHandler : IRequestHandler<ListarMinhasInteracoesForumQuery, IReadOnlyList<ForumMinhaInteracaoItemDto>>
{
    private readonly ICurrentUserService _currentUser;
    private readonly IForumRepository _forum;
    private readonly IConteudoRepository _conteudos;
    private readonly IDisciplinaEadRepository _disciplinas;
    private readonly ICursoEadRepository _cursosEad;

    public ListarMinhasInteracoesForumQueryHandler(
        ICurrentUserService currentUser,
        IForumRepository forum,
        IConteudoRepository conteudos,
        IDisciplinaEadRepository disciplinas,
        ICursoEadRepository cursosEad)
    {
        _currentUser = currentUser;
        _forum = forum;
        _conteudos = conteudos;
        _disciplinas = disciplinas;
        _cursosEad = cursosEad;
    }

    public async Task<IReadOnlyList<ForumMinhaInteracaoItemDto>> Handle(ListarMinhasInteracoesForumQuery request, CancellationToken cancellationToken)
    {
        var limite = request.Limite <= 0 ? 50 : request.Limite;
        var threads = await _forum.ListarMinhasInteracoesAsync(_currentUser.EstudanteId, _currentUser.LoginEmail, limite, cancellationToken);

        var cacheConteudo = new Dictionary<int, Conteudo?>();
        var cacheDisciplina = new Dictionary<int, DisciplinaEad?>();
        var cacheCurso = new Dictionary<int, CursoEad?>();

        var list = new List<ForumMinhaInteracaoItemDto>();
        foreach (var t in threads)
        {
            if (string.IsNullOrEmpty(t.Id))
                continue;

            int? cursoEadId = null;
            string? nomeCurso = null;
            int? disciplinaEadId = null;
            string? nomeDisciplina = null;
            int? conteudoId = null;
            string? tituloConteudo = null;

            if (t.Tipo == ForumTipoReferencia.Conteudo)
            {
                conteudoId = t.ReferenciaId;
                if (!cacheConteudo.TryGetValue(t.ReferenciaId, out var conteudo))
                {
                    conteudo = await _conteudos.ObterPorIdAsync(t.ReferenciaId, cancellationToken);
                    cacheConteudo[t.ReferenciaId] = conteudo;
                }

                tituloConteudo = conteudo?.Titulo;
                if (conteudo is not null)
                {
                    if (!cacheDisciplina.TryGetValue(conteudo.DisciplinaEadId, out var disc))
                    {
                        disc = await _disciplinas.ObterPorIdAsync(conteudo.DisciplinaEadId, cancellationToken);
                        cacheDisciplina[conteudo.DisciplinaEadId] = disc;
                    }

                    disciplinaEadId = disc?.Id;
                    nomeDisciplina = disc?.Nome;
                    if (disc is not null)
                    {
                        if (!cacheCurso.TryGetValue(disc.CursoEadId, out var curso))
                        {
                            curso = await _cursosEad.ObterPorIdAsync(disc.CursoEadId, cancellationToken);
                            cacheCurso[disc.CursoEadId] = curso;
                        }

                        cursoEadId = curso?.Id;
                        nomeCurso = curso?.Nome;
                    }
                }
            }
            else if (t.Tipo == ForumTipoReferencia.Disciplina)
            {
                disciplinaEadId = t.ReferenciaId;
                if (!cacheDisciplina.TryGetValue(t.ReferenciaId, out var disc))
                {
                    disc = await _disciplinas.ObterPorIdAsync(t.ReferenciaId, cancellationToken);
                    cacheDisciplina[t.ReferenciaId] = disc;
                }

                nomeDisciplina = disc?.Nome;
                if (disc is not null)
                {
                    if (!cacheCurso.TryGetValue(disc.CursoEadId, out var curso))
                    {
                        curso = await _cursosEad.ObterPorIdAsync(disc.CursoEadId, cancellationToken);
                        cacheCurso[disc.CursoEadId] = curso;
                    }

                    cursoEadId = curso?.Id;
                    nomeCurso = curso?.Nome;
                }
            }

            list.Add(new ForumMinhaInteracaoItemDto(
                t.Id,
                t.Tipo.ToString().ToLowerInvariant(),
                t.ReferenciaId,
                t.Mensagem,
                t.CriadoEm,
                t.Respostas.Count,
                cursoEadId,
                nomeCurso,
                disciplinaEadId,
                nomeDisciplina,
                conteudoId,
                tituloConteudo));
        }

        return list;
    }
}
