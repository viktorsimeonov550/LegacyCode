using System.Linq;
using System.Threading.Tasks;

using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;

using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext dbContext;

        public UserService(ApplicationDbContext context)
        {
            this.dbContext = context;
        }

        public async Task<UserFormModel> GetUsersToAddAsync(int chatRoomId)
        {
            Data.ChatRoom room = await this.dbContext.ChatRooms.FindAsync(chatRoomId);
            if (room == null)
            {
                return null;
            }

            return new UserFormModel
            {
                Id = room.Id,
                RoomName = room.Name,
                Users = await this.dbContext.Users
                    .Where(u => !u.IsMemberOf.Any(m => m.ChatRoomId == chatRoomId))
                    .ToListAsync()
            };
        }

        public async Task<UserFormModel> GetUsersToRemoveAsync(int chatRoomId)
        {
            Data.ChatRoom room = await this.dbContext.ChatRooms.FindAsync(chatRoomId);
            if (room == null)
            {
                return null;
            }

            // The owner is never listed: removing them would lock them out of their own room.
            return new UserFormModel
            {
                Id = room.Id,
                RoomName = room.Name,
                Users = await this.dbContext.Users
                    .Where(u => u.Id != room.OwnerId && u.IsMemberOf.Any(m => m.ChatRoomId == chatRoomId))
                    .ToListAsync()
            };
        }

        public async Task<bool> AddUserToRoomAsync(int chatRoomId, string userId)
        {
            if (await this.dbContext.ChatRooms.FindAsync(chatRoomId) == null
                || !await this.dbContext.Users.AnyAsync(u => u.Id == userId)
                || await this.dbContext.ChatRoomsUsers.AnyAsync(x => x.ChatRoomId == chatRoomId && x.ChatUserId == userId))
            {
                return false;
            }

            this.dbContext.ChatRoomsUsers.Add(new ChatRoomUser
            {
                ChatRoomId = chatRoomId,
                ChatUserId = userId
            });
            await this.dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> RemoveUserFromRoomAsync(int chatRoomId, string userId)
        {
            Data.ChatRoom room = await this.dbContext.ChatRooms.FindAsync(chatRoomId);
            if (room == null || room.OwnerId == userId)
            {
                return false;
            }

            ChatRoomUser membership = await this.dbContext.ChatRoomsUsers
                .FirstOrDefaultAsync(x => x.ChatRoomId == chatRoomId && x.ChatUserId == userId);
            if (membership == null)
            {
                return false;
            }

            this.dbContext.ChatRoomsUsers.Remove(membership);
            await this.dbContext.SaveChangesAsync();

            return true;
        }
    }
}
