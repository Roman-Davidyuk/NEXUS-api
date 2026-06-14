using Application.Common;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Tags.Exceptions;
using Domain.Tags;
using FluentValidation;
using MediatR;

namespace Application.Tags.Commands;

public record CreateTagCommand : IRequest<Result<Tag, TagExceptions>>
{
    public required string Name { get; init; }
}

public class CreateTagCommandHandler(
    ITagRepository tagRepository,
    ITagQueries tagQueries)
    : IRequestHandler<CreateTagCommand, Result<Tag, TagExceptions>>
{
    public async Task<Result<Tag, TagExceptions>> Handle(CreateTagCommand request, CancellationToken cancellationToken)
    {
        var existingTag = await tagQueries.GetByName(request.Name, cancellationToken);
        
        return await existingTag.Match<Task<Result<Tag, TagExceptions>>>(
            t => Task.FromResult<Result<Tag, TagExceptions>>(new TagAlreadyExistsException(request.Name)),
            async () => await CreateEntity(request.Name, cancellationToken)
        );
    }

    private async Task<Result<Tag, TagExceptions>> CreateEntity(string name, CancellationToken cancellationToken)
    {
        try
        {
            var entity = Tag.New(TagId.New(), name);
            return await tagRepository.Add(entity, cancellationToken);
        }
        catch (Exception exception)
        {
            return new TagUnknownException(TagId.Empty(), exception);
        }
    }
}