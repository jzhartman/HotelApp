using HotelAppLibrary.Data;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Extensions.DependencyInjection;
using HotelAppLibrary.Models;

namespace HotelApp.Desktop
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly IDatabaseData db;

        public MainWindow(IDatabaseData db)
        {
            InitializeComponent();
            this.db = db;
        }

        private void searchForGuest_Click(object sender, RoutedEventArgs e)
        {
            var bookings = db.SearchBookings(lastNameText.Text);
            resultsList.ItemsSource = bookings;
        }

        private void checkInButton_Click(object sender, RoutedEventArgs e)
        {
            var checkinForm = App.serviceProvider.GetService<CheckInform>();
            var model = (BookingFullModel)((Button)e.Source).DataContext;

            checkinForm.PopulateCheckInInfo(model);
            checkinForm.Show();
        }
    }
}