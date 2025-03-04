using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Api.Infrastructure.Attributes;
using MeisterSoft.Vector.Application.Commands.Folders;
using MeisterSoft.Vector.Application.Models.Folders;
using MeisterSoft.Vector.Application.Queries.Folders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
 
using static MeisterSoft.Vector.Api.Permissions;

namespace MeisterSoft.Vector.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FoldersController : ControllerBase
    {
        [Authorize]
        [HttpGet("{folderId}")]
        public async Task<ActionResult<FolderModel>> GetById([FromRoute] Guid folderId,
            [FromServices] GetFolderByIdQuery getFolderByIdQuery)
        {
            return await getFolderByIdQuery.ExecuteAsync(folderId);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Marks.Edit)]
        [HttpPost]
        [ProducesResponseType(201, Type = typeof(FolderModel))]
        public async Task<ActionResult<FolderModel>> Create([FromBody] CreateFolderModel createFolderModel,
            [FromServices] CreateFolderCommand createFolderCommand,
            [FromQuery] Guid? parentId = null)
        {
            var createdFolder = await createFolderCommand.ExecuteAsync(createFolderModel, parentId);

            return CreatedAtAction(nameof(GetById), new { folderId = createdFolder.Id }, createdFolder);
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Marks.Edit)]
        [HttpPut("{folderId}")]
        [ProducesResponseType(204)]
        public async Task<NoContentResult> Update([FromRoute] Guid folderId,
            [FromBody] UpdateFolderModel updateFolderModel,
            [FromServices] UpdateFolderCommand updateFolderCommand)
        {
            await updateFolderCommand.ExecuteAsync(folderId, updateFolderModel);

            return NoContent();
        }

        [LicenseRequired]
        [PermissionBasedAuthorize(Marks.Edit)]
        [HttpDelete("{folderId}")]
        [ProducesResponseType(204)]
        [ProducesDefaultResponseType]
        public async Task<NoContentResult> Delete([FromRoute] Guid folderId,
            [FromServices] DeleteFolderCommand deleteFolderCommand)
        {
            await deleteFolderCommand.ExecuteAsync(folderId);

            return NoContent();
        }

        [Authorize]
        [HttpGet("tree")]
        public async Task<ActionResult<FolderNodeModel[]>> GetTree(
            [FromServices] GetFoldersTreeQuery getFoldersTreeQuery)
        {
            return await getFoldersTreeQuery.ExecuteAsync();
        }
    }
}
