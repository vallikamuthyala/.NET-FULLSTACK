using HttpResponseHandler.Services;
using HttpResponseHandler.Exceptions;
using HttpResponseHandler.Models;

namespace HttpResponseHandler;

class Program
{
    static HttpResponseService service = new HttpResponseService();

    static void Main(string[] args)
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("       HTTP RESPONSE HANDLING SYSTEM");
            Console.WriteLine("========================================");

            Console.WriteLine("1. Simulate Successful Response");
            Console.WriteLine("2. Simulate Redirection Response");
            Console.WriteLine("3. Simulate Client-Side Error");
            Console.WriteLine("4. Simulate Server-Side Error");
            Console.WriteLine("5. Enter Custom HTTP Status Code");
            Console.WriteLine("6. Display Request History");
            Console.WriteLine("7. Display Response Statistics");
            Console.WriteLine("8. Exit");

            Console.Write("\nEnter your choice: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    SimulateCategory(
                        "SUCCESSFUL RESPONSE",
                        new[] { 200, 201, 202, 204 });
                    break;

                case "2":
                    SimulateCategory(
                        "REDIRECTION RESPONSE",
                        new[] { 301, 302, 303, 304, 307, 308 });
                    break;

                case "3":
                    SimulateCategory(
                        "CLIENT-SIDE ERROR",
                        new[] { 400, 401, 403, 404, 405, 408, 409, 422, 429 });
                    break;

                case "4":
                    SimulateCategory(
                        "SERVER-SIDE ERROR",
                        new[] { 500, 501, 502, 503, 504 });
                    break;

                case "5":
                    Console.Write("\nEnter HTTP Status Code: ");

                    if (int.TryParse(Console.ReadLine(), out int code))
                    {
                        ProcessStatus(code);
                    }
                    else
                    {
                        Console.WriteLine("Please enter a valid integer.");
                    }

                    break;

                case "6":
                    service.DisplayRequestHistory();
                    break;

                case "7":
                    DisplayStatistics();
                    break;

                case "8":
                    Console.WriteLine("Thank you for using HTTP Response Handler!");
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid menu choice. Select 1 to 8.");
                    break;
            }
        }
    }

    // ==========================================
    // SIMULATE STATUS CODE CATEGORY
    // ==========================================

    static void SimulateCategory(string title, int[] codes)
    {
        Console.WriteLine($"\n========== {title} ==========");

        Console.WriteLine("Available Status Codes:");

        foreach (int code in codes)
        {
            Console.WriteLine(code);
        }

        Console.Write("\nEnter Status Code: ");

        if (!int.TryParse(Console.ReadLine(), out int statusCode))
        {
            Console.WriteLine("Invalid status code.");
            return;
        }

        if (!codes.Contains(statusCode))
        {
            Console.WriteLine("Please select a status code from the displayed category.");
            return;
        }

        ProcessStatus(statusCode);
    }

    // ==========================================
    // PROCESS HTTP RESPONSE
    // ==========================================

    static void ProcessStatus(int statusCode)
    {
        string url = GetRequestUrl(statusCode);

        try
        {
            Console.WriteLine("\nProcessing HTTP Request...");

            ApiResponse? response = service.ProcessRequest(
                statusCode,
                url
            );

            if (response != null)
            {
                service.DisplayResponse(response);
            }
        }

        // Exception filter: Authentication error
        catch (UnauthorizedException ex) when (ex.StatusCode == 401)
        {
            DisplayError("AUTHENTICATION ERROR", ex);
        }

        // Exception filter: Rate limit error
        catch (TooManyRequestsException ex) when (ex.StatusCode == 429)
        {
            DisplayError("RATE LIMIT ERROR", ex);
        }

        // Exception filter: Temporary server failure
        catch (ServiceUnavailableException ex) when (ex.StatusCode == 503)
        {
            DisplayError("SERVICE UNAVAILABLE", ex);
        }

        // Exception filter: Gateway timeout
        catch (GatewayTimeoutException ex) when (ex.StatusCode == 504)
        {
            DisplayError("GATEWAY TIMEOUT", ex);
        }

        // Other client-side custom exceptions
        catch (BadRequestException ex)
        {
            DisplayError("CLIENT-SIDE ERROR", ex);
        }
        catch (ForbiddenException ex)
        {
            DisplayError("CLIENT-SIDE ERROR", ex);
        }
        catch (NotFoundException ex)
        {
            DisplayError("CLIENT-SIDE ERROR", ex);
        }
        catch (MethodNotAllowedException ex)
        {
            DisplayError("CLIENT-SIDE ERROR", ex);
        }
        catch (RequestTimeoutException ex)
        {
            DisplayError("CLIENT-SIDE ERROR", ex);
        }
        catch (ConflictException ex)
        {
            DisplayError("CLIENT-SIDE ERROR", ex);
        }
        catch (UnprocessableContentException ex)
        {
            DisplayError("CLIENT-SIDE ERROR", ex);
        }

        // Redirection exceptions
        catch (RedirectionException ex)
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("       REDIRECTION RESPONSE");
            Console.WriteLine("========================================");

            Console.WriteLine("Original URL: " + ex.RequestUrl);
            Console.WriteLine("Status Code: " + ex.StatusCode);
            Console.WriteLine("Status Name: " + ex.StatusName);
            Console.WriteLine("Redirect URL: " + ex.RedirectUrl);
            Console.WriteLine("Message: " + ex.Message);

            if (ex.StatusCode == 307 || ex.StatusCode == 308)
            {
                Console.WriteLine("HTTP Method: Preserved");
            }
        }

        // Client error parent exception
        catch (ClientErrorException ex)
        {
            DisplayError("CLIENT ERROR", ex);
        }

        // Server error parent exception
        catch (ServerErrorException ex)
        {
            DisplayError("SERVER ERROR", ex);
        }

        // Base HTTP exception
        catch (HttpResponseException ex)
        {
            DisplayError("HTTP RESPONSE ERROR", ex);
        }

        // Unsupported status code and other errors
        catch (Exception ex)
        {
            Console.WriteLine("\nUnexpected Error: " + ex.Message);
        }

        finally
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("Request execution completed.");
            Console.WriteLine("Timestamp: " + DateTime.Now);

            var statistics = service.GetResponseStatistics();

            Console.WriteLine(
                "Total Processed Requests: " +
                statistics.TotalRequests
            );

            Console.WriteLine("========================================");
        }
    }

    // ==========================================
    // DISPLAY ERROR DETAILS
    // ==========================================

    static void DisplayError(string title, HttpResponseException ex)
    {
        Console.WriteLine("\n========================================");
        Console.WriteLine(title);
        Console.WriteLine("========================================");

        Console.WriteLine("Request URL: " + ex.RequestUrl);
        Console.WriteLine("Status Code: " + ex.StatusCode);
        Console.WriteLine("Status Name: " + ex.StatusName);
        Console.WriteLine("Exception: " + ex.GetType().Name);
        Console.WriteLine("Message: " + ex.Message);
        Console.WriteLine("Timestamp: " + ex.Timestamp);
    }

    // ==========================================
    // REQUEST URL
    // ==========================================

    static string GetRequestUrl(int statusCode)
    {
        return statusCode switch
        {
            401 => "/api/login",
            403 => "/api/admin/dashboard",
            404 => "/api/resources",
            409 => "/api/register",
            422 => "/api/registration",
            429 => "/api/requests",
            500 => "/api/database",
            503 => "/api/reports",
            504 => "/api/gateway",
            301 => "/api/v1/profile",
            302 => "/api/old-resource",
            303 => "/api/submit",
            307 => "/api/v1/data",
            308 => "/api/v1/account",
            _ => "/api/profile"
        };
    }

    // ==========================================
    // DISPLAY RESPONSE STATISTICS
    // ==========================================

    static void DisplayStatistics()
    {
        var statistics = service.GetResponseStatistics();

        Console.WriteLine("\n========================================");
        Console.WriteLine("          RESPONSE STATISTICS");
        Console.WriteLine("========================================");

        Console.WriteLine("Total Requests: " +
            statistics.TotalRequests);

        Console.WriteLine("Successful Responses: " +
            statistics.SuccessfulResponses);

        Console.WriteLine("Redirection Responses: " +
            statistics.RedirectionResponses);

        Console.WriteLine("Client-Side Errors: " +
            statistics.ClientErrors);

        Console.WriteLine("Server-Side Errors: " +
            statistics.ServerErrors);

        // Tuple deconstruction
        var (total, success, redirect, client, server) = statistics;

        Console.WriteLine("\nTuple Deconstruction:");

        Console.WriteLine(
            $"Total: {total}, Success: {success}, " +
            $"Redirect: {redirect}, Client Errors: {client}, " +
            $"Server Errors: {server}"
        );
    }
}