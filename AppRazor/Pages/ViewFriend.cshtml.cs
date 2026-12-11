using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models;
using Models.Interfaces;
using Services;

namespace AppRazor.Pages
{
    public class ViewFriendModel : PageModel
    {
        readonly IFriendsService _service = null;
        readonly ILogger<ViewFriendModel> _logger = null;
        public IFriend Friend { get; set; }

        public async Task<IActionResult> OnGetAsync(Guid id)
        {
            Friend = (await _service.ReadFriendAsync(id, false)).Item;
            
            return Page();
        }

        //Inject services
        public ViewFriendModel(IFriendsService service, ILogger<ViewFriendModel> logger)
        {
            _service = service;
            _logger = logger;
        }
    }
}