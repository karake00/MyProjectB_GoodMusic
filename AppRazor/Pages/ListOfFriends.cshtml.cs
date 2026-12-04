using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Models.Interfaces;
using Services;

namespace AppRazor.Pages
{
    public class ListOfFriendsModel : PageModel
    {
        readonly IFriendsService _service = null;
        readonly ILogger<ListOfFriendsModel> _logger = null;

        public bool UseSeeds { get; set; } = true;

        public List<IFriend> Friends { get; set; }

        public int NrOfFriends { get; set; }

        public SelectList CountriesSelection1 { get; set; }

        [BindProperty]
        public string SelectedCountryId { get; set; }

        //Pagination
        public int NrOfPages { get; set; }
        public int PageSize { get; } = 10;

        public int ThisPageNr { get; set; } = 0;
        public int PrevPageNr { get; set; } = 0;
        public int NextPageNr { get; set; } = 0;
        public int NrVisiblePages { get; set; } = 0;

        //will execute on a Get request
        public async Task<IActionResult> OnGetAsync(int pagenr)
        {
            ThisPageNr = pagenr;

            //Use the Service
            var resp = await _service.ReadFriendsAsync(UseSeeds, false, null, ThisPageNr, PageSize);
            Friends = resp.PageItems;

            var countries = Friends
                .Select(f => f.Address?.Country)
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Distinct()
                .OrderBy(c => c)
                .ToList();
        
            CountriesSelection1 = new SelectList(countries);

            NrOfFriends = resp.DbItemsCount;

            //Pagination
            UpdatePagination(resp.DbItemsCount);

            return Page();
        }

        public async Task<IActionResult> OnPost()
        {
            await OnGetAsync(ThisPageNr);
            GetFriendsInCountry();

            return Page();
        }

        public void GetFriendsInCountry()
        {
            Friends = Friends
                .Where(friend => friend.Address?.Country == SelectedCountryId)
                .ToList();
        }

        private void UpdatePagination(int nrOfItems)
        {
            //Pagination
            NrOfPages = (int)Math.Ceiling((double)nrOfItems / PageSize);
            PrevPageNr = Math.Max(0, ThisPageNr - 1);
            NextPageNr = Math.Min(NrOfPages - 1, ThisPageNr + 1);
            NrVisiblePages = Math.Min(10, NrOfPages);
        }

        //Inject services just like in WebApi
        public ListOfFriendsModel(IFriendsService service, ILogger<ListOfFriendsModel> logger)
        {
            _service = service;
            _logger = logger;
        }
    }
}
