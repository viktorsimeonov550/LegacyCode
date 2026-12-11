using System.Linq;
using System.Threading.Tasks;

using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.Home;

using NUnit.Framework;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class HomeServiceTests : UnitTestsBase
    {
        private IHomeService homeService;

        [SetUp]
        public void SetUp()
        {
            this.homeService = new HomeService(this.dbContext);
        }

        [Test]
        public async Task Test_GetUserRooms_ReturnsCorrectChatRooms()
        {
            HomeViewModel model = await this.homeService.GetUserRoomsAsync(this.testDb.GuestUserTwo.Id);

            Assert.That(model.ChatRooms.Select(r => r.Name), Is.EquivalentTo(new[]
            {
                this.testDb.LondonChatRoom.Name,
                this.testDb.UniChatRoom.Name
            }));
            Assert.That(
                model.ChatRooms.Single(r => r.Id == this.testDb.LondonChatRoom.Id).Owner,
                Is.EqualTo(this.testDb.GuestUser.UserName));
        }

        [Test]
        public async Task Test_GetUserRooms_ReturnsEmptyForUserWithoutRooms()
        {
            HomeViewModel model = await this.homeService.GetUserRoomsAsync(this.testDb.UserMaria.Id);

            Assert.That(model.ChatRooms, Is.Empty);
        }
    }
}
