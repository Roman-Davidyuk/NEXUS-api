using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.ChatParticipants;
using Domain.Chats;
using Domain.Users;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Optional;

namespace Infrastructure.Persistence.Repositories;

public class ChatParticipantRepository(ApplicationDbContext context) : IChatParticipantRepository, IChatParticipantQueries
{
    public async Task<IReadOnlyList<ChatParticipant>> GetAll(CancellationToken cancellationToken)
    {
        return await context.ChatParticipants
            .AsNoTracking()
            .Include(x => x.User)
            .Include(x => x.Chat)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<ChatParticipant>> GetById(ChatParticipantId id, CancellationToken cancellationToken)
    {
        var entity = await context.ChatParticipants
            .AsNoTracking()
            .Include(x => x.User)
            .Include(x => x.Chat)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option.None<ChatParticipant>() : Option.Some(entity);
    }

    public async Task<IReadOnlyList<ChatParticipant>> GetByChatId(ChatId chatId, CancellationToken cancellationToken)
    {
        return await context.ChatParticipants
            .AsNoTracking()
            .Include(x => x.User)
            .Where(x => x.ChatId == chatId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ChatParticipant>> GetByUserId(UserId userId, CancellationToken cancellationToken)
    {
        return await context.ChatParticipants
            .AsNoTracking()
            .Include(x => x.Chat)
            .Where(x => x.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<ChatParticipant>> GetByIdWithTracking(ChatParticipantId id, CancellationToken cancellationToken)
    {
        var entity = await context.ChatParticipants
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option.None<ChatParticipant>() : Option.Some(entity);
    }
    
    public async Task<Option<ChatParticipant>> GetByChatAndUserId(ChatId chatId, UserId userId, CancellationToken cancellationToken)
    {
        var entity = await context.ChatParticipants
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ChatId == chatId && x.UserId == userId, cancellationToken);

        return entity == null ? Option.None<ChatParticipant>() : Option.Some(entity);
    }

    public async Task<ChatParticipant> Add(ChatParticipant participant, CancellationToken cancellationToken)
    {
        await context.ChatParticipants.AddAsync(participant, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return participant;
    }

    public async Task<ChatParticipant> Update(ChatParticipant participant, CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
        return participant;
    }

    public async Task<ChatParticipant> Delete(ChatParticipant participant, CancellationToken cancellationToken)
    {
        context.ChatParticipants.Remove(participant);
        await context.SaveChangesAsync(cancellationToken);
        return participant;
    }
}