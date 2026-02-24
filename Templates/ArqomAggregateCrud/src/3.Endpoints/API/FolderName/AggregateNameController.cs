using Microsoft.AspNetCore.Mvc;
using Arqom.Core.RequestResponse.Queries;
using Arqom.EndPoints.Web.Controllers;
using ArqomTemplate.Core.RequestResponse.FolderName.Commands.Create;
using ArqomTemplate.Core.RequestResponse.FolderName.Commands.Delete;
using ArqomTemplate.Core.RequestResponse.FolderName.Commands.Update;
using ArqomTemplate.Core.RequestResponse.FolderName.Queries.GetById;
using ArqomTemplate.Core.RequestResponse.FolderName.Queries.GetPagedFilter;
using ArqomTemplate.Core.RequestResponse.FolderName.Queries.GetSelectList;

namespace ArqomTemplate.Endpoints.API.FolderName;

[Route("api/[controller]")]

public sealed class AggregateNameController : BaseController
{
    #region Commands
    [HttpPost("Create")]
    public async Task<IActionResult> CreateAggregateName([FromBody] AggregateNameCreateCommand command)
        => await Create<AggregateNameCreateCommand, Guid>(command);

    [HttpPut("Update")]
    public async Task<IActionResult> UpdateAggregateName([FromBody] AggregateNameUpdateCommand command)
        => await Edit(command);

    [HttpDelete("Delete")]
    public async Task<IActionResult> DeleteAggregateName([FromBody] AggregateNameDeleteCommand command)
        => await Delete(command);
    #endregion

    #region Queries
    [HttpGet("GetById")]
    public async Task<IActionResult> GetAggregateNameById([FromQuery] AggregateNameGetByIdQuery query)
        => await Query<AggregateNameGetByIdQuery, AggregateNameQr?>(query);

    [HttpGet("GetSelectList")]
    public async Task<IActionResult> GetAggregateNameSelectList([FromQuery] AggregateNameGetSelectListQuery query)
        => await Query<AggregateNameGetSelectListQuery, List<AggregateNameSelectItemQr>>(query);

    [HttpGet("GetPagedFilter")]
    public async Task<IActionResult> GetAggregateNamePagedFilter([FromQuery] AggregateNameGetPagedFilterQuery query)
        => await Query<AggregateNameGetPagedFilterQuery, PagedData<AggregateNameListItemQr>>(query);
    #endregion
}