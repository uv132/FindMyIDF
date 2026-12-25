using System.ComponentModel.DataAnnotations;

public class Candidate
{
    public int Id { get; set; }

    [Display(Name = "שם מלא")]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "דפ\"ר")]
    public int Dapar { get; set; }

    [Display(Name = "ציון יום המאה")]
    public int YomHameaScore { get; set; }

    // קשר יחיד-לרבים: תפקיד מועדף אחד
    [Display(Name = "תפקיד מועדף")]
    public int? FavoriteRoleId { get; set; }

    [Display(Name = "תפקיד מועדף")]
    public MilitaryRole? FavoriteRole { get; set; }
}