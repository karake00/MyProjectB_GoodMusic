using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using AppMvc.ViewModels;
using Services;
using Models.DTO;
using Azure;
using Models.Interfaces;
using Microsoft.CodeAnalysis.Differencing;

namespace AppMvc.Controllers;

public class FriendController : Controller
{
    readonly IFriendsService _service = null;
    readonly IAddressesService _addressesService = null;
    readonly IPetsService _petsService = null;
    readonly IQuotesService _quotesService = null;
    readonly ILogger<HomeController> _logger;

    public string SelectedCountryId { get; set; }
    public SelectList CountriesSelection1 { get; set; }

    public FriendController(ILogger<HomeController> logger, IFriendsService service, IAddressesService addressesService, IPetsService petsService, IQuotesService quotesService)
    {
        _logger = logger;
        _service = service;
        _petsService = petsService;
        _quotesService = quotesService;
        _addressesService = addressesService;
    }


    public async Task<IActionResult> ListOfFriends(int pagenr = 0, string selectedCountryId = null)
    {
        var vm = new ListOfFriends
        {
            ThisPageNr = pagenr,
            SelectedCountryId = selectedCountryId ?? string.Empty
        };

        var response = await _service.ReadFriendsAsync(vm.UseSeeds, false, null, 0, int.MaxValue);
        var allFriends = response.PageItems.ToList();

        var countries = allFriends
            .Select(friend => friend.Address?.Country)
            .Where(country => !string.IsNullOrWhiteSpace(country))
            .Distinct()
            .OrderBy(country => country);

        vm.CountriesSelection1 = new SelectList(countries, vm.SelectedCountryId);

        var filteredFriends = string.IsNullOrWhiteSpace(vm.SelectedCountryId)
            ? allFriends
            : allFriends
                .Where(friend => friend.Address?.Country == vm.SelectedCountryId)
                .ToList();

        vm.NrOfFriends = filteredFriends.Count;
        vm.UpdatePagination(vm.NrOfFriends);

        vm.Friends = filteredFriends
            .Skip(vm.ThisPageNr * vm.PageSize)
            .Take(vm.PageSize)
            .ToList();

        return View(vm);
    }

    public async Task<IActionResult> ViewFriend(Guid id)
    {
        var mg = await _service.ReadFriendAsync(id, false);

        //Create the viewModel
        var vm = new ViewFriend() { Friend = mg.Item };

        //Render the View
        return View(vm);
    }

    public async Task<IActionResult> EditFriend(Guid id)
    {
        var friend = (await _service.ReadFriendAsync(id, false)).Item;

        var vm = new EditFriend
        {
            Friend = friend,
            FriendInput = new FriendIM
            {
                FriendId = friend.FriendId,
                FirstName = friend.FirstName,
                LastName = friend.LastName,
                Email = friend.Email,
                Birthday = friend.Birthday
            },
            AddressInput = friend.Address is null
                ? null
                : new AddressIM
                {
                    StreetAddress = friend.Address.StreetAddress,
                    ZipCode = friend.Address.ZipCode,
                    City = friend.Address.City,
                    Country = friend.Address.Country
                },
            CountryItems = await PopulateCountryItemsAsync(),
            CityItems = await PopulateCityItemsAsync()
        };

        //Render the View
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveEdit(Guid id, EditFriend vm)
    {
        var friend = (await _service.ReadFriendAsync(id, false)).Item;

        vm.Friend = friend;
        vm.FriendInput.FriendId = id;
        vm.CountryItems = await PopulateCountryItemsAsync();
        vm.CityItems = await PopulateCityItemsAsync();

        if (friend.Address is not null)
        {
            if (vm.AddressInput is null)
            {
                ModelState.AddModelError("AddressInput", "Address details are required.");
            }
            else if (!vm.CountryItems.Any(item => item.Value == vm.AddressInput.Country))
            {
                ModelState.AddModelError("AddressInput.Country", "Choose a country from the list.");
            }
        }

        if (vm.FriendInput.Birthday is DateTime birthday)
        {
            if (birthday.Date > DateTime.Today)
            {
                ModelState.AddModelError("FriendInput.Birthday", "Birthday cannot be in the future.");
            }
            else if (birthday.Year < 1900)
            {
                ModelState.AddModelError("FriendInput.Birthday", "Birthday has to be in year 1900 or later.");
            }
        }

        if (!ModelState.IsValid)
        {
            return View(nameof(EditFriend), vm);
        }

        var friendDto = new FriendCuDto(friend)
        {
            FirstName = vm.FriendInput.FirstName,
            LastName = vm.FriendInput.LastName,
            Email = vm.FriendInput.Email,
            Birthday = vm.FriendInput.Birthday
        };

        try
        {
            friendDto.EnsureValidity();

            if (friend.Address is not null && vm.AddressInput is not null)
            {
                var currentAddress = friend.Address;
                var addressInput = vm.AddressInput;

                var addressChanged =
                    currentAddress.StreetAddress != addressInput.StreetAddress ||
                    currentAddress.ZipCode != addressInput.ZipCode ||
                    currentAddress.City != addressInput.City ||
                    currentAddress.Country != addressInput.Country;

                if (addressChanged)
                {
                    var addressDto = new AddressCuDto
                    {
                        StreetAddress = addressInput.StreetAddress,
                        ZipCode = addressInput.ZipCode,
                        City = addressInput.City,
                        Country = addressInput.Country
                    };

                    addressDto.EnsureValidity();

                    var newAddress = await _addressesService.CreateAddressAsync(addressDto);
                    friendDto.AddressId = newAddress.Item.AddressId;
                }
            }
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(nameof(EditFriend), vm);
        }

        await _service.UpdateFriendAsync(friendDto);

        return RedirectToAction(nameof(ViewFriend), new { id = friend.FriendId });
    }

    private async Task<List<SelectListItem>> PopulateCountryItemsAsync()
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

        var temp = countries
            .Select(c => new SelectListItem
            {
                Value = c,
                Text = c
            })
            .ToList();

        return temp;
    }

    private async Task<List<SelectListItem>> PopulateCityItemsAsync()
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

        var temp = cities
            .Select(c => new SelectListItem
            {
                Value = c,
                Text = c
            })
            .ToList();

        return temp;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePet(Guid petId, EditFriend vm)
    {
        await _petsService.DeletePetAsync(petId);

        return RedirectToAction(nameof(EditFriend), new
        {
            id = vm.FriendInput.FriendId
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteQuote(Guid quoteId, EditFriend vm)
    {
        await _quotesService.DeleteQuoteAsync(quoteId);

        return RedirectToAction(nameof(EditFriend), new
        {
            id = vm.FriendInput.FriendId
        });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new Error { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }


}
