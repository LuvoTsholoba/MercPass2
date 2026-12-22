using MercPass2.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;
using MercPass.Models;

namespace MercPass2.Controllers
{
    public class ManagerController : Controller
    {
        private readonly MyWebsiteData _data;
        //private readonly UserManager<IdentityUser> _userManager;

        public ManagerController(MyWebsiteData data, UserManager<IdentityUser> userManager)
        {
            _data = data;
            //_userManager = userManager;
        }
        [HttpGet]
        public async Task<IActionResult> ManagerDashBoard() =>  View(await _data.passOuts.OrderByDescending(p => p.Date).ThenByDescending(p => p.Time).ToListAsync());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> updateStatus(int id, string status, string managerName)
        {
           
            managerName = (managerName ?? "").Trim();
            if (status != "Approved" && status != "Declined")
            {
                TempData["Error"] = "Please choose Yes or No";
                return RedirectToAction(nameof(ManagerDashBoard));
            }
            if (managerName.Length == 0 || managerName.Length > 60)
            {
                TempData["Error"] = "Please enter your name less than  60 characters";
                TempData["Error"] = $"id={id} | status={status} | name=[{managerName}]";
                return RedirectToAction(nameof(ManagerDashBoard));

            }
            var p = await _data.passOuts.FindAsync(id);
            if (p == null) return NotFound();
            p.Status = status;
            p.managersName = managerName;
            p.ManagersTime = TimeOnly.FromDateTime(DateTime.Now);
            p.ManagersDate = DateOnly.FromDateTime(DateTime.Now);
            await _data.SaveChangesAsync();

            TempData["Success"] = status == "Approved" ? "Pass-out approved." : "Pass-out declined.";
            return RedirectToAction(nameof(ManagerDashBoard));
        }
        [HttpGet]
        public async Task<IActionResult> DownloadCsv()
        {
            var rows =await _data.passOuts.OrderBy(p => p.Date).ThenBy(p => p.Time).ToListAsync();
            var sb = new StringBuilder();
            sb.AppendLine("EmployeeNo Merchandiser Reason Date Left Approved Decided  Decision Date Decision Time");

            foreach(var p  in rows)
            {
                var s = p.Status ?? "Pending";
                var decided = s != "Pending";

                sb.AppendLine(string.Join(",", new[]
                {
               Csv(p.EmployeeId.ToString()),
                Csv(p.Name),
                Csv(p.Reason),
                Csv(p.Date.ToString("yyyy-MM-dd")),
                Csv(p.ClockedIn.ToString("HH:mm")),
                Csv(s == "Approved" ? "Yes": s == "Declined " ? "No": "Pending"),
                Csv(decided ? p.managersName: ""),
                Csv(decided ? p.ManagersTime.ToString("HH:mm") : ""),
                Csv(decided ? p.ManagersDate.ToString("yyyy-MM-dd") : ""),
                 
                }

                ));
            }
            var bytes = Encoding.UTF8.GetPreamble()
                .Concat(Encoding.UTF8.GetBytes(sb.ToString()))
                .ToArray();

            return File(bytes, "text/csv", $"PassOuts_{DateTime.Now:yyyyMMdd}.csv");

        }
        private static string Csv(string? value)
        {
            value ??= "";
            if (value.Length > 0 && "=+-@".Contains(value[0])) value = "'" + value;
            return "\"" + value.Replace("\"","\"\"") + "\"";
        }
        
    }
}
