using HotelAppLibrary.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using HotelAppLibrary.Data;
using System.ComponentModel.DataAnnotations;

namespace HotelBookingApp.Pages
{
    public class RoomSearchModel : PageModel
    {
        private IDatabaseData _db;

        [DataType(DataType.Date)] [BindProperty (SupportsGet = true)] public DateTime StartDate { get; set; } = DateTime.Now;
        [DataType(DataType.Date)] [BindProperty (SupportsGet = true)] public DateTime EndDate { get; set; } = DateTime.Now.AddDays(1);
        [BindProperty] public List<RoomTypeModel> AvailableRoomTypes { get; set; }
        [BindProperty (SupportsGet = true)] public bool SearchEnabled { get; set; } = false;

        public RoomSearchModel(IDatabaseData db)
        {
            _db = db;
        }
        public void OnGet()
        {
            if (SearchEnabled)
            {
                AvailableRoomTypes = _db.GetAvailableRoomTypes(StartDate, EndDate);

            }
        }

        public IActionResult OnPost()
        {
            return RedirectToPage(new {SearchEnabled = true, StartDate, EndDate });
        }
    }
}
