public class MilitaryRole
{
    public int Id { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int MinDapar { get; set; }
    public int MinYomHameaScore { get; set; }

    // מפתח זר לחיל (יחיד-לרבים)
    public int CorpsId { get; set; }
    public Corps? Corps { get; set; }

    // קשר רבים-לרבים למילות מפתח
    public List<Keyword> Keywords { get; set; } = new();
}