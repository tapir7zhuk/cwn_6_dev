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
using AthleticsHub.Data;
using AthleticsHub.Views;

namespace AthleticsHub
{
    public partial class MainWindow : Window
    {
        private readonly AppDbContext _db;

        public MainWindow(AppDbContext db)
        {
            _db = db;
            InitializeComponent();
            MainFrame.Navigate(new MembersPage(_db));
        }

        private void BtnMembers_Click(object sender, RoutedEventArgs e)
            => MainFrame.Navigate(new MembersPage(_db));

        private void BtnSections_Click(object sender, RoutedEventArgs e)
            => MainFrame.Navigate(new SectionsPage(_db));

        private void BtnTrainers_Click(object sender, RoutedEventArgs e)
            => MainFrame.Navigate(new TrainersPage(_db));

        private void BtnReports_Click(object sender, RoutedEventArgs e)
            => MainFrame.Navigate(new ReportsPage(_db));
    }
}