using ErrorOr;
using Solution.Core.Models;

namespace Solution.Core.Interfaces;

public interface ITalismanService
{
    Task<ErrorOr<TalismanModel>> CreateAsync(TalismanModel model);
    Task<ErrorOr<Success>> UpdateAsync(TalismanModel model);
    Task<ErrorOr<Success>> DeleteAsync(int charmId);
    Task<ErrorOr<TalismanModel>> GetByIdAsync(int charmId);
    Task<ErrorOr<List<TalismanModel>>> GetAllAsync();
    Task<ErrorOr<PaginationModel<TalismanModel>>> GetPagedAsync(int page = 0);
}
