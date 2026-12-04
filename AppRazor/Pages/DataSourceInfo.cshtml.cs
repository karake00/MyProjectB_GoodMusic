using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models;
using Models.DTO;
using Models.Interfaces;
using Services;

namespace AppRazor.Pages
{
	public class DataSourceInfoModel : PageModel
    {
        public Models.DTO.GstUsrInfoAllDto Info { get; set; }
        public List<GstUsrInfoFriendsDto> FriendsByCountry { get; set; }
        readonly ILogger<IndexModel> _logger;
        readonly IAdminService _service = null;

        public DataSourceInfoModel(ILogger<IndexModel> logger, IAdminService service)
        {
            _logger = logger;
            _service = service;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            Info = (await _service.GuestInfoAsync()).Item;
            FriendsByCountry = Info.Friends
                .Where(friend => friend.Country is not null && friend.City is null)
                .OrderBy(friend => friend.Country)
                .ToList();

            return Page();
        }
    }
}
