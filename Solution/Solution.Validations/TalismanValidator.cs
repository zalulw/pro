namespace Solution.Validations;

public class TalismanValidator : AbstractValidator<TalismanModel>
{
    public static string NameProperty => nameof(TalismanModel.Name);
    public static string CostProperty => nameof(TalismanModel.Cost);

    public static string GlobalProperty => "Global";


    public TalismanValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.");
        RuleFor(x => x.Cost).NotNull().WithMessage("Cost must be selected");
    }
}
