using System;
using Serilog.Context;

namespace SupplyHub.Api.Infrastructure;

public sealed class CorrelationIdMiddleware(RequestDelegate next)
{
    public const string HeaderName = "X-Correlation-ID";

    public async Task InvokeAsync(HttpContext context)
    {
        // 1. Reuse the caller's ID if they sent one (e.g. the React app or another service), else create one
        var correlationId = context.Request.Headers[HeaderName].FirstOrDefault()
                            ?? Guid.NewGuid().ToString("N")[..12];

        // 2. Make ASP.NET Core use it as the request's identifier
        context.TraceIdentifier = correlationId;

        // 3. Send it back so the caller can quote it to support
        context.Response.Headers[HeaderName] = correlationId;

        // 4. Attach it to EVERY log line written during this request
        using (LogContext.PushProperty("CorrelationId", correlationId))
        {
            await next(context);   // ← the same "next" as in Lesson 1
        }
    }
}

