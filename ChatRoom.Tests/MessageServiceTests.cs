using System.Threading.Tasks;

using ChatRoom.Data;
using ChatRoom.Services;
using ChatRoom.Services.Contracts;

using Microsoft.EntityFrameworkCore;

using NUnit.Framework;

namespace ChatRoom.Tests
{
    public class MessageServiceTests : UnitTestsBase
    {
        private IMessageService messageService;

        [SetUp]
        public void SetUp()
        {
            this.messageService = new MessageService(this.dbContext);
        }

        [Test]
        public async Task Test_SaveComment_AddsCorrectly()
        {
            bool saved = await this.messageService.SaveCommentAsync(
                this.testDb.LondonChatRoom.Id, "Hello", this.testDb.GuestUser.Id);

            using ApplicationDbContext fresh = this.testDb.CreateDbContext();
            Message message = await fresh.Messages.SingleAsync();
            Assert.That(saved, Is.True);
            Assert.That(message.Content, Is.EqualTo("Hello"));
            Assert.That(message.ChatRoomId, Is.EqualTo(this.testDb.LondonChatRoom.Id));
            Assert.That(message.OwnerId, Is.EqualTo(this.testDb.GuestUser.Id));
        }

        [Test]
        public async Task Test_SaveComment_RejectsNonMemberAndMissingRoom()
        {
            Assert.That(await this.messageService.SaveCommentAsync(
                this.testDb.LondonChatRoom.Id, "Hello", this.testDb.UserMaria.Id), Is.False);
            Assert.That(await this.messageService.SaveCommentAsync(999, "Hello", this.testDb.GuestUser.Id), Is.False);
            Assert.That(await this.dbContext.Messages.AnyAsync(), Is.False);
        }
    }
}
