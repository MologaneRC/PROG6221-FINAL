using System.Linq;
using System.Windows;
using CMCSPrototypeWPF.Models;
using CMCSPrototypeWPF.Services;
using CMCSPrototypeWPF.ViewModels;

namespace CMCSPrototypeWPF
{
    public partial class CoordinatorWindow : Window
    {
        private readonly CoordinatorViewModel _vm;

        public CoordinatorWindow(ClaimService service)
        {
            InitializeComponent();
            _vm = new CoordinatorViewModel(service);
            PendingGrid.ItemsSource = _vm.PendingClaims;
        }

        private string SelectedRole()
        {
            var item = RoleBox.SelectedItem as System.Windows.Controls.ComboBoxItem;
            return item?.Content?.ToString() ?? "Coordinator";
        }

        private Claim SelectedClaim()
        {
            return PendingGrid.SelectedItem as Claim;
        }

        private void Refresh_Click(object sender, RoutedEventArgs e) => _vm.Refresh();

        private void Approve_Click(object sender, RoutedEventArgs e)
        {
            var claim = SelectedClaim();
            if (claim == null) { MessageBox.Show("Select a claim first."); return; }
            try
            {
                _vm.Approve(claim.ClaimId, SelectedRole());
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message, "Approve Error");
            }
        }

        private void Reject_Click(object sender, RoutedEventArgs e)
        {
            var claim = SelectedClaim();
            if (claim == null) { MessageBox.Show("Select a claim first."); return; }
            try
            {
                _vm.Reject(claim.ClaimId, SelectedRole());
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message, "Reject Error");
            }
        }
    }
}
