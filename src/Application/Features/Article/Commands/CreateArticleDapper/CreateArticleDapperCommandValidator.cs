using FluentValidation;

namespace AuthService.Application.Features.Article.Commands.CreateArticleDapper
{
    public class CreateArticleDapperCommandValidator : AbstractValidator<CreateArticleDapperCommand>
    {
        public CreateArticleDapperCommandValidator()
        {
            RuleFor(x => x.Title).NotEmpty().MinimumLength(3).MaximumLength(200);
            RuleFor(x => x.AuthorEmail).NotEmpty().EmailAddress().MaximumLength(128);
        }
    }
}
