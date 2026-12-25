using System.ComponentModel.DataAnnotations;

public class Corps
{
    public int Id { get; set; }

    [Display(Name = "שם החיל")]
    public string Name { get; set; } = string.Empty;

    // קשר יחיד-לרבים: בחיל אחד יש הרבה תפקידים
    [Display(Name = "תפקידים")]
    public List<MilitaryRole> Roles { get; set; } = new();
}