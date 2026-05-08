using FluentValidation;

namespace THEONEEAD.Application.Features.Forum.Commands.PostarForum;
public sealed class PostarForumCommandValidator : AbstractValidator<PostarForumCommand>
{
    public PostarForumCommandValidator()
    {
        RuleFor(x => x.Mensagem).NotEmpty().MaximumLength(8000);
    }
}
