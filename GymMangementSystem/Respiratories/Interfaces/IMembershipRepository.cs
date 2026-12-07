using GymMangementSystem.Models;
using System.Linq.Expressions;

namespace GymMangementSystem.Respiratories.Interfaces
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> Predicate, CancellationToken ct);

    }
}
