using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FMTacticFit.Web.Models;
using System.Text.Json;

namespace FMTacticFit.Web.Pages
{
    public class ResultsModel : PageModel
    {
        public string TacticName { get; set; } = string.Empty;
        public int PlayerCount { get; set; }
        public List<TacticFitResult> Results { get; set; } = new();

        public IActionResult OnGet()
        {
            var json = HttpContext.Session.GetString("Results");

            if (string.IsNullOrEmpty(json))
                return RedirectToPage("/Index");

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var results = JsonSerializer.Deserialize<List<TacticFitResult>>(json, options);
            if (results == null || results.Count == 0)
                return RedirectToPage("/Index");

            Results = results;
            TacticName = HttpContext.Session.GetString("TacticName") ?? "Τακτική";
            PlayerCount = int.TryParse(HttpContext.Session.GetString("PlayerCount"), out int c) ? c : 0;

            return Page();
        }
    }
}
