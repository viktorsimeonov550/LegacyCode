using System.Threading.Tasks;

namespace ChatRoom.Services.Contracts
{
    public interface IMessageService
    {
        /// <summary>Returns false if the user is not a member of the room (or the room does not exist).</summary>
        Task<bool> SaveCommentAsync(int chatRoomId, string content, string userId);
    }
}
