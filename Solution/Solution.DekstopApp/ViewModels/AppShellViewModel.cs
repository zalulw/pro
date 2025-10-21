namespace Solution.DesktopApp.ViewModels;

[ObservableObject]
public partial class AppShellViewModel
{
    public IAsyncRelayCommand ExitCommand => new AsyncRelayCommand(OnExitAsync);

    public IAsyncRelayCommand AddNewTalismanCommand => new AsyncRelayCommand(OnAddNewTalismanAsync);
    public IAsyncRelayCommand ListAllTalismansCommand => new AsyncRelayCommand(OnListAllTalismansAsync);


    private async Task OnExitAsync() => Application.Current.Quit();

    private async Task OnAddNewTalismanAsync()
    {
        Shell.Current.ClearNavigationStack();
        await Shell.Current.GoToAsync(CreateOrEditTalismanView.Name);
    }

    private async Task OnListAllTalismansAsync()
    {
        Shell.Current.ClearNavigationStack();
        await Shell.Current.GoToAsync(TalismanListView.Name);
    }
}
