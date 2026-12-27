using CurexMind.API.Abstractions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace CurexMind.API.Extentions
{
    public static class ResultExtention
    {
        public static ObjectResult ToProblem(this Result result)
        {
            if (result.IsSuccess)
                throw new InvalidOperationException("Cannot convert a success result to a problem response.");

            var statusCode = result.Error.StatusCode > 0
                ? result.Error.StatusCode
                : StatusCodes.Status400BadRequest;

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = ReasonPhrases.GetReasonPhrase(statusCode),
                Detail = result.Error.Message,
                Type = $"https://httpstatuses.com/{statusCode}"
            };

            problemDetails.Extensions["errors"] = new[] { result.Error };

            return new ObjectResult(problemDetails)
            {
                StatusCode = statusCode
            };
        }
    }
}
