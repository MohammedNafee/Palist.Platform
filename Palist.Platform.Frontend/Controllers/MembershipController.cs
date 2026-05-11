using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Palist.Platform.Frontend.Data;
using Palist.Platform.Frontend.Models;
using Palist.Platform.Frontend.ViewModels;

namespace Palist.Platform.Frontend.Controllers
{
    public class MembershipController : Controller
    {
        private readonly PalistDbContext _dbContext;

        public MembershipController(PalistDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // GET: /Membership/BecomeMember
        public IActionResult BecomeMember()
        {
            return View(new BecomeMemberViewModel());
        }

        // POST: /Membership/BecomeMember
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BecomeMember(BecomeMemberViewModel viewModel)
        {
            // Debug: Print all submitted form keys and values
            foreach (var key in Request.Form.Keys)
            {
                Console.WriteLine($"[FORM KEY] {key} = {Request.Form[key]}");
                System.Diagnostics.Debug.WriteLine($"[FORM KEY] {key} = {Request.Form[key]}");
            }

            // Debug: Print submitted model values
            System.Diagnostics.Debug.WriteLine($"[DEBUG] Submitted Model: FullName={viewModel.FullName}, Email={viewModel.Email}, PhoneNumber={viewModel.PhoneNumber}");

            if (!ModelState.IsValid)
            {
                // Debug: Log validation errors
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    System.Diagnostics.Debug.WriteLine($"[DEBUG] Validation error: {error.ErrorMessage}");
                }
                return View(viewModel);
            }

            try
            {
                // Map ViewModel to JoiningRequestForm8371 Entity (map all relevant fields)
                var joiningRequest = new JoiningRequestForm8371
                {
                    FullName = viewModel.FullName,
                    EmailAddress = viewModel.Email,
                    MobileNumber = ParsePhoneNumber(viewModel.PhoneNumber),
                    GraduationYear = viewModel.GraduationYear,
                    HasDisability = viewModel.HasDisability,
                    DisabilityDetails = viewModel.DisabilityDetails,
                    // Map additional fields if present in ViewModel
                    Active = "Yes",
                    Submitted = "Yes",
                    DateCreated = DateTime.UtcNow,
                    TimeStamp = DateTime.UtcNow,
                    AdminAddId = 0, // Set to 0 or a valid admin ID if required
                    Deleted = false,
                    Restricted = false,
                    // Optionally map more fields if ViewModel is extended
                };

                // Debug: Log entity values before save
                System.Diagnostics.Debug.WriteLine($"[DEBUG] Entity before save: {System.Text.Json.JsonSerializer.Serialize(joiningRequest)}");

                // Save to database
                _dbContext.JoiningRequestForm8371s.Add(joiningRequest);
                await _dbContext.SaveChangesAsync();

                // Debug: Log after save
                System.Diagnostics.Debug.WriteLine($"[DEBUG] SaveChangesAsync succeeded. Entity ID: {joiningRequest.Id}");

                // Query the inserted record
                var inserted = await _dbContext.JoiningRequestForm8371s
                    .OrderByDescending(x => x.Id)
                    .FirstOrDefaultAsync<JoiningRequestForm8371>();
                System.Diagnostics.Debug.WriteLine($"[DEBUG] Inserted record: {System.Text.Json.JsonSerializer.Serialize(inserted)}");

                TempData["SuccessMessage"] = "Thank you for your interest! Your membership application has been submitted successfully. We will review your application and contact you soon.";
                return RedirectToAction(nameof(BecomeMember));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"An error occurred while submitting your application: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"[DEBUG] Exception: {ex}");
                return View(viewModel);
            }
        }

        // Helper method to parse phone number string to int (removes non-numeric characters)
        private int? ParsePhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return null;

            // Remove all non-numeric characters
            string numericOnly = System.Text.RegularExpressions.Regex.Replace(phoneNumber, @"\D", "");

            if (int.TryParse(numericOnly, out int result))
                return result;

            return null;
        }
    }
}
