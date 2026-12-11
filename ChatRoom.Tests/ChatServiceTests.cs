using System.Linq;
using System.Threading.Tasks;

using ChatRoom.Data;
using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;

using Microsoft.EntityFrameworkCore;

using NUnit.Framework;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class ChatServiceTests : UnitTestsBase
    {
        private IChatService chatService;

        [SetUp]
        public void SetUp()
        {
            this.chatService = new ChatService(this.dbContext);
        }

        [Test]
        public async Task Test_GetChatDetails_ReturnsCorrectInfo()
        {
            int roomId = this.testDb.LondonChatRoom.Id;
            this.dbContext.Messages.Add(new Message { Content = "Hi", ChatRoomId = roomId, OwnerId = this.testDb.GuestUserTwo.Id });
            await this.dbContext.SaveChangesAsync();

            ChatRoomViewModel details = await this.chatService.GetChatDetailsAsync(roomId, this.testDb.GuestUser.Id);

            Assert.That(details.Id, Is.EqualTo(roomId));
            Assert.That(details.OwnerId, Is.EqualTo(this.testDb.GuestUser.Id));
            Assert.That(details.CurrentUser, Is.EqualTo(this.testDb.GuestUser.UserName));
            Assert.That(details.Members, Is.EquivalentTo(new[] { this.testDb.GuestUser.UserName, this.testDb.GuestUserTwo.UserName }));
            Assert.That(details.Messages.Single().Content, Is.EqualTo("Hi"));
            Assert.That(details.Messages.Single().Owner, Is.EqualTo(this.testDb.GuestUserTwo.UserName));
        }

        [Test]
        public async Task Test_GetChatRoom_ReturnsNullForMissingRoom()
        {
            Assert.That(await this.chatService.GetChatRoomAsync(999), Is.Null);
            Assert.That(await this.chatService.GetChatDetailsAsync(999, this.testDb.GuestUser.Id), Is.Null);
        }

        [Test]
        public async Task Test_IsMember_DistinguishesMembers()
        {
            int roomId = this.testDb.LondonChatRoom.Id;

            Assert.That(await this.chatService.IsMemberAsync(roomId, this.testDb.GuestUser.Id), Is.True);
            Assert.That(await this.chatService.IsMemberAsync(roomId, this.testDb.UserMaria.Id), Is.False);
        }

        [Test]
        public async Task Test_SaveChatRoom_AddsCorrectly()
        {
            int id = await this.chatService.SaveChatRoomAsync(
                new ChatRoomFormModel { Name = "New room" }, this.testDb.UserMaria.Id);

            using ApplicationDbContext fresh = this.testDb.CreateDbContext();
            Data.ChatRoom room = await fresh.ChatRooms.Include(r => r.Members).SingleAsync(r => r.Id == id);
            Assert.That(room.Name, Is.EqualTo("New room"));
            Assert.That(room.OwnerId, Is.EqualTo(this.testDb.UserMaria.Id));
            Assert.That(room.Members.Select(m => m.ChatUserId), Is.EqualTo(new[] { this.testDb.UserMaria.Id }));
        }

        [Test]
        public async Task Test_DeleteChatRoom_RemovesCorrectly()
        {
            await this.chatService.DeleteChatRoomAsync(this.testDb.LondonChatRoom.Id);

            using ApplicationDbContext fresh = this.testDb.CreateDbContext();
            Assert.That(await fresh.ChatRooms.Select(r => r.Id).ToListAsync(), Is.EqualTo(new[] { this.testDb.UniChatRoom.Id }));
        }

        [Test]
        public async Task Test_EditChatRoom_ChangesCorrectly()
        {
            await this.chatService.EditChatRoomAsync(
                this.testDb.LondonChatRoom.Id, new ChatRoomFormModel { Name = "Renamed" });

            using ApplicationDbContext fresh = this.testDb.CreateDbContext();
            Data.ChatRoom room = await fresh.ChatRooms.FindAsync(this.testDb.LondonChatRoom.Id);
            Assert.That(room.Name, Is.EqualTo("Renamed"));
            Assert.That(room.OwnerId, Is.EqualTo(this.testDb.GuestUser.Id));
        }

        [Test]
        public async Task Test_EditAndDelete_IgnoreMissingRoom()
        {
            await this.chatService.EditChatRoomAsync(999, new ChatRoomFormModel { Name = "Nothing" });
            await this.chatService.DeleteChatRoomAsync(999);

            Assert.That(await this.dbContext.ChatRooms.CountAsync(), Is.EqualTo(2));
        }
    }
}
