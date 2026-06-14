using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.LibraryItems.Commands;
using Domain.Libraries;
using Domain.Users;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("library/v1/[controller]")]
[ApiController]
public class LibraryItemController(ISender sender, ILibraryItemQueries libraryQueries) : ControllerBase
{
    [HttpGet("[action]/{id:guid}")]
    public async Task<ActionResult<LibraryItemDto>> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var entity = await libraryQueries.GetById(new LibraryItemId(id), cancellationToken);
        return entity.Match<ActionResult<LibraryItemDto>>(
            item => Ok(LibraryItemDto.FromDomainModel(item)),
            () => NotFound()
        );
    }

    [HttpGet("[action]/user/{userId:guid}")]
    public async Task<ActionResult<IReadOnlyList<LibraryItemDto>>> GetByUserId([FromRoute] Guid userId, CancellationToken cancellationToken)
    {
        var entities = await libraryQueries.GetByUserId(new UserId(userId), cancellationToken);
        return entities.Select(LibraryItemDto.FromDomainModel).ToList();
    }

    [HttpPost("[action]/{userId:guid}")]
    public async Task<ActionResult<LibraryItemDto>> AddToLibrary([FromRoute] Guid userId, [FromBody] AddGameToLibraryRequest request, CancellationToken cancellationToken)
    {
        var command = new AddGameToLibraryCommand
        {
            UserId = userId,
            GameId = request.GameId
        };

        var result = await sender.Send(command, cancellationToken);
        return result.Match<ActionResult<LibraryItemDto>>(
            item => Ok(LibraryItemDto.FromDomainModel(item)),
            e => e.ToObjectResult()
        );
    }

    [HttpPut("[action]/{id:guid}/playtime")]
    public async Task<ActionResult<LibraryItemDto>> UpdatePlaytime([FromRoute] Guid id, [FromBody] UpdatePlaytimeRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdatePlaytimeCommand
        {
            LibraryItemId = id,
            AddedMinutes = request.AddedMinutes
        };

        var result = await sender.Send(command, cancellationToken);
        return result.Match<ActionResult<LibraryItemDto>>(
            item => Ok(LibraryItemDto.FromDomainModel(item)),
            e => e.ToObjectResult()
        );
    }
}