using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using AppRazor.SeidoHelpers;
using Newtonsoft.Json;
using Services;
using Models.DTO;
using Models.Interfaces;

namespace AppRazor.Pages
{
    public class EditFriend : PageModel
    {
        readonly IFriendsService _service = null;
        readonly IPetsService _pets_service = null;
        readonly IQuotesService _quotes_service = null;
        readonly ILogger<ViewFriendModel> _logger = null;
        public IFriend Friend { get; set; }

        //InputModel (IM) is locally declared classes that contains ONLY the properties of the Model
        //that are bound to the <form> tag
        //EVERY property must be bound to an <input> tag in the <form>
        [BindProperty]
        public FriendIM FriendInput { get; set; }


        //For Validation
        public ModelValidationResult ValidationResult { get; set; } = new ModelValidationResult(false, null, null);


        #region HTTP Requests
        public async Task<IActionResult> OnGetAsync(Guid id)
        {
            var friendResponse = await _service.ReadFriendAsync(id, false);

            Friend = friendResponse.Item;
            FriendInput = new FriendIM(friendResponse.Item);

            return Page();
        }

        public async Task<IActionResult> OnPostSaveAsync()
        {
            string[] keys = { "FriendInput.FirstName",
                              "FriendInput.LastName",
                              "FriendInput.Email",
                              "FriendInput.Birthday"
                            };

            if (!ModelState.IsValidPartially(out ModelValidationResult validationResult, keys))
            {
                ValidationResult = validationResult;
                return Page();
            }
            if (FriendInput.Birthday.HasValue)
            {
                var birthday = FriendInput.Birthday.Value.Date;

                if (birthday > DateTime.Today)
                {
                    ModelState.AddModelError(
                        "FriendInput.Birthday",
                        "Födelsedatum kan inte vara i framtiden.");

                    return Page();
                }

                if (birthday < new DateTime(1900, 1, 1))
                {
                    ModelState.AddModelError(
                        "FriendInput.Birthday",
                        "Födelsedatum måste vara år 1900 eller senare.");

                    return Page();
                }
            }

            //Fetch the existing friend from the database
            var friendResponse = await _service.ReadFriendAsync(FriendInput.FriendId, false);
            var friend = friendResponse.Item;

            // Place the form values ​​into the object
            FriendInput.UpdateModel(friend);

            // Convert the object to a DTO and validate it
            var friendDto = new FriendCuDto(friend);
            friendDto.EnsureValidity();

            // Saves the changes to the database
            await _service.UpdateFriendAsync(friendDto);

            //Goes back to the updated friend
            return RedirectToPage("/ViewFriend", new { id = FriendInput.FriendId });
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


        #endregion

        #region Constructors
        //Inject services just like in WebApi
        public EditFriend(IFriendsService service, IPetsService petsService, IQuotesService quotesService, ILogger<ViewFriendModel> logger)
        {
            _service = service;
            _pets_service = petsService;
            _quotes_service = quotesService;
            _logger = logger;
        }
        #endregion

        #region Input Model
        //InputModel (IM) is locally declared classes that contains ONLY the properties of the Model
        //that are bound to the <form> tag
        //EVERY property must be bound to an <input> tag in the <form>
        //These classes are in center of ModelBinding and Validation
        public enum StatusIM { Unknown, Unchanged, Inserted, Modified, Deleted }
        public class FriendIM
        {
            public StatusIM StatusIM { get; set; }

            public Guid FriendId { get; set; }

            [Required(ErrorMessage = "You must provide a First name")]
            public string FirstName { get; set; }

            [Required(ErrorMessage = "You must provide a Last name")]
            public string LastName { get; set; }

            [EmailAddress(ErrorMessage = "You must provide a real email address")]
            public string Email { get; set; }

            [DataType(DataType.Date)]
            public DateTime? Birthday { get; set; }


            public FriendIM() { }
            public FriendIM(IFriend model)
            {
                StatusIM = StatusIM.Unchanged;
                FriendId = model.FriendId;
                FirstName = model.FirstName;
                LastName = model.LastName;
                Email = model.Email;
                Birthday = model.Birthday;
            }

            //to update the model in database
            public IFriend UpdateModel(IFriend model)
            {
                model.FirstName = this.FirstName;
                model.LastName = this.LastName;
                model.Email = this.Email;
                model.Birthday = this.Birthday;
                return model;
            }

            public FriendCuDto CreateCUdto() => new()
            {

                FriendId = null,
                FirstName = this.FirstName,
                LastName = this.LastName,
                Email = this.Email
            };

        }
        #endregion
    }
}
