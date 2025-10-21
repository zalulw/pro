using System;

namespace Solution.DesktopApp.ViewModels;

[ObservableObject]
public partial class TalismanListViewModel(ITalismanService TalismanService)
{
    #region life cycle commands
    public IAsyncRelayCommand AppearingCommand => new AsyncRelayCommand(OnAppearingAsync);
    public IAsyncRelayCommand DisappearingCommand => new AsyncRelayCommand(OnDisappearingAsync);
    #endregion

    #region paging commands
    public ICommand PreviousPageCommand { get; private set; }
    public ICommand NextPageCommand { get; private set; }
    #endregion

    #region component commands
    public IAsyncRelayCommand DeleteCommand => new AsyncRelayCommand<int>((id) => OnDeleteAsync(id));
    #endregion

    [ObservableProperty]
    private ObservableCollection<TalismanModel> talismans;

    private int page = 1;
    private bool isLoading = false;
    private bool hasNextPage = false;
    private int numberOfTalismansInDb = 0;

    private async Task OnAppearingAsync()
    {
        PreviousPageCommand = new Command(async () => await OnPreviousPageAsync(), () => page > 1 && !isLoading);
        NextPageCommand = new Command(async () => await OnNextPageAsync(), () => !isLoading && hasNextPage);

        await LoadTalismansAsync();
    }

    private async Task OnDisappearingAsync()
    { }

    private async Task OnPreviousPageAsync()
    {
        if (isLoading) return;

        page = page <= 1 ? 1 : --page;
        await LoadTalismansAsync();
    }

    private async Task OnNextPageAsync()
    {
        if (isLoading) return;

        page++;
        await LoadTalismansAsync();
    }

    private async Task LoadTalismansAsync()
    {
        isLoading = true;

        var result = await TalismanService.GetPagedAsync(page);

        if (result.IsError)
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Talismans not loaded!", "OK");
            return;
        }

        talismans = new ObservableCollection<TalismanModel>(result.Value.Items);
        numberOfTalismansInDb = result.Value.Count;

        hasNextPage = numberOfTalismansInDb - (page * 10) > 0;
        isLoading = false;

        ((Command)PreviousPageCommand).ChangeCanExecute();
        ((Command)NextPageCommand).ChangeCanExecute();
    }

    private async Task OnDeleteAsync(int id)
    {
        var result = await TalismanService.DeleteAsync(id);

        var message = result.IsError ? result.FirstError.Description : "Talisman deleted.";
        var title = result.IsError ? "Error" : "Information";

        if (!result.IsError)
        {
            var Talisman = talismans.SingleOrDefault(x => x.Id == id);
            talismans.Remove(Talisman);

            if (talismans.Count == 0)
            {
                await LoadTalismansAsync();
            }
        }

        await Application.Current.MainPage.DisplayAlert(title, message, "OK");
    }
}
