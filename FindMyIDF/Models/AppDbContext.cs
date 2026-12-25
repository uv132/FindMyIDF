using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<MilitaryRole> MilitaryRoles { get; set; }
    public DbSet<Corps> Corps { get; set; }
    public DbSet<Keyword> Keywords { get; set; }
    public DbSet<Candidate> Candidates { get; set; }
}