using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CMCSPrototypeWPF.Models;
using CMCSPrototypeWPF.Repositories;

namespace CMCSPrototypeWPF.Services
{
    public class ClaimService
    {
        private readonly IClaimRepository _repo;
        private readonly HashSet<string> _allowedExt = new(new[] { ".pdf", ".docx", ".xlsx" }, StringComparer.OrdinalIgnoreCase);
        private const long MaxBytes = 10 * 1024 * 1024; // 10 MB

        public ClaimService(IClaimRepository repo) { _repo = repo; }

        public IEnumerable<Claim> GetAll() => _repo.GetAll();

        public Claim SubmitClaim(User lecturer, string claimMonth, IEnumerable<ClaimItem> items, IEnumerable<string> documentPaths)
        {
            if (lecturer == null || lecturer.Role != "Lecturer")
                throw new InvalidOperationException("Only Lecturers can submit claims.");
            if (string.IsNullOrWhiteSpace(claimMonth)) throw new ArgumentException("Claim month is required.");
            if (items == null || !items.Any()) throw new ArgumentException("At least one claim item is required.");

            var totalHours = items.Sum(i => i.Hours);
            var totalAmount = items.Sum(i => i.Hours * i.HourlyRate);

            var claim = new Claim
            {
                ClaimId = _repo.NextId(),
                Lecturer = lecturer,
                ClaimMonth = claimMonth,
                TotalHours = totalHours,
                TotalAmount = totalAmount,
                Status = ClaimStatus.Submitted,
                Items = items.ToList(),
                Documents = new List<Document>()
            };

            // attach docs
            if (documentPaths != null)
            {
                foreach (var path in documentPaths)
                {
                    if (string.IsNullOrWhiteSpace(path)) continue;
                    ValidateFile(path);
                    claim.Documents.Add(new Document
                    {
                        FileName = Path.GetFileName(path),
                        UploadedBy = lecturer.FullName
                    });
                }
            }

            _repo.Add(claim);
            return claim;
        }

        public void Approve(int claimId, string role) // "Coordinator" or "Manager"
        {
            var claim = _repo.GetById(claimId) ?? throw new ArgumentException("Claim not found.");
            if (role == "Coordinator")
            {
                if (claim.Status != ClaimStatus.Submitted)
                    throw new InvalidOperationException("Only Submitted claims can be coordinator-approved.");
                claim.Status = ClaimStatus.CoordApproved;
            }
            else if (role == "Manager")
            {
                if (claim.Status != ClaimStatus.CoordApproved)
                    throw new InvalidOperationException("Manager can approve only after Coordinator approval.");
                claim.Status = ClaimStatus.ManagerApproved;
            }
            else throw new ArgumentException("Invalid role.");

            _repo.Update(claim);
        }

        public void Reject(int claimId, string role)
        {
            var claim = _repo.GetById(claimId) ?? throw new ArgumentException("Claim not found.");
            // In this simple flow any stage can reject to send back
            claim.Status = ClaimStatus.Rejected;
            _repo.Update(claim);
        }

        public void Settle(int claimId)
        {
            var claim = _repo.GetById(claimId) ?? throw new ArgumentException("Claim not found.");
            if (claim.Status != ClaimStatus.ManagerApproved)
                throw new InvalidOperationException("Only manager-approved claims can be settled.");
            claim.Status = ClaimStatus.Settled;
            _repo.Update(claim);
        }

        public void ValidateFile(string path)
        {
            var fi = new FileInfo(path);
            if (!fi.Exists) throw new FileNotFoundException("File not found.", path);
            if (fi.Length > MaxBytes) throw new InvalidOperationException("File exceeds 10 MB limit.");
            if (!_allowedExt.Contains(fi.Extension))
                throw new InvalidOperationException("File type not allowed. Use .pdf, .docx, or .xlsx.");
        }
    }
}
