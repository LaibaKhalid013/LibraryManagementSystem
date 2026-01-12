using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Models.Interfaces;
using LibraryManagementSystem.Areas.Identity.Data;
using System.Threading.Tasks;
using System.Linq;

namespace LibraryManagementSystem.Controllers
{
    [Authorize]
    public class MemberController : Controller
    {
        private readonly IMemberRepository _memberRepository;
        private readonly UserManager<ApplicationUser> _userManager;

        public MemberController(
            IMemberRepository memberRepository,
            UserManager<ApplicationUser> userManager)
        {
            _memberRepository = memberRepository;
            _userManager = userManager;
        }

        [Authorize(Policy = "Member.Read")]
        public IActionResult Index()
        {
            var members = _memberRepository.GetAll();
            return View(members);
        }

        [Authorize(Policy = "Member.Profile")]
        public async Task<IActionResult> MyProfile()
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userManager.GetUserAsync(User);
            
            if (string.IsNullOrEmpty(userId))
            {
                TempData["ErrorMessage"] = "User not found.";
                return RedirectToAction("Index", "Home");
            }
            
            var member = _memberRepository.GetByUserId(userId);
            
            if (member == null && !string.IsNullOrEmpty(user?.Email))
            {
                member = new Member
                {
                    UserId = userId,
                    FullName = user.Email?.Split('@')[0] ?? "Member",
                    Email = user.Email ?? "",
                    MembershipDate = DateTime.Now.Date,
                    IsActive = true
                };
                
                _memberRepository.Add(member);
                TempData["SuccessMessage"] = "Your member profile has been created!";
            }

            return View(member);
        }

        [Authorize(Policy = "Member.Read")]
        public IActionResult Details(int id)
        {
            var member = _memberRepository.GetById(id);
            if (member == null) return NotFound();
            return View(member);
        }

        [Authorize(Policy = "Member.Write")]
        public IActionResult Add()
        {
            return View(new Member
            {
                MembershipDate = DateTime.Now.Date,
                IsActive = true
            });
        }

        [HttpPost]
        [Authorize(Policy = "Member.Write")]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Member member)
        {
            ModelState.Remove("UserId");
            ModelState.Remove("User");
            
            if (ModelState.IsValid)
            {
                var existingMember = _memberRepository.GetByEmail(member.Email);
                if (existingMember != null)
                {
                    ModelState.AddModelError("Email", "Email already exists in the system.");
                    return View(member);
                }
                
                if (member.MembershipDate > DateTime.Now.Date)
                {
                    ModelState.AddModelError("MembershipDate", "Membership date cannot be in the future.");
                    return View(member);
                }

                member.UserId = null;
                member.MembershipDate = member.MembershipDate.Date;
                
                _memberRepository.Add(member);
                TempData["SuccessMessage"] = $"Member '{member.FullName}' added successfully!";
                
                
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }

        [HttpGet]
        [Authorize(Policy = "Member.Profile")]
        public IActionResult EditMyProfile()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                TempData["ErrorMessage"] = "User not found.";
                return RedirectToAction(nameof(MyProfile));
            }
            
            var member = _memberRepository.GetByUserId(userId);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Profile not found.";
                return RedirectToAction(nameof(MyProfile));
            }

            return View("EditMember", member);
        }

        [HttpPost]
        [Authorize(Policy = "Member.Profile")]
        [ValidateAntiForgeryToken]
        public IActionResult EditMyProfile(Member member)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                TempData["ErrorMessage"] = "User not found.";
                return RedirectToAction(nameof(MyProfile));
            }
            
            var existingMember = _memberRepository.GetByUserId(userId);
            if (existingMember == null || existingMember.MemberId != member.MemberId)
            {
                TempData["ErrorMessage"] = "Unauthorized access.";
                return RedirectToAction(nameof(MyProfile));
            }

            if (member.Email != existingMember.Email)
            {
                var emailExists = _memberRepository.GetAll()
                    .Any(m => m.Email?.ToLower() == member.Email?.ToLower() && m.MemberId != member.MemberId);
                
                if (emailExists)
                {
                    ModelState.AddModelError("Email", "Email already exists in the system.");
                    return View("EditMember", member);
                }
            }

            if (ModelState.IsValid)
            {
                member.UserId = existingMember.UserId;
                member.IsActive = existingMember.IsActive;
                member.MembershipDate = existingMember.MembershipDate;
                
                _memberRepository.Update(member);
                TempData["SuccessMessage"] = "Profile updated successfully!";
                return RedirectToAction(nameof(MyProfile));
            }

            return View("EditMember", member);
        }

        [HttpGet]
        [Authorize(Policy = "Member.Write")]
        public IActionResult Edit(int id)
        {
            var member = _memberRepository.GetById(id);
            if (member == null) return NotFound();
            return View("EditAdmin", member);
        }

        [HttpPost]
        [Authorize(Policy = "Member.Write")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Member member)
        {
            ModelState.Remove("UserId");
            ModelState.Remove("User");
            
            if (id != member.MemberId) return NotFound();
            
            var existingMember = _memberRepository.GetById(id);
            if (existingMember == null) return NotFound();
            
            if (member.Email != existingMember.Email)
            {
                var emailExists = _memberRepository.GetAll()
                    .Any(m => m.Email?.ToLower() == member.Email?.ToLower() && m.MemberId != member.MemberId);
                
                if (emailExists)
                {
                    ModelState.AddModelError("Email", "Email already exists in the system.");
                    return View("EditAdmin", member);
                }
            }
            
            if (member.MembershipDate > DateTime.Now.Date)
            {
                ModelState.AddModelError("MembershipDate", "Membership date cannot be in the future.");
                return View("EditAdmin", member);
            }
            
            if (ModelState.IsValid)
            {
                member.UserId = existingMember.UserId;
                member.MembershipDate = member.MembershipDate.Date;
                
                _memberRepository.Update(member);
                TempData["SuccessMessage"] = "Member updated successfully!";
                return RedirectToAction(nameof(Index));
            }

            return View("EditAdmin", member);
        }

        [HttpGet]
        [Authorize(Policy = "Member.Delete")]
        public IActionResult Delete(int id)
        {
            var member = _memberRepository.GetById(id);
            if (member == null) return NotFound();
            return View(member);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Policy = "Member.Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var member = _memberRepository.GetById(id);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                _memberRepository.Delete(id);
                TempData["SuccessMessage"] = $"Member '{member.FullName}' deleted successfully.";
            }
            catch (Microsoft.Data.SqlClient.SqlException sqlEx) 
            {
                if (sqlEx.Number == 547)
                {
                    TempData["ErrorMessage"] = 
                        $"Cannot delete member '{member.FullName}' because they have borrowing records. " +
                        "Please delete their issue history first from the Issue Records section.";
                }
                else
                {
                    TempData["ErrorMessage"] = "A database error occurred. Please try again.";
                }
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error deleting member: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Policy = "Member.Read")]
        public IActionResult Search(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                var allMembers = _memberRepository.GetAll();
                return PartialView("_MemberTable", allMembers);
            }

            var members = _memberRepository.SearchByName(name);
            return PartialView("_MemberTable", members);
        }

        [HttpPost]
        [Authorize(Policy = "Member.Write")]
        public IActionResult ToggleStatus(int id)
        {
            try
            {
                _memberRepository.ToggleStatus(id);
                var updatedMember = _memberRepository.GetById(id);
                
                return Json(new 
                { 
                    success = true, 
                    isActive = updatedMember?.IsActive ?? false,
                    message = $"Member status changed to {(updatedMember?.IsActive == true ? "Active" : "Inactive")}"
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }
    }
}