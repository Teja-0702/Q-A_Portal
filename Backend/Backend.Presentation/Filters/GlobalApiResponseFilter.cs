namespace Backend.Presentation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

public class GlobalApiResponseFilter : IAsyncResultFilter
{
    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        // Only handle ObjectResult (i.e., when you return objects from controllers)
        if (context.Result is not ObjectResult objectResult)
        {
            await next();
            return;
        }

        var statusCode = objectResult.StatusCode ?? 200;
        var originalData = objectResult.Value;
        var errorList = new List<string>();

        // Handle error cases (4xx, 5xx)
        if (statusCode >= 400)
        {
            errorList = ExtractErrorList(originalData, statusCode);
            originalData = null; // Clear data for error responses
        }

        // Create wrapped response
        var wrappedResponse = new
        {
            Data = originalData,
            StatusCode = statusCode,
            ErrorList = errorList
        };

        // Replace the result with the wrapped response
        context.Result = new ObjectResult(wrappedResponse)
        {
            StatusCode = statusCode
        };

        await next();
    }

    private static List<string> ExtractErrorList(object? errorData, int statusCode)
    {
        var errors = new List<string>();

        if (errorData is ProblemDetails problemDetails)
        {
            // Add title and detail
            if (!string.IsNullOrEmpty(problemDetails.Title))
                errors.Add(problemDetails.Title);
            if (!string.IsNullOrEmpty(problemDetails.Detail))
                errors.Add(problemDetails.Detail);

            // Handle validation errors (from ModelState)
            if (problemDetails.Extensions.TryGetValue("errors", out var errorsExtension))
            {
                if (errorsExtension is Dictionary<string, object> errorDict)
                {
                    foreach (var kvp in errorDict)
                    {
                        if (kvp.Value is string[] errorArray)
                        {
                            errors.AddRange(errorArray);
                        }
                        else if (kvp.Value is string errorString)
                        {
                            errors.Add(errorString);
                        }
                    }
                }
            }
        }
        else if (errorData is string str)
        {
            errors.Add(str);
        }
        else if (errorData is IEnumerable<string> stringErrors)
        {
            errors.AddRange(stringErrors);
        }
        else if (errorData != null)
        {
            // Try to get a meaningful error message
            var defaultMessage = GetDefaultErrorMessage(statusCode);
            errors.Add(defaultMessage);
        }
        else
        {
            // No error data, just use default message
            var defaultMessage = GetDefaultErrorMessage(statusCode);
            errors.Add(defaultMessage);
        }

        // Ensure we always have at least one error message
        if (!errors.Any())
        {
            errors.Add(GetDefaultErrorMessage(statusCode));
        }

        return errors;
    }

    private static string GetDefaultErrorMessage(int statusCode)
    {
        return statusCode switch
        {
            400 => "Bad Request",
            401 => "Unauthorized",
            403 => "Forbidden",
            404 => "Not Found",
            500 => "Internal Server Error",
            _ => "An error occurred"
        };
    }
}