using FluentValidation;

namespace THEONEEAD.Application.Features.Admin.Queries.ListarUsuariosEad;

public sealed class ListarUsuariosEadQueryValidator : AbstractValidator<ListarUsuariosEadQuery>
{
    public ListarUsuariosEadQueryValidator()
    {
        RuleFor(x => x.Pagina).GreaterThanOrEqualTo(1);
        RuleFor(x => x.TamanhoPagina).InclusiveBetween(1, 100);
    }
}
