using System.Threading.Tasks;

using ChatRoom.Services.Models.ChatRoom;

namespace ChatRoom.Services.Contracts
{
    public interface IChatService
    {
        /// <summary>Returns the room (Owner holds the owner's user id), or null if it does not exist.</summary>
        Task<ChatRoomModel> GetChatRoomAsync(int id);

        Task<bool> IsMemberAsync(int chatRoomId, string userId);

        Task<ChatRoomViewModel> GetChatDetailsAsync(int id, string currentUserId);

        Task<int> SaveChatRoomAsync(ChatRoomFormModel model, string ownerId);

        Task EditChatRoomAsync(int id, ChatRoomFormModel model);

        Task DeleteChatRoomAsync(int id);
    }
}
