using HotelAppLibrary.Data;
using HotelAppLibrary.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HotelBookingApp.Pages
{
    public class BookRoomModel : PageModel
    {
        private IDatabaseData _db;

        [BindProperty(SupportsGet = true)] public DateTime StartDate { get; set; }
        [BindProperty(SupportsGet = true)] public DateTime EndDate { get; set; }
        [BindProperty(SupportsGet = true)] public int RoomTypeId { get; set; }
        [BindProperty] public string FirstName { get; set; }
        [BindProperty] public string LastName { get; set; }
        [BindProperty] public RoomTypeModel RoomType { get; set; }
        [BindProperty] public decimal TotalPrice { get; set; }


        public BookRoomModel(IDatabaseData db)
        {
            _db = db;
        }
        public void OnGet()
        {
            if (RoomTypeId > 0)
            {
                RoomType = _db.GetRoomTypeById(RoomTypeId);
            }

            TotalPrice = RoomType.Price * (EndDate - StartDate).Days;
        }

        public IActionResult OnPost()
        {
            _db.BookGuest(FirstName, LastName, StartDate, EndDate, RoomTypeId);

            return RedirectToPage("/index");
        }
    }
}
