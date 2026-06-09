using System.Net.Http.Headers;
using Exam.Areas.Admin.ViewModels.Member;
using Exam.DAL;
using Exam.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Exam.Areas.Admin.Controllers
{

    [Area("Admin")]
    public class MemberController : Controller
    {
 

        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;
        public MemberController(
        AppDbContext db,
        IWebHostEnvironment env)
        { 
            _db = db;
            _env = env; }
            
    
   
        public async Task <IActionResult> Index()
        {
        List<Member>Members = await _db.Members
            .Include(p => p.Position)
            .ToListAsync();
        return View(Members);
        }





        public async Task<IActionResult> Create()
            
        {
            ViewBag.Positions = await _db.Positions.ToListAsync();
            return View();

        }
        [HttpPost]

        public async Task<IActionResult> Create(CreateMemberVM MemberVm)
        {

            ViewBag.Positions = await _db.Positions.ToListAsync();
            if(MemberVm.ImageFile is null)
            {
                ModelState.AddModelError("ImageFile", "Image is required");
                return View();
            }
            if (MemberVm.ImageFile.ContentType.Contains("image")) 
            {
                ModelState.AddModelError("ImageFile", "File  must be image ");
                return View();
            }
            if (MemberVm.ImageFile.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError("ImageFile", "File size can not exced 2mb ");
                return View();
            }
            if (!ModelState.IsValid) return View();
            Member member = new Member
            {
                Name = MemberVm.Name,
                Surname = MemberVm.Name,
                Description = MemberVm.Description



            };
            //MemberVm.ImageUrl =  MemberVm.ImageFile.SaveImage(_env, "uploads/members");
            await _db.Members.AddAsync(member);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }




        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            Member member = await _db.Members.FindAsync(id);
            member.IsDeleted = true;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }



        [HttpPost]
        public async Task<IActionResult> Restore (int? id)
        {
            Member member = await _db.Members.FindAsync(id);
            member.IsDeleted = true;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }

        //[HttpPost]
        //public async Task<IActionResult> Update(int? id)
        //{

        //    ViewBagPositions = await _db.Positions.ToListAsync();
        //    Member member = await _db.Members.FirstAsync(id);
        //    Update MemmberVnm memberVM = new MemberVm(VM)
        //    {
        //        Name=
        //    }
       }

    }

