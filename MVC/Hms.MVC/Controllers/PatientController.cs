using Hms.MVC.Models.Appointment;
using Hms.MVC.Models.Patient;
using Hms.MVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hms.MVC.Controllers;

[Authorize(Roles = "admin,physician,nurse,patient")]
[Route("[controller]/[action]")]
public class PatientController : Controller
{
    private readonly IApiService _api;

    public PatientController(IApiService api)
    {
        _api = api;
    }

    // =========================================================
    // GET: Patient/Index
    // =========================================================
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var patients =
            await _api.GetAsync<List<PatientViewModel>>("Patient");

        return View(patients ?? new List<PatientViewModel>());
    }

    // =========================================================
    // GET: Patient/Create
    // =========================================================
    [HttpGet]
    [Authorize(Roles = "admin,nurse")]
    public IActionResult Create()
    {
        return View(new PatientViewModel());
    }

    // =========================================================
    // POST: Patient/Create
    // =========================================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "admin,nurse")]
    public async Task<IActionResult> Create(PatientViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var response =
            await _api.PostAsync<PatientViewModel>(
                "Patient",
                new
                {
                    ssn = model.Ssn,
                    name = model.Name,
                    address = model.Address,
                    phone = model.Phone,
                    insuranceId = model.InsuranceId,
                    pcp = model.Pcp
                });

        if (response != null)
        {
            TempData["SuccessMessage"] =
                "Patient created successfully.";

            return RedirectToAction(nameof(Index));
        }

        TempData["ErrorMessage"] =
            "Failed to create patient.";

        return View(model);
    }

    // =========================================================
    // GET: Patient/GetProfile
    // =========================================================
    [HttpGet]
    [Authorize(Roles = "patient")]
    public async Task<IActionResult> GetProfile()
    {
        // Logged-in username
        var username = User.Identity?.Name;

        if (string.IsNullOrEmpty(username))
        {
            TempData["ErrorMessage"] =
                "User information not found.";

            return RedirectToAction("Index", "Dashboard");
        }

        // Fetch all patients
        var patients =
            await _api.GetAsync<List<PatientDetailsViewModel>>(
                "Patient");

        if (patients == null || !patients.Any())
        {
            TempData["ErrorMessage"] =
                "No patients found.";

            return RedirectToAction("Index", "Dashboard");
        }

        // Match logged-in patient
        var patient = patients.FirstOrDefault(p =>
            !string.IsNullOrEmpty(p.Name) &&
            username.Contains(
                p.Name.Replace(" ", "."),
                StringComparison.OrdinalIgnoreCase));

        if (patient == null)
        {
            TempData["ErrorMessage"] =
                "Patient profile not found.";

            return RedirectToAction("Index", "Dashboard");
        }

        // Get all appointments
        var appointments =
            await _api.GetAsync<List<AppointmentViewModel>>(
                "Appointment");

        // Since PatientId property does not exist,
        // just count total appointments temporarily
        ViewBag.TotalAppointments =
            appointments?.Count ?? 0;

        return View(patient);
    }

    // =========================================================
    // GET: Patient/EditProfile
    // =========================================================
    [HttpGet]
    [Authorize(Roles = "patient")]
    public async Task<IActionResult> EditProfile()
    {
        var username = User.Identity?.Name;

        if (string.IsNullOrEmpty(username))
        {
            TempData["ErrorMessage"] =
                "User information not found.";

            return RedirectToAction("Index", "Dashboard");
        }

        // Fetch all patients
        var patients =
            await _api.GetAsync<List<PatientViewModel>>(
                "Patient");

        if (patients == null || !patients.Any())
        {
            TempData["ErrorMessage"] =
                "No patients found.";

            return RedirectToAction(nameof(GetProfile));
        }

        // Match logged-in patient
        var patient = patients.FirstOrDefault(p =>
            !string.IsNullOrEmpty(p.Name) &&
            username.Contains(
                p.Name.Replace(" ", "."),
                StringComparison.OrdinalIgnoreCase));

        if (patient == null)
        {
            TempData["ErrorMessage"] =
                "Patient profile not found.";

            return RedirectToAction(nameof(GetProfile));
        }

        return View(patient);
    }

    // =========================================================
    // POST: Patient/EditProfile
    // =========================================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "patient")]
    public async Task<IActionResult> EditProfile(
        PatientViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var response =
            await _api.PutAsync<PatientViewModel>(
                $"Patient/{model.Ssn}",
                new
                {
                    ssn = model.Ssn,
                    name = model.Name,
                    address = model.Address,
                    phone = model.Phone,
                    insuranceId = model.InsuranceId,
                    pcp = model.Pcp
                });

        if (response != null)
        {
            TempData["SuccessMessage"] =
                "Profile updated successfully.";

            return RedirectToAction(nameof(GetProfile));
        }

        TempData["ErrorMessage"] =
            "Failed to update profile.";

        return View(model);
    }

    // =========================================================
    // POST: Patient/Delete
    // =========================================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var success =
            await _api.DeleteAsync($"Patient/{id}");

        if (success)
        {
            TempData["SuccessMessage"] =
                "Patient deleted successfully.";
        }
        else
        {
            TempData["ErrorMessage"] =
                "Failed to delete patient.";
        }

        return RedirectToAction(nameof(Index));
    }
}