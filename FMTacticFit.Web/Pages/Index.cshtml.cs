using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FMTacticFit.Web.Models;
using FMTacticFit.Web.Parsers;
using FMTacticFit.Web.Analytics;
using System.Text.Json;

namespace FMTacticFit.Web.Pages
{
    public class TacticOption
    {
        public string FileName { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
    }

    public class IndexModel : PageModel
    {
        public string? ErrorMessage { get; set; }
        public List<TacticOption> AvailableTactics { get; set; } = new();

        public void OnGet()
        {
            LoadAvailableTactics();
        }

        public IActionResult OnPost(IFormFile? scoutingReport,
                                    string? tacticFileName,
                                    int topN = 5)
        {
            LoadAvailableTactics();

            // Έλεγχος scouting report
            if (scoutingReport == null || scoutingReport.Length == 0)
            {
                ErrorMessage = "Παρακαλώ επίλεξε ένα HTML αρχείο.";
                return Page();
            }

            if (!scoutingReport.FileName.EndsWith(".html", StringComparison.OrdinalIgnoreCase))
            {
                ErrorMessage = "Το αρχείο πρέπει να είναι .html";
                return Page();
            }

            // Έλεγχος τακτικής
            if (string.IsNullOrWhiteSpace(tacticFileName))
            {
                ErrorMessage = "Παρακαλώ επίλεξε τακτική.";
                return Page();
            }

            try
            {
                // Parsing παικτών
                var playerParser = new HtmlScoutingParser();
                var players = playerParser.ParseFromStream(scoutingReport.OpenReadStream());

                if (players.Count == 0)
                {
                    ErrorMessage = "Δεν βρέθηκαν παίκτες στο αρχείο.";
                    return Page();
                }

                // Parsing τακτικής
                var tacticsFolder = Path.Combine(Directory.GetCurrentDirectory(), "tactics");
                var tacticPath = Path.Combine(tacticsFolder, tacticFileName);
                var tacticParser = new TacticJsonParser();
                var tactic = tacticParser.Parse(tacticPath);

                // Analytics
                var calculator = new TacticFitCalculator(topN);
                var results = calculator.Calculate(tactic, players);

                // Αποθήκευση στο Session
                var options = new JsonSerializerOptions();
                HttpContext.Session.SetString("Results", JsonSerializer.Serialize(results, options));
                HttpContext.Session.SetString("TacticName", tactic.Name);
                HttpContext.Session.SetString("PlayerCount", players.Count.ToString());

                return RedirectToPage("/Results");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Σφάλμα: {ex.Message}";
                return Page();
            }
        }

        private void LoadAvailableTactics()
        {
            var tacticsFolder = Path.Combine(Directory.GetCurrentDirectory(), "tactics");

            if (!Directory.Exists(tacticsFolder)) return;

            AvailableTactics = Directory
                .GetFiles(tacticsFolder, "*.json")
                .Select(f => new TacticOption
                {
                    FileName = Path.GetFileName(f),
                    DisplayName = Path.GetFileNameWithoutExtension(f)
                                      .Replace("-", " ")
                                      .Replace("_", " ")
                })
                .ToList();
        }
    }
}
