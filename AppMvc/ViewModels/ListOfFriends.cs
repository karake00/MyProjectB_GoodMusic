using Models.DTO;
using Microsoft.AspNetCore.Mvc.Rendering;
using Models.Interfaces;

namespace AppMvc.ViewModels
{
    public class ListOfFriends
    {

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

        public string SelectedCountryId { get; set; } = string.Empty;
        public SelectList CountriesSelection1 { get; set; }

        public void UpdatePagination(int nrOfItems)
        {
            NrOfPages = (int)Math.Ceiling((double)nrOfItems / PageSize);
            ThisPageNr = NrOfPages == 0 ? 0 : Math.Clamp(ThisPageNr, 0, NrOfPages - 1);
            PrevPageNr = Math.Max(0, ThisPageNr - 1);
            NextPageNr = NrOfPages == 0 ? 0 : Math.Min(NrOfPages - 1, ThisPageNr + 1);
            NrVisiblePages = Math.Min(10, NrOfPages);
        }
    }
}