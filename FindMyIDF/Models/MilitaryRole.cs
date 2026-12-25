using System.ComponentModel.DataAnnotations;

public class MilitaryRole
{
    public int Id { get; set; }

    [Display(Name = "שם התפקיד")]
    public string RoleName { get; set; } = string.Empty;

    [Display(Name = "תיאור התפקיד")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "דפ\"ר מינימלי")]
    public int MinDapar { get; set; }

    [Display(Name = "ציון יום המאה מינימלי")]
    public int MinYomHameaScore { get; set; }

    // מפתח זר לחיל (יחיד-לרבים)
    [Display(Name = "חיל")]
    public int CorpsId { get; set; }

    [Display(Name = "חיל")]
    public Corps? Corps { get; set; }

    // קשר רבים-לרבים למילות מפתח
    [Display(Name = "מילות מפתח")]
    public List<Keyword> Keywords { get; set; } = new();
}