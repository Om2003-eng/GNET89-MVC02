using GymMangementSystem.Data;
using GymMangementSystem.Models;
using GymMangementSystem.Respiratories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymMangementSystem.Respiratories.Classes
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> Predicate, CancellationToken ct)
        {
            return await _dbContext.Memberships.AnyAsync(Predicate, ct);
        }
    }
}
