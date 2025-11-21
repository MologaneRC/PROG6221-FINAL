using System.Collections.ObjectModel;
using System.Linq;
using CMCSPrototypeWPF.Models;
using CMCSPrototypeWPF.Services;

namespace CMCSPrototypeWPF.ViewModels
{
    public class CoordinatorViewModel
    {
        private readonly ClaimService _service;
        public ObservableCollection<Claim> PendingClaims { get; } = new();

        public CoordinatorViewModel(ClaimService service)
        {
            _service = service;
            Refresh();
        }

        public void Refresh()
        {
            PendingClaims.Clear();
            foreach (var c in _service.GetAll().Where(c => c.Status == ClaimStatus.Submitted || c.Status == ClaimStatus.CoordApproved))
                PendingClaims.Add(c);
        }

        public void Approve(int claimId, string role)
        {
            _service.Approve(claimId, role);
            Refresh();
        }

        public void Reject(int claimId, string role)
        {
            _service.Reject(claimId, role);
            Refresh();
        }
    }
}
