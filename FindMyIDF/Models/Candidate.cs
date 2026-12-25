public class Candidate
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public int Dapar { get; set; }
    public int YomHameaScore { get; set; }

    // קשר יחיד-לרבים: תפקיד מועדף אחד
    public int? FavoriteRoleId { get; set; }
    public MilitaryRole? FavoriteRole { get; set; }
}