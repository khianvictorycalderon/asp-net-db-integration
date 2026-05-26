namespace asp_net_db_integration.Extensions;

public static class CorsExtension
{
    public const string PolicyName = "ApiCors";

    public static IServiceCollection AddApiCors(
        this IServiceCollection services)
    {
        var origins = Environment.GetEnvironmentVariable("ALLOWED_HOSTS")
            ?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            ?? Array.Empty<string>();

        services.AddCors(options =>
        {
            options.AddPolicy(PolicyName, policy =>
            {
                if (origins.Length > 0)
                {
                    policy.WithOrigins(origins);
                } else
                {
                    throw new InvalidOperationException("ALLOWED_HOSTS is empty!");
                }

                policy
                    .AllowAnyMethod()
                    .AllowAnyHeader();
            });
        });

        return services;
    }

    public static IApplicationBuilder UseApiCors(
        this IApplicationBuilder app)
    {
        return app.UseCors(PolicyName);
    }
}