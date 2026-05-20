using System.Diagnostics;
using Paschoalotto.Debts.Domain.ValueObjects;

namespace Paschoalotto.Debts.Api.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var method = context.Request.Method;
        var path = context.Request.Path.Value ?? string.Empty;

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();
            var cpf = ExtractCpfFromPath(path);
            var maskedCpf = MaskCpf(cpf);

            _logger.LogInformation(
                "HTTP {Method} {Path} responded {StatusCode} in {ElapsedMs}ms Cpf={MaskedCpf}",
                method,
                path,
                context.Response.StatusCode,
                stopwatch.ElapsedMilliseconds,
                maskedCpf);
        }
    }

    private static string? ExtractCpfFromPath(string path)
    {
        const string prefix = "/api/v1/debts/";
        if (!path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            return null;

        return path[prefix.Length..].TrimEnd('/');
    }

    private static string MaskCpf(string? cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf))
            return "N/A";

        try
        {
            return Cpf.Create(cpf).ToMasked();
        }
        catch
        {
            return "***.***.***-**";
        }
    }
}
