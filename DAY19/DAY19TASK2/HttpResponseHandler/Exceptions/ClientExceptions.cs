namespace HttpResponseHandler.Exceptions;

public class BadRequestException : ClientErrorException
{
    public BadRequestException(string url)
        : base(400, "Bad Request", url, "Invalid request data.")
    {
    }
}

public class UnauthorizedException : ClientErrorException
{
    public UnauthorizedException(string url)
        : base(401, "Unauthorized", url, "Authentication token is missing or invalid.")
    {
    }
}

public class ForbiddenException : ClientErrorException
{
    public ForbiddenException(string url)
        : base(403, "Forbidden", url, "You do not have permission to access this resource.")
    {
    }
}

public class NotFoundException : ClientErrorException
{
    public NotFoundException(string url)
        : base(404, "Not Found", url, "Requested resource does not exist.")
    {
    }
}

public class MethodNotAllowedException : ClientErrorException
{
    public MethodNotAllowedException(string url)
        : base(405, "Method Not Allowed", url, "Unsupported HTTP request method.")
    {
    }
}

public class RequestTimeoutException : ClientErrorException
{
    public RequestTimeoutException(string url)
        : base(408, "Request Timeout", url, "Request timed out.")
    {
    }
}

public class ConflictException : ClientErrorException
{
    public ConflictException(string url)
        : base(409, "Conflict", url, "Resource already exists.")
    {
    }
}

public class UnprocessableContentException : ClientErrorException
{
    public UnprocessableContentException(string url)
        : base(422, "Unprocessable Content", url, "Invalid field values.")
    {
    }
}

public class TooManyRequestsException : ClientErrorException
{
    public TooManyRequestsException(string url)
        : base(429, "Too Many Requests", url, "Request limit exceeded.")
    {
    }
}