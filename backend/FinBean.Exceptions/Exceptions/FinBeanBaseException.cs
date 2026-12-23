using System.Net;
using Microsoft.AspNetCore.Mvc;

namespace FinBean.Exceptions.Exceptions;
// TODO AUTH EXCEPTIOn
public class FinBeanBaseException: Exception
{
    private readonly HttpStatusCode _statusCode;
    private readonly string _title;
    
    
    public FinBeanBaseException(HttpStatusCode statusCode, string title, string detail): base(detail)
    {
        _statusCode = statusCode;
        _title = title;
    }

    public ProblemDetails ToProblemDetails()
    {
        var result = new ProblemDetails
        {
            Title = _title,
            Detail = Message,
            Status = ((int)_statusCode),
            Type = $"https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Status/{(int)_statusCode}",
        };
        return result;
    }
}