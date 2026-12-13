using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public sealed class LoanDatabase(DbContextOptions<LoanDatabase> options) : IdentityDbContext(options)
{
    public DbSet<Equipment> Equipment => Set<Equipment>();
    public DbSet<LoanRequest> Requests => Set<LoanRequest>();
    public DbSet<Loan> Loans => Set<Loan>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        base.OnModelCreating(model);
        model.Entity<Equipment>().HasData(
            new Equipment { Id = 1, Name = "Digital camera" },
            new Equipment { Id = 2, Name = "Tripod" },
            new Equipment { Id = 3, Name = "Laptop" });
        model.Entity<Loan>().HasIndex(loan => loan.EquipmentId)
            .IsUnique().HasFilter("\"ReturnedAt\" IS NULL");
        model.Entity<Loan>().HasIndex(loan => loan.RequestId).IsUnique();
        // Keep the legacy column in both fresh and existing SQLite databases.
        model.Entity<LoanRequest>().Property<string>("BorrowerName").IsRequired();
        model.Entity<LoanRequest>().HasOne(request => request.Borrower)
            .WithMany().HasForeignKey(request => request.BorrowerId);
    }
}

public sealed class Equipment
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public sealed class LoanRequest
{
    public int Id { get; set; }
    public int EquipmentId { get; set; }
    public Equipment Equipment { get; set; } = null!;
    public string BorrowerId { get; set; } = "";
    public IdentityUser Borrower { get; set; } = null!;
    public string Note { get; set; } = "";
    public string Status { get; set; } = "Pending";
    public Loan? Loan { get; set; }
}

public sealed class Loan
{
    public int Id { get; set; }
    public int RequestId { get; set; }
    public LoanRequest Request { get; set; } = null!;
    public int EquipmentId { get; set; }
    public Equipment Equipment { get; set; } = null!;
    public DateTime? ReturnedAt { get; set; }
}
