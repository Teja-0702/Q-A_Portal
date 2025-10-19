namespace Backend.Bussiness;
using System;
using System.Net;
public class ForbiddenException : Exception
{
    public int StatusCode { get; }

    public ForbiddenException() 
        : this("Access forbidden.", (int)HttpStatusCode.Forbidden) { }

    public ForbiddenException(string message) 
        : this(message, (int)HttpStatusCode.Forbidden) { }

    public ForbiddenException(string message, int statusCode)
        : base(message)
    {
        StatusCode = statusCode;
    }

    public ForbiddenException(string message, Exception innerException)
        : this(message, (int)HttpStatusCode.Forbidden, innerException) { }

    public ForbiddenException(string message, int statusCode, Exception innerException)
        : base(message, innerException)
    {
        StatusCode = statusCode;
    }
}