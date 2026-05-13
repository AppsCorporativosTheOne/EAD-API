using THEONEEAD.Domain.Enums;

namespace THEONEEAD.Application.Contracts.Repositories;

public interface IForumRepository
{
    Task<IReadOnlyList<ForumMensagemDto>> ListarPorReferenciaAsync(ForumTipoReferencia tipo, int referenciaId, CancellationToken cancellationToken = default);

    Task InserirAsync(ForumMensagemDto mensagem, CancellationToken cancellationToken = default);

    Task AdicionarRespostaAsync(string forumDocumentId, ForumRespostaDto resposta, CancellationToken cancellationToken = default);

    Task<ForumMensagemDto?> ObterPorIdAsync(string id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ForumMensagemDto>> ListarMinhasInteracoesAsync(int? estudanteId, string? loginEmail, int limite, CancellationToken cancellationToken = default);
}

public sealed class ForumMensagemDto
{
    public string? Id { get; set; }
    public ForumTipoReferencia Tipo { get; set; }
    public int ReferenciaId { get; set; }
    public int AlunoId { get; set; }
    public string? AutorLogin { get; set; }
    public string Mensagem { get; set; } = string.Empty;
    public DateTime CriadoEm { get; set; }
    public List<ForumRespostaDto> Respostas { get; set; } = new();
}

public sealed class ForumRespostaDto
{
    public int AlunoId { get; set; }
    public string? AutorLogin { get; set; }
    public string Mensagem { get; set; } = string.Empty;
    public DateTime CriadoEm { get; set; }
}
