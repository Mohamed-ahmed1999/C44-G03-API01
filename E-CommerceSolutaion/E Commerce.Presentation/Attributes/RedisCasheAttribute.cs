using E_Commerce.Services.Abstraction;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Presentation.Attributes
{
    internal class RedisCasheAttribute : ActionFilterAttribute
    {
        private readonly int _durationInMin;

        public RedisCasheAttribute(int DurationInMin = 5)
        {
            _durationInMin = DurationInMin;
        }
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var casheService = context.HttpContext.RequestServices.GetRequiredService<ICasheService>();

            var CasheKey = CreateCasheKey(context.HttpContext.Request);

            var casheValue = await casheService.GetAsync(CasheKey);
            if (casheValue is not null)
            {
                context.Result = new ContentResult()
                {
                    Content = casheValue,
                    ContentType = "application/Json",
                    StatusCode = StatusCodes.Status200OK
                };

                return;
            }

            var ExecutedContext = await next.Invoke();
            if (ExecutedContext.Result is OkObjectResult result)
            {
                await casheService.SetAsync(CasheKey, result.Value, TimeSpan.FromMinutes(_durationInMin));
            }

        }

        private string CreateCasheKey(HttpRequest request)
        {
             StringBuilder Key = new StringBuilder();
            Key.Append(request.Path);
            foreach (var item in request.Query.OrderBy(X => X.Key))
            {
                Key.Append($"|{item.Key}-{item.Value}");
            }
            return Key.ToString();

        }
    }
}
