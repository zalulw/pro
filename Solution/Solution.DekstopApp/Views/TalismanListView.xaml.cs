namespace Solution.DesktopApp.Views;

public partial class TalismanListView : ContentPage
{
	public TalismanListViewModel ViewModel => BindingContext as TalismanListViewModel;
	public static string Name => nameof(TalismanListView);

    public TalismanListView(TalismanListViewModel vieModel)
	{
		this.BindingContext = vieModel;
        InitializeComponent();
	}
}