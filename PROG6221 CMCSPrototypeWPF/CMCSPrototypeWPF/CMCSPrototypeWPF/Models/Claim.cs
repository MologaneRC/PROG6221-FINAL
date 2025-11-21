using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CMCSPrototypeWPF.Models
{
    public class Claim : INotifyPropertyChanged
    {
        public int ClaimId { get; set; }
        public User Lecturer { get; set; }
        public string ClaimMonth { get; set; }
        public decimal TotalHours { get; set; }
        public decimal TotalAmount { get; set; }

        private ClaimStatus _status = ClaimStatus.Submitted;
        public ClaimStatus Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(); }
        }

        public List<ClaimItem> Items { get; set; } = new();
        public List<Document> Documents { get; set; } = new();

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
