using System.Threading.Tasks;

using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;
using ChatRoom.WebApp.Claims;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatRoom.WebApp.Controllers
{
    [Authorize]
    public class ChatRoomController : Controller
    {
        private readonly IChatService chatService;
        private readonly IUserService userService;

        public ChatRoomController(IChatService chatService, IUserService userService)
        {
            this.chatService = chatService;
            this.userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            if (await this.chatService.GetChatRoomAsync(id) == null)
            {
                return this.NotFound();
            }

            if (!await this.chatService.IsMemberAsync(id, this.User.Id()))
            {
                return this.Unauthorized();
            }

            return this.View(await this.chatService.GetChatDetailsAsync(id, this.User.Id()));
        }

        [HttpGet]
        public IActionResult Create()
        {
            ChatRoomFormModel model = new ChatRoomFormModel();

            return this.View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ChatRoomFormModel model)
        {
            if (!this.ModelState.IsValid)
            {
                return this.View(model);
            }

            await this.chatService.SaveChatRoomAsync(model, this.User.Id());

            return this.RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            ChatRoomModel room = await this.chatService.GetChatRoomAsync(id);

            return this.OwnerError(room) ?? this.View(room);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(ChatRoomModel model)
        {
            IActionResult error = this.OwnerError(await this.chatService.GetChatRoomAsync(model.Id));
            if (error != null)
            {
                return error;
            }

            await this.chatService.DeleteChatRoomAsync(model.Id);

            return this.RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            ChatRoomModel room = await this.chatService.GetChatRoomAsync(id);

            return this.OwnerError(room) ?? this.View(new ChatRoomFormModel { Name = room.Name });
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, ChatRoomFormModel model)
        {
            IActionResult error = this.OwnerError(await this.chatService.GetChatRoomAsync(id));
            if (error != null)
            {
                return error;
            }

            if (!this.ModelState.IsValid)
            {
                return this.View(model);
            }

            await this.chatService.EditChatRoomAsync(id, model);

            return this.RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> AddUser(int chatRoomId)
        {
            IActionResult error = this.OwnerError(await this.chatService.GetChatRoomAsync(chatRoomId));

            return error ?? this.View(await this.userService.GetUsersToAddAsync(chatRoomId));
        }

        [HttpPost]
        public async Task<IActionResult> AddUser(string userId, UserFormModel model)
        {
            IActionResult error = this.OwnerError(await this.chatService.GetChatRoomAsync(model.Id));
            if (error != null)
            {
                return error;
            }

            if (!await this.userService.AddUserToRoomAsync(model.Id, userId))
            {
                return this.BadRequest();
            }

            return this.RedirectToAction(nameof(Details), new { id = model.Id });
        }

        [HttpGet]
        public async Task<IActionResult> RemoveUser(int chatRoomId)
        {
            IActionResult error = this.OwnerError(await this.chatService.GetChatRoomAsync(chatRoomId));

            return error ?? this.View(await this.userService.GetUsersToRemoveAsync(chatRoomId));
        }

        [HttpPost]
        public async Task<IActionResult> RemoveUser(string userId, UserFormModel model)
        {
            IActionResult error = this.OwnerError(await this.chatService.GetChatRoomAsync(model.Id));
            if (error != null)
            {
                return error;
            }

            if (!await this.userService.RemoveUserFromRoomAsync(model.Id, userId))
            {
                return this.BadRequest();
            }

            return this.RedirectToAction(nameof(Details), new { id = model.Id });
        }

        // Null when the current user owns the room.
        private IActionResult OwnerError(ChatRoomModel room)
        {
            if (room == null)
            {
                return this.NotFound();
            }

            return room.Owner == this.User.Id() ? null : this.Unauthorized();
        }
    }
}
