namespace HttpResponseHandler.Exceptions;

public class HttpResponseException : Exception
{
    public int StatusCode { get; set; }
    public string StatusName { get; set; }
    public string RequestUrl { get; set; }
    public DateTime Timestamp { get; set; }

    public HttpResponseException(
        int statusCode,
        string statusName,
        string requestUrl,
        string message)
        : base(message)
    {
        StatusCode = statusCode;
        StatusName = statusName;
        RequestUrl = requestUrl;
        Timestamp = DateTime.Now;
    }
}

public class ClientErrorException : HttpResponseException
{
    public ClientErrorException(
        int code, string name, string url, string message)
        : base(code, name, url, message)
    {
    }
}

public class ServerErrorException : HttpResponseException
{
    public ServerErrorException(
        int code, string name, string url, string message)
        : base(code, name, url, message)
    {
    }
}

public class RedirectionException : HttpResponseException
{
    public string RedirectUrl { get; set; }

    public RedirectionException(
        int code,
        string name,
        string url,
        string redirectUrl,
        string message)
        : base(code, name, url, message)
    {
        RedirectUrl = redirectUrl;
    }
}