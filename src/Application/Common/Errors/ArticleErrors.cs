using AuthService.Application.Common.Response;

namespace AuthService.Application.Common.Errors
{
    public static class ArticleErrors
    {
        public static Error NotFound(Guid id) =>
            Error.NotFound("Article.NotFound", $"Article with Id {id} was not found.");
    }
}
