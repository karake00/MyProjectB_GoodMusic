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
        readonly IPetsService _pets_service = null;
        readonly IQuotesService _quotes_service = null;
        readonly ILogger<ViewFriendModel> _logger = null;
        public IFriend Friend { get; set; }

        public async Task<IActionResult> OnGetAsync(Guid id)
        {
            Friend = (await _service.ReadFriendAsync(id, false)).Item;

            return Page();
        }

        public async Task<IActionResult> OnPostDeletePetAsync(Guid id, Guid petId)
        {
            await _pets_service.DeletePetAsync(petId);

            _logger.LogInformation("Pet {PetId} deleted from friend {FriendId}", petId, id);

            return RedirectToPage(new { id });
        }

        public async Task<IActionResult> OnPostDeleteQuoteAsync(Guid id, Guid quoteId)
        {
            await _quotes_service.DeleteQuoteAsync(quoteId);

            _logger.LogInformation("Quote {QuoteId} deleted from friend {FriendId}", quoteId, id);

            return RedirectToPage(new { id });
        }



        //Inject services
        public ViewFriendModel(IFriendsService service, IPetsService petsService, IQuotesService quotesService, ILogger<ViewFriendModel> logger)
        {
            _service = service;
            _pets_service = petsService;
            _quotes_service = quotesService;
            _logger = logger;
        }
    }
}