using GymManagment.BLL.ViewModels.Member;
using GymManagment.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.BLL.Services.Interfaces
{
    public interface IMemberService
    {
        // GetAllMembers
        Task<IEnumerable<MemberViewModel>> GetAllAsync(CancellationToken ct = default);

        // Create Member
        Task<bool> CreateMemberAsync(CreateMemberViewModel member, CancellationToken ct = default);
    }
}
