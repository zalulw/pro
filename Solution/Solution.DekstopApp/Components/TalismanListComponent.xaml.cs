using Solution.Core.Models;

namespace Solution.DesktopApp.Components;

public partial class TalismanListComponent : ContentPage
{
	public static readonly BindableProperty TalismanProperty = BindableProperty.Create(
		propertyName: nameof(Talisman),
		returnType: typeof(TalismanModel),
		defaultValue: null,
		declaringType: typeof(TalismanListComponent),
		defaultBindingMode: BindingMode.OneWay
	);

	public TalismanModel Talisman
	{
		get => (TalismanModel)GetValue(TalismanProperty);
		set => SetValue(TalismanProperty, value);
    }

    public static readonly BindableProperty DeleteCommandProperty = BindableProperty.Create(
        propertyName: nameof(DeleteCommand),
        returnType: typeof(IAsyncRelayCommand),
        declaringType: typeof(TalismanListComponent),
        defaultValue: null,
        defaultBindingMode: BindingMode.OneWay
   );

    public IAsyncRelayCommand DeleteCommand
    {
        get => (IAsyncRelayCommand)GetValue(DeleteCommandProperty);
        set => SetValue(DeleteCommandProperty, value);
    }

    public static readonly BindableProperty CommandParameterProperty = BindableProperty.Create(
         propertyName: nameof(CommandParameter),
         returnType: typeof(string),
         declaringType: typeof(TalismanListComponent),
         defaultValue: null,
         defaultBindingMode: BindingMode.TwoWay
        );

    public string CommandParameter
    {
        get => (string)GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    public IAsyncRelayCommand EditCommand => new AsyncRelayCommand(OnEditAsync);

    public TalismanListComponent()
	{
		InitializeComponent();
	}
    private async Task OnEditAsync()
    {
        ShellNavigationQueryParameters navigationQueryParameter = new ShellNavigationQueryParameters
        {
            { "TalismanId", this.Talisman.Id.ToString() }
        };
        await Shell.Current.GoToAsync(CreateOrEditTalismanView.Name, navigationQueryParameter);
    }
}