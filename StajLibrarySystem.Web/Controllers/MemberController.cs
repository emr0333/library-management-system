using Microsoft.AspNetCore.Mvc;
using StajLibrarySystem.Application.ViewModels.Members;
using StajLibrarySystem.Business.Services;
using StajLibrarySystem.Core;

namespace StajLibrarySystem.Application.Controllers
{
    public sealed class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var members = _memberService.GetAll();

            return View(members);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateMemberViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateMemberViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var member = MapToMember(model);

            _memberService.Add(member);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var member = _memberService.GetById(id);

            if (member is null)
            {
                return NotFound();
            }

            var model = MapToEditViewModel(member);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(EditMemberViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var member = _memberService.GetById(model.Id);

            if (member is null)
            {
                return NotFound();
            }

            MapToMember(model, member);

            _memberService.Update(member);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var member = _memberService.GetById(id);

            if (member is null)
            {
                return NotFound();
            }

            return View(member);
        }

        [HttpPost]
        [ActionName(nameof(Delete))]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var member = _memberService.GetById(id);

            if (member is null)
            {
                return NotFound();
            }

            _memberService.Delete(id);

            return RedirectToAction(nameof(Index));
        }

        private static Member MapToMember(CreateMemberViewModel model)
        {
            return new Member
            {
                FirstName = model.FirstName.Trim(),
                LastName = model.LastName.Trim(),
                Email = model.Email.Trim(),
                PhoneNumber = model.PhoneNumber.Trim()
            };
        }

        private static EditMemberViewModel MapToEditViewModel(Member member)
        {
            return new EditMemberViewModel
            {
                Id = member.Id,
                FirstName = member.FirstName,
                LastName = member.LastName,
                Email = member.Email,
                PhoneNumber = member.PhoneNumber
            };
        }

        private static void MapToMember(
            EditMemberViewModel model,
            Member member)
        {
            member.FirstName = model.FirstName.Trim();
            member.LastName = model.LastName.Trim();
            member.Email = model.Email.Trim();
            member.PhoneNumber = model.PhoneNumber.Trim();
        }
    }
}