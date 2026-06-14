using Application.Common;
using Application.Common.Interfaces.Repositories;
using Application.Tags.Exceptions;
using Domain.Tags;
using FluentValidation;
using MediatR;

namespace Application.Tags.Commands;

public record UpdateTagCommand : IRequest<Result<Tag, TagExceptions>>
{
    public required Guid TagId { get; init; }
    public required string Name { get; init; }
}

public class UpdateTagCommandHandler(ITagRepository tagRepository)
    : IRequestHandler<UpdateTagCommand, Result<Tag, TagExceptions>>
{
    public async Task<Result<Tag, TagExceptions>> Handle(UpdateTagCommand request, CancellationToken cancellationToken)
    {
        var tagId = new TagId(request.TagId);
        var existingTag = await tagRepository.GetByIdWithTracking(tagId, cancellationToken);

        return await existingTag.Match<Task<Result<Tag, TagExceptions>>>(
            async tag => await UpdateEntity(tag, request.Name, cancellationToken),
            () => Task.FromResult<Result<Tag, TagExceptions>>(new TagNotFoundException(tagId))
        );
    }

    private async Task<Result<Tag, TagExceptions>> UpdateEntity(Tag tag, string name, CancellationToken cancellationToken)
    {
        try
        {
            tag.UpdateName(name);
            return await tagRepository.Update(tag, cancellationToken);
        }
        catch (Exception exception)
        {
            return new TagUnknownException(tag.Id, exception);
        }
    }
}