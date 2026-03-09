namespace MainProgram;

class Product
{
    public int Id { get; set; }
    public string? Name { get; set; } = string.Empty; // required щоб прибрати попередження
    public decimal? Price { get; set; }
    public bool IsAvailable { get; set; }

    public override string ToString()
    {
        return $"[{Id}] {Name} - {Price:C} | Available: {IsAvailable}";
    }
}
