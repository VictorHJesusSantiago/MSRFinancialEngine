using MSRFinancialEngine.Application.Abstractions;
using MSRFinancialEngine.Application.Auth;
using MSRFinancialEngine.Domain;

namespace MSRFinancialEngine.Api.Middleware;

public class CompanyContextMiddleware
{
    public const string HeaderName = "X-Company-Id";

    private readonly RequestDelegate _next;

    public CompanyContextMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ICompanyContext companyContext, ICurrentUser currentUser)
    {
        if (currentUser.IsAuthenticated && currentUser.MustChangePassword && !IsAllowedDuringPasswordChange(context))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }

        if (currentUser.CompanyId is { } tokenCompanyId)
        {
            companyContext.SetCompany(tokenCompanyId);
        }
        else if (currentUser.Role == UserRole.Admin
                 && context.Request.Headers.TryGetValue(HeaderName, out var value)
                 && Guid.TryParse(value.ToString(), out var requestedCompanyId))
        {
            companyContext.SetCompany(requestedCompanyId);
        }
        else if (currentUser.IsAuthenticated && currentUser.Role != UserRole.Admin)
        {
            // A missing tenant claim must never turn the global query filters off.
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }

        await _next(context);
    }

    private static bool IsAllowedDuringPasswordChange(HttpContext context)
    {
        var path = context.Request.Path;
        return (path == "/api/auth/login" && HttpMethods.IsPost(context.Request.Method))
            || (path == "/api/auth/change-password" && HttpMethods.IsPost(context.Request.Method))
            || (path == "/api/auth/logout" && HttpMethods.IsPost(context.Request.Method))
            || (path == "/api/auth/refresh" && HttpMethods.IsPost(context.Request.Method))
            || (path == "/api/auth/me" && HttpMethods.IsGet(context.Request.Method))
            || (path == "/health" && HttpMethods.IsGet(context.Request.Method))
            || path.StartsWithSegments("/swagger");
    }
}
