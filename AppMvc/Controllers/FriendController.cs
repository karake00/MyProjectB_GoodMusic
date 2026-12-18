using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using AppMvc.ViewModels;
using Services;
using Models;

namespace AppMvc.Controllers;

public class FriendController : Controller
{
    readonly IFriendsService _service = null;
    readonly ILogger<HomeController> _logger;

    public string SelectedCountryId { get; set; }
    public SelectList CountriesSelection1 { get; set; }

    public FriendController(ILogger<HomeController> logger, IFriendsService service)
    {
        _logger = logger;
        _service = service;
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

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new Error { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
