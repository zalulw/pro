using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Solution.Api.Controllers;

public class TalismanController(ITalismanService TalismanService) : BaseController
{
    [HttpGet]
    [Route("api/Talismans/all")]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await TalismanService.GetAllAsync();

        return result.Match(
            result => Ok(result),
            errors => Problem(errors)
        );
    }

    [HttpGet]
    [Route("api/Talismans/id/{id}")]
    public async Task<IActionResult> GetByIdAsync([FromRoute][Required] int id)
    {
        var result = await TalismanService.GetByIdAsync(id);

        return result.Match(
            result => Ok(result),
            errors => Problem(errors)
        );
    }

    [HttpPost]
    [Route("api/Talismans/create")]
    public async Task<IActionResult> CreateAsync([FromBody][Required] TalismanModel model)
    {
        var result = await TalismanService.CreateAsync(model);

        return result.Match(
            result => Ok(new OkResult()),
            errors => Problem(errors)
        );
    }

    [HttpPut]
    [Route("api/Talismans/update")]
    public async Task<IActionResult> UpdateAsync([FromBody][Required] TalismanModel model)
    {
        var result = await TalismanService.UpdateAsync(model);

        return result.Match(
            result => Ok(result),
            errors => Problem(errors)
        );
    }

    [HttpDelete]
    [Route("api/Talismans/delete/{id}")]
    public async Task<IActionResult> DeleteByIdAsync([FromRoute][Required] int id)
    {
        var result = await TalismanService.DeleteAsync(id);

        return result.Match(
            result => Ok(new OkResult()),
            errors => Problem(errors)
        );
    }

}
