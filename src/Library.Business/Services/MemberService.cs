using System.Threading.Tasks;
using Library.Data;
using Library.Data.Models;

namespace Library.Business.Services
{
    public class MemberService
    {
        private readonly LibraryRepository _repo;

        public MemberService(LibraryRepository repo)
        {
            _repo = repo;
        }

        public async Task<int> RegisterMemberAsync(Member member)
        {
            if (string.IsNullOrWhiteSpace(member.FullName))
                throw new System.ArgumentException("Member name is required");
            return await _repo.AddMemberAsync(member);
        }

        public Task<Member?> GetMemberAsync(int id) => _repo.GetMemberByIdAsync(id);

        public async Task PayFineAsync(int memberId, decimal amount)
        {
            if (amount <= 0) throw new System.ArgumentException("Amount must be positive");
            // reduce outstanding fines by amount
            await _repo.AdjustMemberFinesAsync(memberId, -amount);
        }
    }
}
