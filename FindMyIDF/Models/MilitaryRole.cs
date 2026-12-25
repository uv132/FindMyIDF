public class MilitaryRole
{
    public int Id { get; set; }
    public string RoleName { get; set; }        // שם התפקיד
    public string Description { get; set; }     // תיאור קצר על התפקיד
    public int MinDapar { get; set; }           // דפ"ר מינימלי נדרש
    public int MinYomHameaScore { get; set; }   // ציון מינימלי ביום המא"ה
    public string Keywords { get; set; }        // מילות מפתח (למשל: "שטח, לוחמה, אתגר, פיקוד")
}