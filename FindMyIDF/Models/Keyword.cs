using System.ComponentModel.DataAnnotations;

public class Keyword
{
    public int Id { get; set; }

    [Display(Name = "מילת מפתח")]
    public string Word { get; set; } = string.Empty;

    // קשר רבים-לרבים מול MilitaryRole
    [Display(Name = "תפקידים")]
    public List<MilitaryRole> Roles { get; set; } = new();
}