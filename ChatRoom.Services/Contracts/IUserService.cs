using System.Threading.Tasks;

using ChatRoom.Services.Models.ChatRoom;

namespace ChatRoom.Services.Contracts
{
    public interface IUserService
    {
        Task<UserFormModel> GetUsersToAddAsync(int chatRoomId);

        Task<UserFormModel> GetUsersToRemoveAsync(int chatRoomId);

        Task<bool> AddUserToRoomAsync(int chatRoomId, string userId);

        Task<bool> RemoveUserFromRoomAsync(int chatRoomId, string userId);
    }
}
