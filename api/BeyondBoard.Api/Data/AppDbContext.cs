using BeyondBoard.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity;

namespace BeyondBoard.Api.Data;
//Kopplingen mellan C#-klasserna och databasen.
//IdentityDbContext ger oss inloggningens tabeller (AspNetUsers m.fl.)
// och <AppUser, IdentityRole<int>, int> gör att id:n blir heltal.

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<AppUser, IdentityRole<int>, int>(options)
{
    // Varje DbSet blir en tabell
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Card> Cards => Set<Card>();
    public DbSet<TaskCard> TaskCards => Set<TaskCard>();
    public DbSet<IdeaCard> IdeaCards => Set<IdeaCard>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<CardTag> CardTags => Set<CardTag>();
    public DbSet<CardLink> CardLinks => Set<CardLink>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<CardEvent> CardEvents => Set<CardEvent>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<DocumentVersion> DocumentVersions => Set<DocumentVersion>();
    public DbSet<DocumentImage> DocumentImages => Set<DocumentImage>();
    
    
    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Identitys egna tabeller ställs in först
        base.OnModelCreating(builder);

        // --- Kort: uppgift och idé i samma tabell (TPH) ---
        // Kolumnen CardType får värdet "Task" eller "Idea"
        builder.Entity<Card>()
            .HasDiscriminator<string>("CardType")
            .HasValue<TaskCard>("Task")
            .HasValue<IdeaCard>("Idea");

        builder.Entity<TaskCard>(e =>
        {
            // Status sparas som text ("Todo") i stället för siffra (0)
            e.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);

            // Timmar: max 4 siffror före och 1 efter decimalen, t.ex. 3.5
            e.Property(t => t.EstimatedHours).HasPrecision(5, 1);
            e.Property(t => t.ActualHours).HasPrecision(5, 1);

            // Plats i kolumnen, med många decimaler för att kunna lägga kort emellan
            e.Property(t => t.SortOrder).HasPrecision(18, 6);
        });

        builder.Entity<IdeaCard>()
            .Property(i => i.IdeaStatus).HasConversion<string>().HasMaxLength(20);

        builder.Entity<CardLink>()
            .Property(l => l.LinkType).HasConversion<string>().HasMaxLength(20);

        builder.Entity<CardEvent>()
            .Property(e => e.EventType).HasConversion<string>().HasMaxLength(20);
        
        
        // --- Kopplingstabell: nyckeln är kort + tagg tillsammans ---
        builder.Entity<CardTag>().HasKey(ct => new { ct.CardId, ct.TagId });

        // --- CardLink har två kopplingar till Cards: från och till ---
        builder.Entity<CardLink>(e =>
        {
            e.HasOne(l => l.FromCard).WithMany().HasForeignKey(l => l.FromCardId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(l => l.ToCard).WithMany().HasForeignKey(l => l.ToCardId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // --- Kategori som används får inte raderas (beslut 5) ---
        builder.Entity<Card>().HasOne(c => c.Category).WithMany()
            .HasForeignKey(c => c.CategoryId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Document>().HasOne(d => d.Category).WithMany()
            .HasForeignKey(d => d.CategoryId).OnDelete(DeleteBehavior.Restrict);

        // --- Uppgiftens källdokument: dokument arkiveras, raderas inte ---
        builder.Entity<TaskCard>().HasOne(t => t.SourceDocument).WithMany()
            .HasForeignKey(t => t.SourceDocumentId).OnDelete(DeleteBehavior.Restrict);

        // --- Användare: att radera en användare får aldrig radera
        //     kort, kommentarer, historik eller dokument ---
        builder.Entity<Card>().HasOne(c => c.CreatedBy).WithMany()
            .HasForeignKey(c => c.CreatedById).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<TaskCard>().HasOne(t => t.AssignedTo).WithMany()
            .HasForeignKey(t => t.AssignedToId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<CardLink>().HasOne(l => l.CreatedBy).WithMany()
            .HasForeignKey(l => l.CreatedById).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Comment>().HasOne(c => c.Author).WithMany()
            .HasForeignKey(c => c.AuthorId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<CardEvent>().HasOne(e => e.User).WithMany()
            .HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Document>().HasOne(d => d.CreatedBy).WithMany()
            .HasForeignKey(d => d.CreatedById).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Document>().HasOne(d => d.UpdatedBy).WithMany()
            .HasForeignKey(d => d.UpdatedById).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<DocumentVersion>().HasOne(v => v.CreatedBy).WithMany()
            .HasForeignKey(v => v.CreatedById).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<DocumentImage>().HasOne(i => i.UploadedBy).WithMany()
            .HasForeignKey(i => i.UploadedById).OnDelete(DeleteBehavior.Restrict);
        
        
        // --- Unika värden ---
        // En tagg med samma namn får bara finnas en gång
        builder.Entity<Tag>().HasIndex(t => t.Name).IsUnique();

        // Varje dokument har version 1, 2, 3 … utan dubbletter
        builder.Entity<DocumentVersion>()
            .HasIndex(v => new { v.DocumentId, v.VersionNumber }).IsUnique();

        // --- Maxlängder för korta textfält ---
        // Utan maxlängd blir allt nvarchar(max), som inte kan indexeras
        builder.Entity<Category>().Property(c => c.Name).HasMaxLength(50);
        builder.Entity<Category>().Property(c => c.Color).HasMaxLength(20);
        builder.Entity<Tag>().Property(t => t.Name).HasMaxLength(50);
        builder.Entity<Card>().Property(c => c.Title).HasMaxLength(200);
        builder.Entity<Document>().Property(d => d.Title).HasMaxLength(200);
        builder.Entity<DocumentVersion>().Property(v => v.Title).HasMaxLength(200);
        builder.Entity<AppUser>().Property(u => u.Name).HasMaxLength(100);
        builder.Entity<AppUser>().Property(u => u.AvatarColor).HasMaxLength(20);
    }
}