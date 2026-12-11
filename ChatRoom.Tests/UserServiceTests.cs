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
    public class UserServiceTests : UnitTestsBase
    {
        private IUserService userService;

        [SetUp]
        public void SetUp()
        {
            this.userService = new UserService(this.dbContext);
        }

        [Test]
        public async Task Test_GetUsersToAdd_ReturnsCorrectUsers()
        {
            UserFormModel model = await this.userService.GetUsersToAddAsync(this.testDb.LondonChatRoom.Id);

            Assert.That(model.RoomName, Is.EqualTo(this.testDb.LondonChatRoom.Name));
            Assert.That(model.Users.Select(u => u.Id), Is.EqualTo(new[] { this.testDb.UserMaria.Id }));
        }

        [Test]
        public async Task Test_AddUserToRoom_AddsCorrectly()
        {
            bool added = await this.userService.AddUserToRoomAsync(this.testDb.LondonChatRoom.Id, this.testDb.UserMaria.Id);

            Assert.That(added, Is.True);
            Assert.That(await this.MemberIdsAsync(this.testDb.LondonChatRoom.Id), Does.Contain(this.testDb.UserMaria.Id));
        }

        [Test]
        public async Task Test_AddUserToRoom_RejectsDuplicateAndInvalidInput()
        {
            int roomId = this.testDb.LondonChatRoom.Id;

            Assert.That(await this.userService.AddUserToRoomAsync(roomId, this.testDb.GuestUserTwo.Id), Is.False);
            Assert.That(await this.userService.AddUserToRoomAsync(roomId, "no-such-user"), Is.False);
            Assert.That(await this.userService.AddUserToRoomAsync(roomId, null), Is.False);
            Assert.That(await this.userService.AddUserToRoomAsync(999, this.testDb.UserMaria.Id), Is.False);
            Assert.That(await this.dbContext.ChatRoomsUsers.CountAsync(), Is.EqualTo(4));
        }

        [Test]
        public async Task Test_GetUsersToRemove_ReturnsCorrectUsers()
        {
            UserFormModel model = await this.userService.GetUsersToRemoveAsync(this.testDb.LondonChatRoom.Id);

            // Members of the room, without its owner.
            Assert.That(model.Users.Select(u => u.Id), Is.EqualTo(new[] { this.testDb.GuestUserTwo.Id }));
        }

        [Test]
        public async Task Test_GetUsers_ReturnsNullForMissingRoom()
        {
            Assert.That(await this.userService.GetUsersToAddAsync(999), Is.Null);
            Assert.That(await this.userService.GetUsersToRemoveAsync(999), Is.Null);
        }

        [Test]
        public async Task Test_RemoveUserFromRoom_RemovesCorrectly()
        {
            bool removed = await this.userService.RemoveUserFromRoomAsync(this.testDb.LondonChatRoom.Id, this.testDb.GuestUserTwo.Id);

            Assert.That(removed, Is.True);
            Assert.That(await this.MemberIdsAsync(this.testDb.LondonChatRoom.Id), Is.EqualTo(new[] { this.testDb.GuestUser.Id }));
            Assert.That(await this.MemberIdsAsync(this.testDb.UniChatRoom.Id), Does.Contain(this.testDb.GuestUserTwo.Id));
        }

        [Test]
        public async Task Test_RemoveUserFromRoom_RejectsOwnerAndInvalidInput()
        {
            int roomId = this.testDb.LondonChatRoom.Id;

            Assert.That(await this.userService.RemoveUserFromRoomAsync(roomId, this.testDb.GuestUser.Id), Is.False);
            Assert.That(await this.userService.RemoveUserFromRoomAsync(roomId, this.testDb.UserMaria.Id), Is.False);
            Assert.That(await this.userService.RemoveUserFromRoomAsync(roomId, null), Is.False);
            Assert.That(await this.userService.RemoveUserFromRoomAsync(999, this.testDb.GuestUserTwo.Id), Is.False);
            Assert.That(await this.dbContext.ChatRoomsUsers.CountAsync(), Is.EqualTo(4));
        }

        private async Task<string[]> MemberIdsAsync(int roomId)
        {
            using ApplicationDbContext fresh = this.testDb.CreateDbContext();

            return await fresh.ChatRoomsUsers
                .Where(x => x.ChatRoomId == roomId)
                .Select(x => x.ChatUserId)
                .ToArrayAsync();
        }
    }
}
