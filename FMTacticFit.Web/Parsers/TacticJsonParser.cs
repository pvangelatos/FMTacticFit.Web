using System.Text.Json;
using FMTacticFit.Web.Models;
using FMTacticFit.Web.Exceptions;

namespace FMTacticFit.Web.Parsers
{
    public class TacticJsonParser
    {
        public Tactic Parse(string jsonPath)
        {
            if (!File.Exists(jsonPath))
                throw new AppException($"Το αρχείο τακτικής δεν βρέθηκε: {jsonPath}");

            try
            {
                string json = File.ReadAllText(jsonPath);

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var tactic = JsonSerializer.Deserialize<Tactic>(json, options);

                if (tactic == null)
                    throw new AppException("Το αρχείο τακτικής δεν μπόρεσε να διαβαστεί.");

                if (tactic.Positions.Count == 0)
                    throw new AppException("Η τακτική δεν έχει θέσεις.");

                return tactic;
            }
            catch (AppException) { throw; }
            catch (Exception ex)
            {
                throw new AppException("Σφάλμα κατά την ανάγνωση της τακτικής.", ex);
            }
        }

        public List<Tactic> LoadAll(string tacticsFolder)
        {
            if (!Directory.Exists(tacticsFolder))
                throw new AppException($"Ο φάκελος τακτικών δεν βρέθηκε: {tacticsFolder}");

            var tactics = new List<Tactic>();
            var files = Directory.GetFiles(tacticsFolder, "*.json");

            foreach (var file in files)
            {
                try
                {
                    tactics.Add(Parse(file));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Παράλειψη {file}: {ex.Message}");
                }
            }

            return tactics;
        }
    }
}
