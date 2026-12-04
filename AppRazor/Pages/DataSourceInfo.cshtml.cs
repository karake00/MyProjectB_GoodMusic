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
        public List<GstUsrInfoFriendsDto> FriendsByCity { get; set; }
        public List<GstUsrInfoPetsDto> PetsByCity { get; set; }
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

            FriendsByCity = Info.Friends
                .Where(friend => friend.Country == "Finland" && friend.City is not null)
                .OrderBy(friend => friend.City)
                .ToList();

            PetsByCity = Info.Pets
                .Where(pet => pet.Country == "Finland" && pet.City is not null)
                .OrderBy(pet => pet.City)
                .ToList();

            return Page();
        }
    }
}
