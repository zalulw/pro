namespace Solution.DesktopApp.Views;

public partial class TalismanListView : ContentPage
{
    public TalismanListViewModel ViewModel => this.BindingContext as TalismanListViewModel;

    public static string Name => nameof(TalismanListView);

    public TalismanListView(TalismanListViewModel viewModel)
    {
        this.BindingContext = viewModel;

        InitializeComponent();
    }
}