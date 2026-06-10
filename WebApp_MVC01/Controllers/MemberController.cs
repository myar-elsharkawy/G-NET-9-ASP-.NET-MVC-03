using GymManagment.BLL.Services.Interfaces;
using GymManagment.BLL.ViewModels.Member;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.Contracts;
using System.Threading.Tasks;

namespace WebApp_MVC01.Controllers
{
    public class MemberController : Controller
    {
        // Member service
        private readonly IMemberService _memberService;
        public MemberController(IMemberService memberService)
        {
             _memberService = memberService;
        }
        #region Get Members
        // GET : baseUrl/Members/Index => List all members
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            // service -> get all members
            var members = await _memberService.GetAllAsync(ct);
            return View(members);
        }


        // GET : baseUrl/Members/Details/{id} => Show details of a specific member

        //GET : baseUrl/Members/HealthRecordDetails/{id} => get data of specific member with health record
        #endregion

        #region Create
        //GET : baseUrl/Members/Create => Show form to create a new member
        [HttpGet]
        public IActionResult Create() => View();


        // POST : baseUrl/Members/Create/{member} => Handle form submission to create a new member
        [HttpPost]
        public async Task<IActionResult> CreateMember(CreateMemberViewModel model , CancellationToken ct) {
            if (!ModelState.IsValid) return View(nameof(Create), model);

            var result = await _memberService.CreateMemberAsync(model, ct);
            if (result)
                TempData["SuccessMessage"] = "Member Created Sucessfully";
            else
                TempData["ErrorMessage"] = "Member Failed to be Created";

            return RedirectToAction(nameof(Index));
        
        }
        #endregion

        #region Edit
        // GET : baseUrl/Members/Edit/{id} => edit an existing member

        // POST : baseUrl/Members/Edit/{id} => Handle form submission to update an existing member
        #endregion

        #region Delete
        // GET : BaseUrl/Members/Delete/{id} => show validation page
        #endregion


    }
}
