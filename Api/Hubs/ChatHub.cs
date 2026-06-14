using Api.Dtos;
using Application.Messages.Commands;
using MediatR;
using Microsoft.AspNetCore.SignalR;

namespace Api.Hubs;

public class ChatHub(ISender sender) : Hub
{
    public async Task JoinChatGroup(Guid chatId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, chatId.ToString());
    }
    
    public async Task SendMessage(Guid chatId, Guid senderId, string content)
    {
        var command = new SendMessageCommand
        {
            ChatId = chatId,
            SenderId = senderId,
            Content = content
        };

        var result = await sender.Send(command);

        await result.Match(
            async message => 
            {
                var dto = MessageDto.FromDomainModel(message);
                await Clients.Group(chatId.ToString()).SendAsync("ReceiveMessage", dto);
            },
            error => 
            {
                Clients.Caller.SendAsync("ErrorMessage", error.Message);
                return Task.CompletedTask;
            }
        );
    }
}