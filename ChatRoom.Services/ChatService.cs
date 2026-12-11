using System.Linq;
using System.Threading.Tasks;

using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;
using ChatRoom.Services.Models.Message;

using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class ChatService : IChatService
    {
        private readonly ApplicationDbContext dbContext;

        public ChatService(ApplicationDbContext context)
        {
            this.dbContext = context;
        }

        public Task<ChatRoomModel> GetChatRoomAsync(int id)
            => this.dbContext.ChatRooms
                .Where(c => c.Id == id)
                .Select(c => new ChatRoomModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    Owner = c.OwnerId
                })
                .FirstOrDefaultAsync();

        public Task<bool> IsMemberAsync(int chatRoomId, string userId)
            => this.dbContext.ChatRoomsUsers
                .AnyAsync(x => x.ChatRoomId == chatRoomId && x.ChatUserId == userId);

        public async Task<ChatRoomViewModel> GetChatDetailsAsync(int id, string currentUserId)
        {
            string currentUserName = await this.dbContext.Users
                .Where(u => u.Id == currentUserId)
                .Select(u => u.UserName)
                .FirstOrDefaultAsync();

            return await this.dbContext.ChatRooms
                .Where(c => c.Id == id)
                .Select(c => new ChatRoomViewModel
                {
                    Id = c.Id,
                    CurrentUser = currentUserName,
                    OwnerId = c.OwnerId,
                    Messages = c.Messages.Select(m => new MessageViewModel
                    {
                        Content = m.Content,
                        Owner = m.Owner.UserName
                    }),
                    Members = c.Members.Select(m => m.ChatUser.UserName)
                })
                .FirstOrDefaultAsync();
        }

        public async Task<int> SaveChatRoomAsync(ChatRoomFormModel model, string ownerId)
        {
            Data.ChatRoom room = new Data.ChatRoom
            {
                Name = model.Name,
                OwnerId = ownerId,
            };

            // One SaveChanges, so a room can never be saved without its owner as a member.
            room.Members.Add(new ChatRoomUser { ChatUserId = ownerId });

            this.dbContext.ChatRooms.Add(room);
            await this.dbContext.SaveChangesAsync();

            return room.Id;
        }

        public async Task EditChatRoomAsync(int id, ChatRoomFormModel model)
        {
            Data.ChatRoom room = await this.dbContext.ChatRooms.FindAsync(id);
            if (room == null)
            {
                return;
            }

            room.Name = model.Name;
            await this.dbContext.SaveChangesAsync();
        }

        public async Task DeleteChatRoomAsync(int id)
        {
            Data.ChatRoom room = await this.dbContext.ChatRooms.FindAsync(id);
            if (room == null)
            {
                return;
            }

            this.dbContext.ChatRooms.Remove(room);
            await this.dbContext.SaveChangesAsync();
        }
    }
}
