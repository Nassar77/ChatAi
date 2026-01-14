using ChatAi.API.Contracts;

namespace ChatAi.API.Services.Interfaces;

public interface IChatMessageService
{
    
    Task<ChatMessageResponse> AskAsync(ChatMessageRequest request);
   
}
