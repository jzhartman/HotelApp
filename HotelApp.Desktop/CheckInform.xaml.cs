using HotelAppLibrary.Data;
using HotelAppLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace HotelApp.Desktop
{
    /// <summary>
    /// Interaction logic for CheckInform.xaml
    /// </summary>
    public partial class CheckInform : Window
    {
        private readonly IDatabaseData db;
        private BookingFullModel _data = null;
        public CheckInform(IDatabaseData db)
        {
            InitializeComponent();
            this.db = db;
        }

        public void PopulateCheckInInfo(BookingFullModel data)
        {
            _data = data;
            firstNameText.Text = data.FirstName;
            lastNameText.Text = data.LastName;
            titleText.Text = data.Title;
            roomNumberText.Text = data.RoomNumber;
            totalCostText.Text = String.Format("{0:C}", data.TotalPrice);

        }

        private void checkInUser_Click(object sender, RoutedEventArgs e)
        {
            db.CheckInGuest(_data.Id);
            this.Close();
        }
    }
}
