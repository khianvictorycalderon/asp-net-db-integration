namespace asp_net_db_integration.Extensions;

public static class CorsExtension
{
    public const string PolicyName = "ApiCors";

    public static IServiceCollection AddApiCors(this IServiceCollection services)
    {
        var origins = Environment.GetEnvironmentVariable("CORS_ALLOWED_ORIGINS")
            ?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            ?? throw new InvalidOperationException("CORS_ALLOWED_ORIGINS is not configured or empty.");

        services.AddCors(options =>
        {
            options.AddPolicy(PolicyName, policy =>
            {
                policy
                    .WithOrigins(origins)
                    .WithMethods("GET", "POST", "PUT", "DELETE", "PATCH")
                    .AllowAnyHeader();
            });
        });

        return services;
    }

    public static IApplicationBuilder UseApiCors(this IApplicationBuilder app)
    {
        return app.UseCors(PolicyName);
    }
}