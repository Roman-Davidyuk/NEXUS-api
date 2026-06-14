using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Chats;
using Domain.Users;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Optional;

namespace Infrastructure.Persistence.Repositories;

public class ChatRepository(ApplicationDbContext context) : IChatRepository, IChatQueries
{
    public async Task<IReadOnlyList<Chat>> GetAll(CancellationToken cancellationToken)
    {
        return await context.Chats
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<Chat>> GetById(ChatId id, CancellationToken cancellationToken)
    {
        var entity = await context.Chats
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option.None<Chat>() : Option.Some(entity);
    }

    public async Task<Option<Chat>> GetSummaryById(ChatId id, CancellationToken cancellationToken)
    {
        var entity = await context.Chats
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option.None<Chat>() : Option.Some(entity);
    }

    public async Task<Option<Chat>> GetByIdWithTracking(ChatId id, CancellationToken cancellationToken)
    {
        var entity = await context.Chats
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option.None<Chat>() : Option.Some(entity);
    }
    
    public async Task<IReadOnlyList<Chat>> GetChatsByUserId(UserId userId, CancellationToken cancellationToken)
    {
        return await context.Chats
            .AsNoTracking()
            .Where(c => context.ChatParticipants.Any(p => p.ChatId == c.Id && p.UserId == userId))
            .Include(c => c.Participants)
            .ThenInclude(p => p.User)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Chat> Add(Chat chat, CancellationToken cancellationToken)
    {
        await context.Chats.AddAsync(chat, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return chat;
    }

    public async Task<Chat> Update(Chat chat, CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
        return chat;
    }

    public async Task<Chat> Delete(Chat chat, CancellationToken cancellationToken)
    {
        context.Chats.Remove(chat);
        await context.SaveChangesAsync(cancellationToken);
        return chat;
    }
}