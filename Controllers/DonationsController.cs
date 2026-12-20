using Microsoft.AspNetCore.Mvc;
using UBUNTU.Models;

namespace UBUNTU.Controllers
{
    public class DonationsController : Controller
    {
        // Temporary in-memory storage for demonstration
        private static List<Donation> _donations = new List<Donation>
        {
            new Donation { Id = 1, Category = DonationCategory.BabyItems, ItemDescription = "Baby stroller and winter onesies", Condition = "Gently Used", SizeOrAge = "0-12 months", DonorName = "Sarah M.", DonorEmail = "sarah@example.com", Location = "Central District" },
            new Donation { Id = 2, Category = DonationCategory.AssistiveDevice, ItemDescription = "Adjustable crutches and folding walker", Condition = "Good", SizeOrAge = "Adult", DonorName = "Thabo K.", DonorEmail = "thabo@example.com", Location = "North Hub" }
        };

        private static List<RequestItem> _requests = new List<RequestItem>();

        // GET: /Donations (View available donations & form)
        public IActionResult Index()
        {
            ViewBag.Requests = _requests;
            return View(_donations);
        }

        // GET: /Donations/Create (Donate an item form)
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Donations/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Donation donation)
        {
            if (ModelState.IsValid)
            {
                donation.Id = _donations.Count + 1;
                _donations.Add(donation);
                return RedirectToAction(nameof(Index));
            }
            return View(donation);
        }

        // GET: /Donations/Request (Request an item form)
        public IActionResult Request()
        {
            return View();
        }

        // POST: /Donations/Request
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Request(RequestItem request)
        {
            if (ModelState.IsValid)
            {
                request.Id = _requests.Count + 1;
                _requests.Add(request);
                TempData["Success"] = "Your request has been submitted! We will contact you soon.";
                return RedirectToAction(nameof(Index));
            }
            return View(request);
        }
    }
}