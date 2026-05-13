namespace THEONEEAD.Infrastructure.Persistence.Mongo;

public sealed class MongoSettings
{
    public string ConnectionString { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = "ead";
    public string ProgressoCollection { get; set; } = "aluno_curso_progresso";
    public string ForumCollection { get; set; } = "forum_threads";
    public string TarefaEntregaCollection { get; set; } = "tarefa_entregas";
    public string CalendarioEventosCollection { get; set; } = "calendario_eventos";
}
