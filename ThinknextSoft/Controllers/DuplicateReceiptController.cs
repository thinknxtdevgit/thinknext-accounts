using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ThinknextSoft.Dbcontext;
using ThinknextSoft.Models;
using System.Linq;
using Microsoft.AspNetCore.Authorization;

namespace ThinknextSoft.Controllers
{
    [Authorize]
    public class DuplicateReceiptController : Controller
    {
        private readonly AppDbcontext _context;

        public DuplicateReceiptController(AppDbcontext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Duplicateprint()
        {
            LoadDropdowns();
            return View(new LedgerAdmissionViewModel());
        }

        [HttpPost]
        public IActionResult Duplicateprint(LedgerAdmissionViewModel model)
        {
            LoadDropdowns();

            if (string.IsNullOrEmpty(model.CollegeName) ||
                string.IsNullOrEmpty(model.Session) ||
                string.IsNullOrEmpty(model.LedgerName) ||
                string.IsNullOrEmpty(model.ReceiptNo))
            {
                ViewBag.Message = "Please fill all fields.";
                return View(model);
            }

            if (!int.TryParse(model.ReceiptNo, out int receiptNo))
            {
                ViewBag.Message = "Receipt No should be a valid number.";
                return View(model);
            }

            var ledgerData = _context.Ledger
                .Where(l => l.CollegeName == model.CollegeName
                         && l.Session == model.Session
                         && l.LedgerName == model.LedgerName
                         && l.ReceiptNo == receiptNo)
                .FirstOrDefault();

            if (ledgerData == null)
            {
                ViewBag.Message = "No data found for entered details.";
                return View(model);
            }

            model.Ledger = ledgerData;
            return View(model);
        }


        private void LoadDropdowns()
        {
            var companyList = _context.MasterCompanies
                .Select(c => c.CompanyName)
                .Distinct()
                .OrderBy(name => name)
                .Select(name => new SelectListItem { Value = name, Text = name })
                .ToList();

            companyList.Insert(0, new SelectListItem { Value = "", Text = "-- Select College --" });
            ViewBag.Companies = companyList;

            ViewBag.Session = _context.MasterSession
                .Select(c => c.Session)
                .Distinct()
                .Select(session => new SelectListItem { Value = session, Text = session })
                .ToList();
        }
    }
}
