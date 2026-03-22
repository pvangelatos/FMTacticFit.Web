using FMTacticFit.Web.Models;
using FMTacticFit.Web.Analytics;


namespace FMTacticFit.Web.Analytics
{
    public class TacticFitCalculator
    {
        private readonly int _topCandidates;

        public TacticFitCalculator(int topCandidates = 5)
        {
            _topCandidates = topCandidates;
        }

        public List<TacticFitResult> Calculate(Tactic tactic, List<Player> players)
        {
            var results = new List<TacticFitResult>();

            foreach (var position in tactic.Positions)
            {
                var result = new TacticFitResult
                {
                    Position = position
                };

                // Φιλτράρουμε παίκτες που παίζουν σε αυτή τη θέση
                var candidates = players
                    .Where(p => MatchesPosition(p.Position, position.PositionCode))
                    .ToList();

                // Αν δεν βρούμε αρκετούς, παίρνουμε όλους
                if (candidates.Count < _topCandidates)
                    candidates = players.ToList();

                // Υπολογίζουμε score για τον ρόλο αυτής της θέσης
                result.TopCandidates = candidates
                    .Select(p => new PlayerFit
                    {
                        Player = p,
                        FitScore = CalculateScore(p, position.Role)
                    })
                    .OrderByDescending(pf => pf.FitScore)
                    .Take(_topCandidates)
                    .ToList();

                results.Add(result);
            }

            return results;
        }

        private double CalculateScore(Player player, string role)
        {
            if (!RoleWeights.Profiles.TryGetValue(role, out var weights))
                return 0;

            var attrs = GetAttributeMap(player.Attributes);
            double total = 0;
            double weight = 0;

            foreach (var w in weights)
            {
                if (attrs.TryGetValue(w.Key, out int val))
                {
                    total += val * w.Value;
                    weight += w.Value;
                }
            }

            if (weight == 0) return 0;
            return Math.Round((total / weight) / 20.0 * 100, 1);
        }

        private bool MatchesPosition(string playerPos, string tacticPos)
        {
            // Exact match
            if (playerPos == tacticPos) return true;

            // Flexible matching — παίκτες που μπορούν να παίξουν σε κοντινές θέσεις
            var flexMap = new Dictionary<string, List<string>>
            {
                ["DC"] = new() { "DC", "DM" },
                ["DM"] = new() { "DM", "DC", "MC" },
                ["MC"] = new() { "MC", "DM", "AMC" },
                ["AMC"] = new() { "AMC", "MC", "AML", "AMR" },
                ["AML"] = new() { "AML", "AMC", "AMR" },
                ["AMR"] = new() { "AMR", "AMC", "AML" },
                ["DR"] = new() { "DR", "DL" },
                ["DL"] = new() { "DL", "DR" },
                ["ST"] = new() { "ST", "AMC" },
            };

            if (flexMap.TryGetValue(tacticPos, out var compatible))
                return compatible.Contains(playerPos);

            return false;
        }

        private Dictionary<string, int> GetAttributeMap(PlayerAttributes a)
        {
            return new Dictionary<string, int>
            {
                ["Corners"] = a.Corners,
                ["Crossing"] = a.Crossing,
                ["Dribbling"] = a.Dribbling,
                ["Finishing"] = a.Finishing,
                ["FirstTouch"] = a.FirstTouch,
                ["Freekicks"] = a.Freekicks,
                ["Heading"] = a.Heading,
                ["LongShots"] = a.LongShots,
                ["LongThrows"] = a.LongThrows,
                ["Marking"] = a.Marking,
                ["Passing"] = a.Passing,
                ["PenaltyTaking"] = a.PenaltyTaking,
                ["Tackling"] = a.Tackling,
                ["Technique"] = a.Technique,
                ["Aggression"] = a.Aggression,
                ["Anticipation"] = a.Anticipation,
                ["Bravery"] = a.Bravery,
                ["Composure"] = a.Composure,
                ["Concentration"] = a.Concentration,
                ["Decisions"] = a.Decisions,
                ["Determination"] = a.Determination,
                ["Flair"] = a.Flair,
                ["Leadership"] = a.Leadership,
                ["OffTheBall"] = a.OffTheBall,
                ["Positioning"] = a.Positioning,
                ["Teamwork"] = a.Teamwork,
                ["Vision"] = a.Vision,
                ["WorkRate"] = a.WorkRate,
                ["Acceleration"] = a.Acceleration,
                ["Agility"] = a.Agility,
                ["Balance"] = a.Balance,
                ["JumpingReach"] = a.JumpingReach,
                ["NaturalFitness"] = a.NaturalFitness,
                ["Pace"] = a.Pace,
                ["Stamina"] = a.Stamina,
                ["Strength"] = a.Strength,
            };
        }
    }
}
