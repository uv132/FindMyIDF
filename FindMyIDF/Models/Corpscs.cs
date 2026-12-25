public class Corps
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // קשר יחיד-לרבים: בחיל אחד יש הרבה תפקידים
    public List<MilitaryRole> Roles { get; set; } = new();
}