namespace HttpResponseHandler.Exceptions;

public class MovedPermanentlyException : RedirectionException
{
    public MovedPermanentlyException(string url, string redirectUrl)
        : base(301, "Moved Permanently", url, redirectUrl,
            "The requested resource has moved permanently.")
    {
    }
}

public class FoundRedirectException : RedirectionException
{
    public FoundRedirectException(string url, string redirectUrl)
        : base(302, "Found", url, redirectUrl,
            "The requested resource was found at another location.")
    {
    }
}

public class SeeOtherException : RedirectionException
{
    public SeeOtherException(string url, string redirectUrl)
        : base(303, "See Other", url, redirectUrl,
            "See another resource.")
    {
    }
}

public class TemporaryRedirectException : RedirectionException
{
    public TemporaryRedirectException(string url, string redirectUrl)
        : base(307, "Temporary Redirect", url, redirectUrl,
            "Temporary redirect. HTTP method is preserved.")
    {
    }
}

public class PermanentRedirectException : RedirectionException
{
    public PermanentRedirectException(string url, string redirectUrl)
        : base(308, "Permanent Redirect", url, redirectUrl,
            "Permanent redirect. HTTP method is preserved.")
    {
    }
}