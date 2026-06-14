using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Chats;
using Domain.Messages;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Optional;

namespace Infrastructure.Persistence.Repositories;

public class MessageRepository(ApplicationDbContext context) : IMessageRepository, IMessageQueries
{
    public async Task<IReadOnlyList<Message>> GetAll(CancellationToken cancellationToken)
    {
        return await context.Messages
            .AsNoTracking()
            .Include(x => x.User)
            .Include(x => x.Chat)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<Message>> GetById(MessageId id, CancellationToken cancellationToken)
    {
        var entity = await context.Messages
            .AsNoTracking()
            .Include(x => x.User)
            .Include(x => x.Chat)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option.None<Message>() : Option.Some(entity);
    }

    public async Task<IReadOnlyList<Message>> GetByChatId(ChatId chatId, CancellationToken cancellationToken)
    {
        return await context.Messages
            .AsNoTracking()
            .Include(x => x.User)
            .Where(x => x.ChatId == chatId)
            .OrderBy(x => x.SentAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<Message>> GetByIdWithTracking(MessageId id, CancellationToken cancellationToken)
    {
        var entity = await context.Messages
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option.None<Message>() : Option.Some(entity);
    }

    public async Task<Message> Add(Message message, CancellationToken cancellationToken)
    {
        await context.Messages.AddAsync(message, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return message;
    }

    public async Task<Message> Update(Message message, CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
        return message;
    }

    public async Task<Message> Delete(Message message, CancellationToken cancellationToken)
    {
        context.Messages.Remove(message);
        await context.SaveChangesAsync(cancellationToken);
        return message;
    }
}