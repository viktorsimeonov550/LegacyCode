using System.Security.Claims;
using System.Threading.Tasks;

using ChatRoom.Services;
using ChatRoom.Services.Models.ChatRoom;
using ChatRoom.WebApp.Controllers;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using NUnit.Framework;

namespace ChatRoom.Tests
{
    public class ChatRoomControllerTests : UnitTestsBase
    {
        // GuestUser owns the London room; GuestUserTwo is only a member of it.
        [Test]
        public async Task Test_NonOwner_CannotManageRoom()
        {
            using ChatRoomController controller = this.ControllerFor(this.testDb.GuestUserTwo.Id);
            int roomId = this.testDb.LondonChatRoom.Id;
            UserFormModel form = new UserFormModel { Id = roomId };

            Assert.That(await controller.AddUser(roomId), Is.InstanceOf<UnauthorizedResult>());
            Assert.That(await controller.AddUser(this.testDb.UserMaria.Id, form), Is.InstanceOf<UnauthorizedResult>());
            Assert.That(await controller.RemoveUser(roomId), Is.InstanceOf<UnauthorizedResult>());
            Assert.That(await controller.RemoveUser(this.testDb.GuestUser.Id, form), Is.InstanceOf<UnauthorizedResult>());
            Assert.That(await controller.Delete(new ChatRoomModel { Id = roomId }), Is.InstanceOf<UnauthorizedResult>());
            Assert.That(await controller.Edit(roomId, new ChatRoomFormModel { Name = "Hijacked" }), Is.InstanceOf<UnauthorizedResult>());
            Assert.That(await this.dbContext.ChatRoomsUsers.CountAsync(), Is.EqualTo(4));
            Assert.That(await this.dbContext.ChatRooms.CountAsync(), Is.EqualTo(2));
        }

        [Test]
        public async Task Test_Owner_AddsAndRemovesMember()
        {
            using ChatRoomController controller = this.ControllerFor(this.testDb.GuestUser.Id);
            UserFormModel form = new UserFormModel { Id = this.testDb.LondonChatRoom.Id };

            Assert.That(await controller.AddUser(this.testDb.UserMaria.Id, form), Is.InstanceOf<RedirectToActionResult>());
            Assert.That(await controller.AddUser(this.testDb.UserMaria.Id, form), Is.InstanceOf<BadRequestResult>());
            Assert.That(await controller.RemoveUser(this.testDb.UserMaria.Id, form), Is.InstanceOf<RedirectToActionResult>());
            Assert.That(await controller.RemoveUser(this.testDb.UserMaria.Id, form), Is.InstanceOf<BadRequestResult>());
        }

        [Test]
        public async Task Test_MissingRoom_ReturnsNotFound()
        {
            using ChatRoomController controller = this.ControllerFor(this.testDb.GuestUser.Id);

            Assert.That(await controller.Details(999), Is.InstanceOf<NotFoundResult>());
            Assert.That(await controller.AddUser(999), Is.InstanceOf<NotFoundResult>());
            Assert.That(await controller.RemoveUser(this.testDb.UserMaria.Id, new UserFormModel { Id = 999 }), Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task Test_NonMember_CannotSeeRoom()
        {
            using ChatRoomController controller = this.ControllerFor(this.testDb.UserMaria.Id);

            Assert.That(await controller.Details(this.testDb.LondonChatRoom.Id), Is.InstanceOf<UnauthorizedResult>());
        }

        private ChatRoomController ControllerFor(string userId)
        {
            ClaimsPrincipal user = new ClaimsPrincipal(new ClaimsIdentity(
                new[] { new Claim(ClaimTypes.NameIdentifier, userId) }, "Test"));

            return new ChatRoomController(new ChatService(this.dbContext), new UserService(this.dbContext))
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = new DefaultHttpContext { User = user }
                }
            };
        }
    }
}
