using CommunityToolkit.Mvvm.ComponentModel;
using Google.Apis.Drive.v3.Data;
using Solution.Database.Entities;

namespace Solution.Core.Models;

public partial class CostModel : ObservableObject
{
    [ObservableProperty]
    private int id;

    [ObservableProperty]
    private int amount;

    public CostModel()
    {
    }

    public CostModel(int id, int amount)
    {
        Id = id;
        Amount = amount;
    }

    public CostModel(CostEntity entity)
    {
        if (entity is null)
        {
            return;
        }

        this.Id = entity.Id;
        this.Amount = entity.Amount;
    }
}
