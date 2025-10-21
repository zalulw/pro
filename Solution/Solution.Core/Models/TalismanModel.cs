using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.Hosting;
using Solution.Database.Entities;
using System.Text.Json.Serialization;

namespace Solution.Core.Models;

public partial class TalismanModel : ObservableObject
{
    [ObservableProperty]
    [JsonPropertyName("id")]
    private int id;

    [ObservableProperty]
    [JsonPropertyName("name")]
    private string name;

    [ObservableProperty]
    [JsonPropertyName("cost")]
    private CostModel cost;

    public TalismanModel()
    {
    }

    public TalismanModel(TalismanEntity entity)
    {
        this.Id = entity.Id;
        this.Name = entity.Name;
        this.Cost = new CostModel(entity.Cost);
    }

    public TalismanEntity ToEntity()
    {
        return new TalismanEntity
        {
            Id = Id,
            Name = Name,
            CostId = Cost.Id
        };
    }

    public void ToEntity(TalismanEntity entity)
    {
        entity.Id = Id;
        entity.Name = Name;
        entity.Cost = new CostEntity { Id = Cost.Id, Amount = Cost.Amount };
    }
}
