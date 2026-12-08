using Library.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.Persistence.Data;

public class LibraryDbContext(DbContextOptions<LibraryDbContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Loan> Loans => Set<Loan>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<LibrarySetting> Settings => Set<LibrarySetting>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Book>(e =>
        {
            e.Property(x => x.Title).HasMaxLength(200).IsRequired();
            e.Property(x => x.Author).HasMaxLength(150).IsRequired();
            e.Property(x => x.Isbn).HasMaxLength(32).IsRequired();
            e.Property(x => x.Category).HasMaxLength(80).IsRequired();
            e.HasIndex(x => x.Isbn).IsUnique();
        });

        modelBuilder.Entity<Member>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(150).IsRequired();
            e.Property(x => x.Email).HasMaxLength(150).IsRequired();
            e.Property(x => x.Phone).HasMaxLength(30).IsRequired();
            e.Ignore(x => x.Code);
            e.HasIndex(x => x.Email).IsUnique();

            e.HasOne(x => x.AppUser)
             .WithOne(u => u.Member)
             .HasForeignKey<Member>(x => x.AppUserId)
             .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Loan>(e =>
        {
            e.Property(x => x.Fine).HasPrecision(10, 2);
            e.HasOne(x => x.Book).WithMany(b => b.Loans).HasForeignKey(x => x.BookId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Member).WithMany(m => m.Loans).HasForeignKey(x => x.MemberId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Reservation>(e =>
        {
            e.HasOne(x => x.Book).WithMany(b => b.Reservations).HasForeignKey(x => x.BookId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Member).WithMany(m => m.Reservations).HasForeignKey(x => x.MemberId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AppUser>(e =>
        {
            e.Property(x => x.Username).HasMaxLength(80).IsRequired();
            e.Property(x => x.FullName).HasMaxLength(150).IsRequired();
            e.Property(x => x.PasswordHash).HasMaxLength(256).IsRequired();
            e.HasIndex(x => x.Username).IsUnique();
        });

        modelBuilder.Entity<LibrarySetting>(e =>
        {
            e.Property(x => x.FinePerDay).HasPrecision(10, 2);
        });
    }
}
