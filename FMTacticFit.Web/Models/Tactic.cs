namespace FMTacticFit.Web.Models
{
    public class Tactic
    {
        public string Name { get; set; } = string.Empty;
        public string Formation { get; set; } = string.Empty;
        public List<TacticPosition> Positions { get; set; } = new();
    }
}
