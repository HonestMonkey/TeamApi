namespace TeamApi.Models
{
    public class Hobby
    {
        public int HobbyId { get; set; }
        public string Name { get; set; } = null!;
        public string Category { get; set; } = null!;
        public int YearsPracticed { get; set; }
        public string SkillLevel { get; set; } = null!;
        public string TypicalLocation { get; set; } = null!;
    }
}
