namespace FMTacticFit.Web.Models
{
    public class TacticFitResult
    {
        public TacticPosition Position { get; set; } = new();
        public List<PlayerFit> TopCandidates { get; set; } = new();
    }
}
