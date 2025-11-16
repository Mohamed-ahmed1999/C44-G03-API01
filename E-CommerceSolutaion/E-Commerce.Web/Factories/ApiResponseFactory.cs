using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Web.Factories
{
    public class ApiResponseFactory
    {
        public static IActionResult GenerateApiValidationResponse(ActionContext actionContext)
        {
            var errors = actionContext.ModelState
                                    .Where(e => e.Value.Errors.Count > 0)
                                    .ToDictionary(x => x.Key, x => x.Value.Errors.Select(x => x.ErrorMessage));
            var problem = new ProblemDetails()
            {
                Title = " validation errors",
                Detail = "One or more validation errors occurred.",
                Status = StatusCodes.Status400BadRequest,
                Extensions = { { "Errors", errors } }
            };
            return new BadRequestObjectResult(problem);

        }
    }
}
