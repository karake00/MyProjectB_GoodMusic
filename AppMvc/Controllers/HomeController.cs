using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AppMvc.ViewModels;
using Services;

namespace AppMvc.Controllers;

public class HomeController : Controller
{
    readonly ILogger<HomeController> _logger;
    readonly IAdminService _service = null;

    public HomeController(ILogger<HomeController> logger, IAdminService service)
    {
        _logger = logger;
        _service = service;
    }

    public async Task<IActionResult> Index()
    {
        return View();
    }

    public async Task<IActionResult> DataSourceInfo()
    {
        var info = (await _service.GuestInfoAsync()).Item;
        
        var vm = new DataSourceInfo
        {
            Info = info,
            FriendsByCountry = info.Friends
                .Where(friend => friend.Country is not null && friend.City is null)
                .OrderBy(friend => friend.Country)
                .ToList(),
            FriendsByCity = info.Friends
                .Where(friend => friend.Country == "Finland" && friend.City is not null)
                .OrderBy(friend => friend.City)
                .ToList(),
            PetsByCity = info.Pets
                .Where(pet => pet.Country == "Finland" && pet.City is not null)
                .OrderBy(pet => pet.City)
                .ToList()
        };

        return View(vm);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new Error { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
