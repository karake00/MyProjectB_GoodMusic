using System.ComponentModel.DataAnnotations;
using AppMvc.SeidoHelpers;
using Microsoft.AspNetCore.Mvc;
using Models.DTO;

namespace AppMvc.ViewModels
{
	public class DataSourceInfo
    {
        public GstUsrInfoAllDto Info { get; set; }
        public List<GstUsrInfoFriendsDto> FriendsByCountry { get; set; }
        public List<GstUsrInfoFriendsDto> FriendsByCity { get; set; }
        public List<GstUsrInfoPetsDto> PetsByCity { get; set; }
    }
}