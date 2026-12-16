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
        readonly IAddressesService _addressesService = null;
        readonly ILogger<ViewFriendModel> _logger = null;
        public IFriend Friend { get; set; }

        //InputModel (IM) is locally declared classes that contains ONLY the properties of the Model
        //that are bound to the <form> tag
        //EVERY property must be bound to an <input> tag in the <form>
        [BindProperty]
        public FriendIM FriendInput { get; set; }

        [BindProperty]
        public AddressIM AddressInput { get; set; }

        public List<SelectListItem> CountryItems { set; get; } = new();

        public List<SelectListItem> CityItems { set; get; } = new();


        //For Validation
        public ModelValidationResult ValidationResult { get; set; } = new ModelValidationResult(false, null, null);

        #region Constructors
        //Inject services just like in WebApi
        public EditFriend(IFriendsService service, IPetsService petsService, IQuotesService quotesService, IAddressesService addressesService, ILogger<ViewFriendModel> logger)
        {
            _service = service;
            _pets_service = petsService;
            _quotes_service = quotesService;
            _addressesService = addressesService;
            _logger = logger;
        }
        #endregion


        #region HTTP Requests
        public async Task<IActionResult> OnGetAsync(Guid id)
        {
            var friendResponse = await _service.ReadFriendAsync(id, false);

            Friend = friendResponse.Item;
            FriendInput = new FriendIM(friendResponse.Item);

            AddressInput = Friend.Address is null ? new AddressIM() : new AddressIM(Friend.Address);
            await PopulateCountryItemsAsync();
            await PopulateCityItemsAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostSaveAsync()
        {
            //Fetch the existing friend from the database
            var friendResponse = await _service.ReadFriendAsync(FriendInput.FriendId, false);
            var friend = friendResponse.Item;
            Friend = friend;

            await PopulateCountryItemsAsync();
            await PopulateCityItemsAsync();

            var keys = new List<string>
            {
                "FriendInput.FirstName",
                "FriendInput.LastName",
                "FriendInput.Email",
                "FriendInput.Birthday"
            };

            if (friend.Address is not null)
            {
                keys.AddRange(new[]
                {
                    "AddressInput.StreetAddress",
                    "AddressInput.ZipCode",
                    "AddressInput.City",
                    "AddressInput.Country",
                    "AddressInput"
                });

                if (AddressInput is null)
                {
                    ModelState.AddModelError("AddressInput", "Address details are required.");
                }
                else if (!CountryItems.Any(item => item.Value == AddressInput.Country))
                {
                    ModelState.AddModelError("AddressInput.Country", "Choose a country from the list.");
                }
            }

            if (!ModelState.IsValidPartially(out ModelValidationResult validationResult, keys.ToArray()))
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
                        "Birthday cannot be in the future.");

                    return Page();
                }

                if (birthday < new DateTime(1900, 1, 1))
                {
                    ModelState.AddModelError(
                        "FriendInput.Birthday",
                        "Birthday has to be in year 1900 or later.");

                    return Page();
                }
            }

            // Place the form values ​​into the object
            FriendInput.UpdateModel(friend);

            // Convert the object to a DTO and validate it
            var friendDto = new FriendCuDto(friend);
            friendDto.EnsureValidity();

            if (friend.Address is not null && AddressInput is not null)
            {
                var addressDto = AddressInput.CreateCUdto();
                var currentAddress = friend.Address;

                var addressChanged =
                    currentAddress.StreetAddress != AddressInput.StreetAddress ||
                    currentAddress.ZipCode != AddressInput.ZipCode ||
                    currentAddress.City != AddressInput.City ||
                    currentAddress.Country != AddressInput.Country;

                var addressId = currentAddress.AddressId;

                try
                {
                    addressDto.EnsureValidity();

                    if (addressChanged)
                    {
                        var newAddress = await _addressesService.CreateAddressAsync(addressDto);
                        addressId = newAddress.Item.AddressId;
                    }
                }
                catch (ArgumentException ex)
                {
                    ModelState.AddModelError("AddressInput", ex.Message);
                    ModelState.IsValidPartially(out var addressValidationResult, keys.ToArray());
                    ValidationResult = addressValidationResult;
                    return Page();
                }

                friendDto.AddressId = addressId;
            }

            // Saves the changes to the database
            await _service.UpdateFriendAsync(friendDto);

            //Goes back to the updated friend
            return RedirectToPage("/ViewFriend", new { id = FriendInput.FriendId });
        }

        private async Task PopulateCountryItemsAsync()
        {
            var seeded = await _addressesService.ReadAddressesAsync(
                true, false, null, 0, int.MaxValue);
            var notSeeded = await _addressesService.ReadAddressesAsync(
                false, false, null, 0, int.MaxValue);

            var countries = seeded.PageItems
                .Concat(notSeeded.PageItems)
                .Select(address => address.Country)
                .Where(country => !string.IsNullOrWhiteSpace(country))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(country => country, StringComparer.OrdinalIgnoreCase);

            CountryItems = countries
                .Select(c => new SelectListItem
                {
                    Value = c,
                    Text = c
                })
                .ToList();
        }

        private async Task PopulateCityItemsAsync()
        {
            var seeded = await _addressesService.ReadAddressesAsync(
                true, false, null, 0, int.MaxValue);
            var notSeeded = await _addressesService.ReadAddressesAsync(
                false, false, null, 0, int.MaxValue);

            var cities = seeded.PageItems
                .Concat(notSeeded.PageItems)
                .Select(address => address.City)
                .Where(city => !string.IsNullOrWhiteSpace(city))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(city => city, StringComparer.OrdinalIgnoreCase);

            CityItems = cities
                .Select(c => new SelectListItem
                {
                    Value = c,
                    Text = c
                })
                .ToList();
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

        public class AddressIM
        {
            public StatusIM StatusIM { get; set; }

            public Guid AddressId { get; set; }

            [Required(ErrorMessage = "You must provide a real StreetAddress")]
            public string StreetAddress { get; set; }

            [Range(1, int.MaxValue, ErrorMessage = "ZipCode must be greater than zero and only contain numbers.")]
            public int ZipCode { get; set; }

            [Required(ErrorMessage = "You must provide a real City")]
            public string City { get; set; }

            [Required(ErrorMessage = "You must provide a real Country")]
            public string Country { get; set; }


            public AddressIM() { }
            public AddressIM(IAddress model)
            {
                StatusIM = StatusIM.Unchanged;
                AddressId = model.AddressId;
                StreetAddress = model.StreetAddress;
                ZipCode = model.ZipCode;
                City = model.City;
                Country = model.Country;
            }

            //to update the model in database
            public IAddress UpdateModel(IAddress model)
            {
                model.StreetAddress = this.StreetAddress;
                model.ZipCode = this.ZipCode;
                model.City = this.City;
                model.Country = this.Country;
                return model;
            }

            public AddressCuDto CreateCUdto() => new()
            {

                AddressId = null,
                StreetAddress = this.StreetAddress,
                ZipCode = this.ZipCode,
                City = this.City,
                Country = this.Country
            };

        }
        #endregion
    }
}
