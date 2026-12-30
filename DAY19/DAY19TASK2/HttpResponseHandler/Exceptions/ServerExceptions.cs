namespace HttpResponseHandler.Exceptions;

public class InternalServerErrorException : ServerErrorException
{
    public InternalServerErrorException(string url)
        : base(500, "Internal Server Error", url, "Unexpected server failure.")
    {
    }
}

public class NotImplementedException : ServerErrorException
{
    public NotImplementedException(string url)
        : base(501, "Not Implemented", url, "Requested functionality is not supported.")
    {
    }
}

public class BadGatewayException : ServerErrorException
{
    public BadGatewayException(string url)
        : base(502, "Bad Gateway", url, "Invalid response from upstream server.")
    {
    }
}

public class ServiceUnavailableException : ServerErrorException
{
    public ServiceUnavailableException(string url)
        : base(503, "Service Unavailable", url, "Server is temporarily unavailable.")
    {
    }
}

public class GatewayTimeoutException : ServerErrorException
{
    public GatewayTimeoutException(string url)
        : base(504, "Gateway Timeout", url, "Upstream server response timeout.")
    {
    }
}