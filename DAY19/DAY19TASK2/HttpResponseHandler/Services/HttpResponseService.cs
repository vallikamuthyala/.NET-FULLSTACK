using HttpResponseHandler.Models;
using HttpResponseHandler.Exceptions;

namespace HttpResponseHandler.Services;

public class HttpResponseService
{
    private static int totalRequests = 0;
    private static int successfulResponses = 0;
    private static int redirectionResponses = 0;
    private static int clientErrors = 0;
    private static int serverErrors = 0;

    private readonly List<string> requestHistory = new();

    private readonly string redirectUrl = "/api/v2/profile";

    // Process every request and maintain statistics
    public ApiResponse? ProcessRequest(int statusCode, string url)
    {
        totalRequests++;

        if (statusCode >= 200 && statusCode < 300)
            successfulResponses++;
        else if (statusCode >= 300 && statusCode < 400)
            redirectionResponses++;
        else if (statusCode >= 400 && statusCode < 500)
            clientErrors++;
        else if (statusCode >= 500 && statusCode < 600)
            serverErrors++;

        try
        {
            ApiResponse? response = HandleResponse(statusCode, url);

            requestHistory.Add(
                $"{DateTime.Now}: {statusCode} - {url} - Success/Response"
            );

            return response;
        }
        catch (Exception ex)
        {
            requestHistory.Add(
                $"{DateTime.Now}: {statusCode} - {url} - {ex.GetType().Name}"
            );

            throw;
        }
    }

    // Handle HTTP status codes
    public ApiResponse? HandleResponse(int statusCode, string url)
    {
        string name = GetStatusName(statusCode);

        switch (statusCode)
        {
            // Successful responses
            case 200:
                return CreateResponse(200, "OK", "Request processed successfully.", new { Result = "Success" });

            case 201:
                return CreateResponse(201, "Created", "Resource created successfully.", new { Id = 101 });

            case 202:
                return CreateResponse(202, "Accepted", "Request accepted for processing.", null);

            case 204:
                return CreateResponse(204, "No Content", "Request successful. No content available.", null);

            // 304 is a cache response, not an exception
            case 304:
                return CreateResponse(304, "Not Modified", "Cached resource reused.", new { Cached = true });

            // Redirection responses
            case 301:
                throw new MovedPermanentlyException(url, redirectUrl);

            case 302:
                throw new FoundRedirectException(url, redirectUrl);

            case 303:
                throw new SeeOtherException(url, redirectUrl);

            case 307:
                throw new TemporaryRedirectException(url, redirectUrl);

            case 308:
                throw new PermanentRedirectException(url, redirectUrl);

            // Client errors
            case 400:
                throw new BadRequestException(url);

            case 401:
                throw new UnauthorizedException(url);

            case 403:
                throw new ForbiddenException(url);

            case 404:
                throw new NotFoundException(url);

            case 405:
                throw new MethodNotAllowedException(url);

            case 408:
                throw new RequestTimeoutException(url);

            case 409:
                throw new ConflictException(url);

            case 422:
                throw new UnprocessableContentException(url);

            case 429:
                throw new TooManyRequestsException(url);

            // Server errors
            case 500:
                throw new InternalServerErrorException(url);

            case 501:
                throw new HttpResponseHandler.Exceptions.NotImplementedException(url);

            case 502:
                throw new BadGatewayException(url);

            case 503:
                throw new ServiceUnavailableException(url);

            case 504:
                throw new GatewayTimeoutException(url);

            default:
                throw new ArgumentOutOfRangeException(
                    nameof(statusCode),
                    "Unsupported HTTP status code."
                );
        }
    }

    // Create successful response record
    private ApiResponse CreateResponse(
        int code,
        string name,
        string message,
        object? data)
    {
        return new ApiResponse(
            code,
            name,
            message,
            data,
            DateTime.Now
        );
    }

    // Get status name
    private string GetStatusName(int code)
    {
        return code switch
        {
            200 => "OK",
            201 => "Created",
            202 => "Accepted",
            204 => "No Content",
            301 => "Moved Permanently",
            302 => "Found",
            303 => "See Other",
            304 => "Not Modified",
            307 => "Temporary Redirect",
            308 => "Permanent Redirect",
            400 => "Bad Request",
            401 => "Unauthorized",
            403 => "Forbidden",
            404 => "Not Found",
            405 => "Method Not Allowed",
            408 => "Request Timeout",
            409 => "Conflict",
            422 => "Unprocessable Content",
            429 => "Too Many Requests",
            500 => "Internal Server Error",
            501 => "Not Implemented",
            502 => "Bad Gateway",
            503 => "Service Unavailable",
            504 => "Gateway Timeout",
            _ => "Unknown"
        };
    }

    // Request validation demonstration
    public void ValidateRequest(bool isValid, string url)
    {
        if (!isValid)
            throw new BadRequestException(url);
    }

    // Authentication demonstration
    public void AuthenticateUser(bool hasToken, string url)
    {
        if (!hasToken)
            throw new UnauthorizedException(url);
    }

    // Authorization demonstration
    public void AuthorizeUser(bool isAdmin, string url)
    {
        if (!isAdmin)
            throw new ForbiddenException(url);
    }

    // Resource search demonstration
    public void FindResource(bool exists, string url)
    {
        if (!exists)
            throw new NotFoundException(url);
    }

    // Redirection demonstration
    public void RedirectRequest(string url, string newUrl)
    {
        throw new MovedPermanentlyException(url, newUrl);
    }

    // Display response
    public void DisplayResponse(ApiResponse response)
    {
        Console.WriteLine("\n================================");
        Console.WriteLine("          HTTP RESPONSE");
        Console.WriteLine("================================");

        Console.WriteLine(response.ToString());
        Console.WriteLine("================================");
    }

    // Request history
    public void DisplayRequestHistory()
    {
        Console.WriteLine("\n========== REQUEST HISTORY ==========");

        if (requestHistory.Count == 0)
        {
            Console.WriteLine("No requests processed.");
            return;
        }

        foreach (string request in requestHistory)
        {
            Console.WriteLine(request);
        }
    }

    // Named tuple statistics
    public (
        int TotalRequests,
        int SuccessfulResponses,
        int RedirectionResponses,
        int ClientErrors,
        int ServerErrors
    ) GetResponseStatistics()
    {
        return (
            totalRequests,
            successfulResponses,
            redirectionResponses,
            clientErrors,
            serverErrors
        );
    }
}