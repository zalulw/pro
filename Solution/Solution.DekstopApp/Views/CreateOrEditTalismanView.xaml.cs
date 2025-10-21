namespace Solution.DesktopApp.Views;

public partial class CreateOrEditTalismanView : ContentPage
{
	public CreateOrEditTalismanViewModel ViewModel => this.BindingContext as CreateOrEditTalismanViewModel;

	public static string Name => nameof(CreateOrEditTalismanView);

    public CreateOrEditTalismanView(CreateOrEditTalismanViewModel viewModel)
	{
		this.BindingContext = viewModel;

        InitializeComponent();
	}
}