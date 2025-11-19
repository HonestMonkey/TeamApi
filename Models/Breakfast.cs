namespace TeamApi.Models
{
    public class Breakfast
    {
        public int BreakfastId { get; set; }
        public string Dish { get; set; } = null!;
        public bool IsVegan { get; set; }
        public int Calories { get; set; }
        public string Cuisine { get; set; } = null!;
        public string TypicalDrink { get; set; } = null!;
    }
}
