using System.Linq;
using System.Windows;
using CMCSPrototypeWPF.Models;
using CMCSPrototypeWPF.Repositories;
using CMCSPrototypeWPF.Services;

namespace CMCSPrototypeWPF
{
    public partial class MainWindow : Window
    {
        private readonly ClaimService _service;
        private readonly User _lecturer = new() { FullName = "Dr. Jane Smith", Role = "Lecturer" };

        public MainWindow()
        {
            InitializeComponent();
            _service = new ClaimService(new JsonClaimRepository());
            LoadClaims();
        }

        private void LoadClaims()
        {
            ClaimsGrid.ItemsSource = _service.GetAll().Where(c => c.Lecturer?.FullName == _lecturer.FullName).ToList();
        }

        private void NewClaim_Click(object sender, RoutedEventArgs e)
        {
            var win = new NewClaimWindow(_service, _lecturer);
            win.Owner = this;
            win.ShowDialog();
            LoadClaims(); // refresh after submission
        }

        private void OpenCoordinator_Click(object sender, RoutedEventArgs e)
        {
            var coord = new CoordinatorWindow(_service);
            coord.Owner = this;
            coord.Show();
        }
    }
}
