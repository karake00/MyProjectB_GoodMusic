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

        [BindProperty]
        public bool UseSeeds { get; set; } = true;

        public List<IFriend> Friends { get; set; }

        public int NrOfFriends { get; set; }


        //Pagination
        public int NrOfPages { get; set; }
        public int PageSize { get; } = 10;
        public int ThisPageNr { get; set; } = 0;
        public int PrevPageNr { get; set; } = 0;
        public int NextPageNr { get; set; } = 0;
        public int NrVisiblePages { get; set; } = 0;

        [BindProperty]
        public string SelectedCountryId { get; set; }
        public SelectList CountriesSelection1 { get; set; }

        //will execute on a Get request
        public async Task<IActionResult> OnGetAsync(int pagenr, string selectedCountryId)
        {
            ThisPageNr = pagenr;
            SelectedCountryId = selectedCountryId;

            var response = await _service.ReadFriendsAsync(UseSeeds, false, null, 0, int.MaxValue);
            var allFriends = response.PageItems;

            var countries = allFriends
                .Select(f => f.Address?.Country)
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Distinct()
                .OrderBy(c => c);

            CountriesSelection1 = new SelectList(countries);

            var filteredFriends = string.IsNullOrEmpty(SelectedCountryId)
                ? allFriends
                : allFriends.Where(f => f.Address?.Country == SelectedCountryId).ToList();

            NrOfFriends = filteredFriends.Count;
            UpdatePagination(NrOfFriends);

            Friends = filteredFriends
                .Skip(ThisPageNr * PageSize)
                .Take(PageSize)
                .ToList();

            return Page();
        }

        public Task<IActionResult> OnPostAsync()
        {
            return OnGetAsync(0, SelectedCountryId);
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
