

using GymMangementSystem.ViewModels.Members;

namespace GymMangementSystem.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct);
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id,CancellationToken ct = default);

        Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct);
      
    }
}
