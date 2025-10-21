namespace Solution.DesktopApp.Configurations;

public static class ConfigureDI
{
	public static MauiAppBuilder UseDIConfiguration(this MauiAppBuilder builder)
	{
		builder.Services.AddTransient<MainViewModel>();
        builder.Services.AddTransient<TalismanListViewModel>();
        builder.Services.AddTransient<CreateOrEditTalismanViewModel>();

        builder.Services.AddTransient<MainView>();
        builder.Services.AddTransient<TalismanListView>();
        builder.Services.AddTransient<CreateOrEditTalismanView>();

        builder.Services.AddTransient<ITalismanService, TalismanService>();

        return builder;
	}
}
