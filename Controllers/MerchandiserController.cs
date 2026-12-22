using MercPass.Models;
using MercPass2.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
//This controller will hold the merchadiser dashboard ,password form and the results page
namespace MercPass.Controllers
{
    [Authorize(Roles = "Merchandiser")]
    public class MerchandiserController : Controller
    {
        private readonly MyWebsiteData _data;
        private readonly UserManager<IdentityUser> _userManager;
        public MerchandiserController(MyWebsiteData data, UserManager<IdentityUser> userManager)
        {

            _data = data;
            _userManager = userManager;
        }
        private string Me => User.Identity?.Name ?? "";
        private IQueryable<PassOut> mine => _data.passOuts.Where(p => p.Name == Me);
        private Task<PassOut?> myPassOut(int iD) => mine.FirstOrDefaultAsync(p => p.EmployeeId == iD);
            
            
          private static bool IsPending(PassOut p) => p.Status == null || p.Status == "Pending ";

        


        public async Task<IActionResult> MerchantDashboard()
        {
            View(await mine.OrderByDescending(p => p.Date).ThenByDescending(p => p.Time).ToListAsync());

            return View();
        }


        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            var list= await mine.OrderByDescending(p => p.Date).ThenByDescending(p => p.Time).ToListAsync();
             
            if(id != null)
            {
                var selected = list.FirstOrDefault(p => p.EmployeeId == id);
                if (selected == null) return NotFound();
                list.Remove(selected);
                list.Insert(0, selected);
                ViewData["Selected Id"] = id;

            }
            return View(list);
        }
        
        //public IActionResult Details()
        //{
        //    return View();
        //}
        
        [HttpGet]
        public IActionResult Create()
        {
            return View(new PassOut());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Reason,Date,Time,ClockedIn,CompanyName")] PassOut model)
        {
            ModelState.Remove(nameof(PassOut.Name));
            if(model.Date<DateOnly.FromDateTime(DateTime.Now))
            {
                ModelState.AddModelError(nameof(model.Date), "The date cannot be in the past");
            }

            if (ModelState.IsValid)
            {
                model.Name = Me;
                model.Status = "Pending";
                _data.passOuts.Add(model);
                await _data.SaveChangesAsync();
                TempData["Success"] = "Passout request sent to the manager";

                return RedirectToAction(nameof(MerchantDashboard), new {id = model.EmployeeId});


            }
            TempData["Error"] = string.Join("|", ModelState.Where(kv => kv.Value!.Errors.Count > 0).Select(kv => kv.Key + ": " + kv.Value!.Errors[0].ErrorMessage));
            return View(model);


        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var p = await mine.FirstOrDefaultAsync(x => x.EmployeeId == id);
            if (p == null) return NotFound();
            if(p.Status != null && p.Status != "Pending")
            {
                TempData["Error"] = "Only Pending requests can be deleted";
                return RedirectToAction(nameof(Details));
            }

            return View(p);
        }
        [HttpPost,ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var p = await mine.FirstOrDefaultAsync(x => x.EmployeeId == id);
            //var p = await myPassOut(id);
            if (p != null && (p.Status == null || p.Status == "Pending")) 
            {
                _data.passOuts.Remove(p);
                await _data.SaveChangesAsync();
                TempData["Success"] = " Pass-out deleted successfully";
            }
            return RedirectToAction(nameof(MerchantDashboard));
        }
    } }
