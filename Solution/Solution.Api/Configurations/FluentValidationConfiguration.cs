using FluentValidation.AspNetCore;

namespace Solution.Api.Configurations;

public static class FluentValidationConfiguration
{
    public static WebApplicationBuilder ConfigureFluentValidation(this WebApplicationBuilder builder)
    {
        builder.Services.AddFluentValidationAutoValidation(options =>
        {
            options.DisableDataAnnotationsValidation = true;
        });

        builder.Services.AddFluentValidationClientsideAdapters();
        builder.Services.AddValidatorsFromAssembly(typeof(Solution.Validations.AssemblyReference).Assembly);

        return builder;
    }
}
