using System.Collections.Generic;
using CMCSPrototypeWPF.Models;

namespace CMCSPrototypeWPF.Repositories
{
    public interface IClaimRepository
    {
        IEnumerable<Claim> GetAll();
        Claim GetById(int id);
        void Add(Claim claim);
        void Update(Claim claim);
        int NextId();
        void Save(); // persist to disk
    }
}
