using Application.Common;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Tags.Exceptions;
using Domain.Tags;
using FluentValidation;
using MediatR;

namespace Application.Tags.Commands;

public record DeleteTagCommand : IRequest<Result<Tag, TagExceptions>>
{
    public required Guid TagId { get; init; }
}

public class DeleteTagCommandHandler(
    ITagRepository tagRepository,
    ITagQueries tagQueries)
    : IRequestHandler<DeleteTagCommand, Result<Tag, TagExceptions>>
{
    public async Task<Result<Tag, TagExceptions>> Handle(DeleteTagCommand request, CancellationToken cancellationToken)
    {
        var tagId = new TagId(request.TagId);
        var existingTag = await tagQueries.GetById(tagId, cancellationToken);

        return await existingTag.Match<Task<Result<Tag, TagExceptions>>>(
            async tag => await DeleteEntity(tag, cancellationToken),
            () => Task.FromResult<Result<Tag, TagExceptions>>(new TagNotFoundException(tagId))
        );
    }

    private async Task<Result<Tag, TagExceptions>> DeleteEntity(Tag tag, CancellationToken cancellationToken)
    {
        try
        {
            return await tagRepository.Delete(tag, cancellationToken);
        }
        catch (Exception exception)
        {
            return new TagUnknownException(tag.Id, exception);
        }
    }
}