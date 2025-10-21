using Microsoft.Extensions.Hosting;

namespace Solution.DesktopApp.ViewModels;

public partial class CreateOrEditTalismanViewModel(
    AppDbContext dbContext,
    ITalismanService TalismanService) : TalismanModel, IQueryAttributable
{
    #region life cycle commands
    public IAsyncRelayCommand AppearingCommand => new AsyncRelayCommand(OnAppearingkAsync);
    public IAsyncRelayCommand DisappearingCommand => new AsyncRelayCommand(OnDisappearingAsync);
    #endregion

    #region validation
    public ICommand ValidateCommand => new Command<string>(OnValidateAsync);
    #endregion

    #region event commands
    public IAsyncRelayCommand SubmitCommand => new AsyncRelayCommand(OnSubmitAsync);
    #endregion

    private TalismanValidator validator => new TalismanValidator();

    [ObservableProperty]
    private ValidationResult validationResult = new ValidationResult();

    private delegate Task ButtonActionDelagate();
    private ButtonActionDelagate? asyncButtonAction;

    [ObservableProperty]
    private string title;

    [ObservableProperty]
    private IList<CostModel> costs = [];

    [ObservableProperty]
    private CostModel selectedCost;

    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        await Task.Run(LoadCostsAsync);

        if (query.TryGetValue("TalismanId", out object idObj) && int.TryParse(idObj.ToString(), out int TalismanId))
        {
            var Talisman = await TalismanService.GetByIdAsync(TalismanId);
            if (!Talisman.IsError)
            {
                this.Id = Talisman.Value.Id;
                this.Cost = Talisman.Value.Cost;
                this.Name = Talisman.Value.Name;
                asyncButtonAction = OnUpdateAsync;
                Title = "Update Talisman";
                return;
            }
        }
        asyncButtonAction = OnSaveAsync;
        Title = "Add new Talisman";
    }

    private async Task OnAppearingkAsync()
    {
    }

    private async Task OnDisappearingAsync()
    { }

    private async Task OnSubmitAsync() => await asyncButtonAction();

    private async Task OnSaveAsync()
    {
        this.ValidationResult = await validator.ValidateAsync(this);

        if (!ValidationResult.IsValid)
        {
            return;
        }

        var result = await TalismanService.CreateAsync(this);
        var message = result.IsError ? result.FirstError.Description : "Talisman saved.";
        var title = result.IsError ? "Error" : "Information";

        if (!result.IsError)
        {
            ClearForm();
        }

        await Application.Current.MainPage.DisplayAlert(title, message, "OK");
    }

    private async Task OnUpdateAsync()
    {
        this.ValidationResult = await validator.ValidateAsync(this);

        if (!ValidationResult.IsValid)
        {
            return;
        }


        var result = await TalismanService.UpdateAsync(this);

        var message = result.IsError ? result.FirstError.Description : "Talisman updated.";
        var title = result.IsError ? "Error" : "Information";

        await Application.Current.MainPage.DisplayAlert(title, message, "OK");
    }

    private async Task LoadCostsAsync()
    {
        Costs = await dbContext.Costs.AsNoTracking()
                                                     .OrderBy(x => x.Amount)
                                                     .Select(x => new CostModel(x))
                                                     .ToListAsync();
    }
    private void ClearForm()
    {
        this.Name = null;
    }

    private async void OnValidateAsync(string propertyName)
    {
        var result = await validator.ValidateAsync(this, options => options.IncludeProperties(propertyName));

        ValidationResult.Errors.RemoveAll(e => e.PropertyName == propertyName);
        ValidationResult.Errors.RemoveAll(e => e.PropertyName == TalismanValidator.GlobalProperty);

        ValidationResult.Errors.AddRange(result.Errors);

        OnPropertyChanged(nameof(ValidationResult));
    }

    partial void OnSelectedCostChanged(CostModel value)
    {
        Cost = value;
        OnValidateAsync(nameof(Cost));
    }
}
