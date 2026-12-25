public class Keyword
{
    public int Id { get; set; }
    public string Word { get; set; } = string.Empty;

    // קשר רבים-לרבים מול MilitaryRole
    public List<MilitaryRole> Roles { get; set; } = new();
}