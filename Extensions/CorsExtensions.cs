namespace asp_net_db_integration.Extensions;

public static class CorsExtension
{
    public const string PolicyName = "ApiCors";

    public static IServiceCollection AddApiCors(this IServiceCollection services, IConfiguration configuration)
    {
        var origins = configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? [];

        services.AddCors(options =>
        {
            options.AddPolicy(PolicyName, policy =>
            {
                policy.WithOrigins(origins)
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