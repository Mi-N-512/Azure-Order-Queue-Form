using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
public sealed class StorageErrorFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is StorageConfigurationException)
            context.Result = new ObjectResult(new { error = context.Exception.Message }) { StatusCode = 503 };
        else if (context.Exception is Azure.RequestFailedException || context.Exception is FormatException || context.Exception is ArgumentException)
            context.Result = new ObjectResult(new { error = "Storage operation failed. Check your own connection string, permissions, resource names and input. No credential values are returned." }) { StatusCode = 502 };
        else return;
        context.ExceptionHandled = true;
    }
}
