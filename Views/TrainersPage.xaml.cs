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
using System.Windows.Navigation;
using System.Windows.Shapes;
using AthleticsHub.Data;

namespace AthleticsHub.Views
{
    public partial class TrainersPage : Page
    {
        private readonly AppDbContext _db;

        public TrainersPage(AppDbContext db)
        {
            _db = db;
            InitializeComponent();
        }
    }
}