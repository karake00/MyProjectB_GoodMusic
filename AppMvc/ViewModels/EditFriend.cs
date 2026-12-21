using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Models.Interfaces;

namespace AppMvc.ViewModels
{
	public class EditFriend
    {
        public IFriend Friend { get; set; }
        public FriendIM FriendInput { get; set; } = new();
        public AddressIM? AddressInput { get; set; }

        public List<SelectListItem> CountryItems { set; get; } = new();

        public List<SelectListItem> CityItems { set; get; } = new();
    }

    public class FriendIM
    {
        public Guid FriendId { get; set; }

        [Required(ErrorMessage = "You must provide a First name")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "You must provide a Last name")]
        public string LastName { get; set; }

        [EmailAddress(ErrorMessage = "You must provide a real email address")]
        public string Email { get; set; }

        [DataType(DataType.Date)]
        public DateTime? Birthday { get; set; }
    }

    public class AddressIM
    {
        [Required(ErrorMessage = "You must provide a real StreetAddress")]
        public string StreetAddress { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "ZipCode must be greater than zero and only contain numbers.")]
        public int ZipCode { get; set; }

        [Required(ErrorMessage = "You must provide a real City")]
        public string City { get; set; }

        [Required(ErrorMessage = "You must provide a real Country")]
        public string Country { get; set; }
    }
}

