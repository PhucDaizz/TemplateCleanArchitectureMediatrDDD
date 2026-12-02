using FluentValidation;

namespace AuthService.Application.Features.Article.Queries.GetPublishedArticles
{
    public class GetPublishedArticlesQueryValidator : AbstractValidator<GetPublishedArticlesQuery>
    {
        public GetPublishedArticlesQueryValidator()
        {
            RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(1);
            RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
            RuleFor(x => x.SearchTerm).MaximumLength(100);
        }
    }
}
