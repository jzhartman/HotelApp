using HotelAppLibrary.Data;
using HotelAppLibrary.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HotelBookingApp.Pages
{
    public class ConfirmationModel : PageModel
    {
        private readonly IDatabaseData _db;
        //[BindProperty(SupportsGet = true)] public BookingFullModel booking { get; set; }
        [BindProperty(SupportsGet = true)] public string[] booking {  get; set; }

        public ConfirmationModel(IDatabaseData db)
        {
            _db = db;
        }

        public void OnGet(string[] tempData)
        {
            //var bookingIdText = TempData["bookingId"] as string;
            ///int bookingId = int.Parse(bookingIdText);

            //booking = _db.GetBookingById(bookingId);

            booking = tempData;

        }


        // NOT WORKING!!!!!!!!!!!!!!!!



        public IActionResult OnPost()
        {
            return RedirectToPage("/Index");
        }
    }
}
