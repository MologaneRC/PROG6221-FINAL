using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.IO;
using CMCSPrototypeWPF.Models;
using CMCSPrototypeWPF.Repositories;
using CMCSPrototypeWPF.Services;

namespace CMCSPrototypeWPF.Tests
{
    [TestClass]
    public class ClaimServiceTests
    {
        private string _tempDb;
        private ClaimService _service;
        private User _lecturer;

        [TestInitialize]
        public void Setup()
        {
            _tempDb = Path.GetTempFileName();
            var repo = new JsonClaimRepository(_tempDb);
            _service = new ClaimService(repo);
            _lecturer = new User { FullName = "Test Lecturer", Role = "Lecturer" };
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (File.Exists(_tempDb)) File.Delete(_tempDb);
        }

        [TestMethod]
        public void SubmitClaim_ComputesTotals()
        {
            var items = new List<ClaimItem>
            {
                new ClaimItem{ Description="A", Hours=2, HourlyRate=100 },
                new ClaimItem{ Description="B", Hours=3, HourlyRate=80 }
            };

            var claim = _service.SubmitClaim(_lecturer, "2025-10", items, new List<string>());

            Assert.AreEqual(5m, claim.TotalHours);
            Assert.AreEqual(2 * 100 + 3 * 80, claim.TotalAmount);
            Assert.AreEqual(ClaimStatus.Submitted, claim.Status);
        }

        [TestMethod]
        public void Approve_Workflow_CoordThenManager()
        {
            var claim = _service.SubmitClaim(_lecturer, "2025-10",
                new List<ClaimItem> { new ClaimItem { Description = "A", Hours = 1, HourlyRate = 100 } },
                new List<string>());

            _service.Approve(claim.ClaimId, "Coordinator");
            Assert.AreEqual(ClaimStatus.CoordApproved, claim.Status);

            _service.Approve(claim.ClaimId, "Manager");
            Assert.AreEqual(ClaimStatus.ManagerApproved, claim.Status);
        }
    }
}
