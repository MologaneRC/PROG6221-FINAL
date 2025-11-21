using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using CMCSPrototypeWPF.Models;

namespace CMCSPrototypeWPF.Repositories
{
    public class JsonClaimRepository : IClaimRepository
    {
        private readonly string _dbPath;
        private readonly List<Claim> _claims;

        public JsonClaimRepository(string dbPath = "claims_db.json")
        {
            _dbPath = dbPath;
            _claims = File.Exists(_dbPath)
                ? JsonSerializer.Deserialize<List<Claim>>(File.ReadAllText(_dbPath),
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Claim>()
                : Seed(); // seed a few records for demo
            Save();
        }

        private List<Claim> Seed()
        {
            var lecturer = new User { FullName = "Dr. Jane Smith", Role = "Lecturer" };
            return new List<Claim>
            {
                new Claim { ClaimId=1, Lecturer=lecturer, ClaimMonth="2025-09", TotalHours=8, TotalAmount=800, Status=ClaimStatus.Submitted },
                new Claim { ClaimId=2, Lecturer=lecturer, ClaimMonth="2025-08", TotalHours=12, TotalAmount=1200, Status=ClaimStatus.Settled }
            };
        }

        public IEnumerable<Claim> GetAll() => _claims.OrderByDescending(c => c.ClaimId);

        public Claim GetById(int id) => _claims.FirstOrDefault(c => c.ClaimId == id);

        public void Add(Claim claim)
        {
            _claims.Add(claim);
            Save();
        }

        public void Update(Claim claim)
        {
            var idx = _claims.FindIndex(c => c.ClaimId == claim.ClaimId);
            if (idx >= 0) _claims[idx] = claim;
            Save();
        }

        public int NextId() => _claims.Any() ? _claims.Max(c => c.ClaimId) + 1 : 1;

        public void Save()
        {
            var json = JsonSerializer.Serialize(_claims, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_dbPath, json);
        }
    }
}
