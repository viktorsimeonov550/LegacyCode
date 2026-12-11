using System.Threading.Tasks;

using ChatRoom.Data;
using ChatRoom.Services.Contracts;

using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class MessageService : IMessageService
    {
        private readonly ApplicationDbContext dbContext;

        public MessageService(ApplicationDbContext context)
        {
            this.dbContext = context;
        }

        public async Task<bool> SaveCommentAsync(int chatRoomId, string content, string userId)
        {
            bool isMember = await this.dbContext.ChatRoomsUsers
                .AnyAsync(x => x.ChatRoomId == chatRoomId && x.ChatUserId == userId);
            if (!isMember)
            {
                return false;
            }

            this.dbContext.Messages.Add(new Message
            {
                Content = content,
                ChatRoomId = chatRoomId,
                OwnerId = userId
            });
            await this.dbContext.SaveChangesAsync();

            return true;
        }
    }
}
