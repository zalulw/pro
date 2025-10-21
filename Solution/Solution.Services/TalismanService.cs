using ErrorOr;
using Microsoft.EntityFrameworkCore;
using Solution.Core.Interfaces;
using Solution.Core.Models;
using Solution.DataBase;
using System.Linq;

namespace Solution.Services;

public class TalismanService(AppDbContext dbContext) : ITalismanService
{
    private const int ROW_COUNT = 10;

    public async Task<ErrorOr<TalismanModel>> CreateAsync(TalismanModel model)
    {
        bool exists = await dbContext.Talismans.AnyAsync(x => x.CostId == model.Cost.Id);

        if (exists)
        {
            return Error.Conflict(description: "Talisman already exists!");
        }

        var charm = model.ToEntity();

        await dbContext.Talismans.AddAsync(charm);
        await dbContext.SaveChangesAsync();

        return new TalismanModel(charm)
        {
            Cost = model.Cost
        };
    }

    public async Task<ErrorOr<Success>> UpdateAsync(TalismanModel model)
    {
        var result = await dbContext.Talismans.AsNoTracking()
                                                .Where(x => x.Id == model.Id)
                                                .ExecuteUpdateAsync(x => x
                                                    .SetProperty(p => p.CostId, model.Cost.Id) 
                                                    .SetProperty(p => p.Name, model.Name));
        return result > 0 ? Result.Success : Error.NotFound();
    }

    public async Task<ErrorOr<Success>> DeleteAsync(int charmId)
    {
        var result = await dbContext.Talismans.AsNoTracking()
                                                .Include(x => x.Cost)
                                                .Where(x => x.Id == charmId)
                                                .ExecuteDeleteAsync();

        return result > 0 ? Result.Success : Error.NotFound();
    }

    public async Task<ErrorOr<TalismanModel>> GetByIdAsync(int charmId)
    {
        var talisman = await dbContext.Talismans.Include(x => x.Cost)
                                                    .FirstOrDefaultAsync(x => x.Id == charmId);

        if (talisman is null)
        {
            return Error.NotFound(description: "Talisman not found.");
        }

        return new TalismanModel(talisman);
    }

    public async Task<ErrorOr<List<TalismanModel>>> GetAllAsync() =>
        await dbContext.Talismans.AsNoTracking()
                                   .Include(x => x.Cost)
                                   .Select(x => new TalismanModel(x))
                                   .ToListAsync();

    public async Task<ErrorOr<PaginationModel<TalismanModel>>> GetPagedAsync(int page = 0)
    {
        page = page < 0 ? 0 : page - 1;

        var talismans = await dbContext.Talismans.AsNoTracking()
                                                     .Include(x => x.Cost)
                                                     .Skip(page * ROW_COUNT)
                                                     .Take(ROW_COUNT)
                                                     .Select(x => new TalismanModel(x))
                                                     .ToListAsync();

        var paginationModel = new PaginationModel<TalismanModel>
        {
            Items = talismans,
            Count = await dbContext.Talismans.CountAsync()
        };

        return paginationModel;
    }
}
