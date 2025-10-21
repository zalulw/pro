namespace Solution.Api.Configurations;

public static class DIConfigurations
{
    public static WebApplicationBuilder ConfigureDI(this WebApplicationBuilder builder)
    {
        builder.Services.AddTransient<ITalismanService, TalismanService>();
        builder.Services.AddTransient<IValidatorInterceptor, FluentValidationInterceptor>();
        builder.Services.AddHttpContextAccessor();
        return builder;
    }
}
