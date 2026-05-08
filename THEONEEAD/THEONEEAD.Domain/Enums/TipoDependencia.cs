namespace THEONEEAD.Domain.Enums;

/// <summary>
/// Escopo da dependência: entre disciplinas ou entre conteúdos.
/// Regra: o destino só fica acessível quando a origem estiver concluída.
/// </summary>
public enum TipoDependencia
{
    Disciplina = 1,
    Conteudo = 2
}
