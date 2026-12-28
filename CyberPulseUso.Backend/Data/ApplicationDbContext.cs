using CyberPulseUso.Shared.Entities.Gene;
using CyberPulseUso.Shared.Entities.Lnpa;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace CyberPulseUso.Backend.Data;

public class ApplicationDbContext : IdentityDbContext<User>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<City> Cities { get; set; }
    public DbSet<Country> Countries { get; set; }
    public DbSet<Iva> Ivas { get; set; }
    public DbSet<Neighborhood> Neighborhoods { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<State> States { get; set; }
    public DbSet<Statu> Status { get; set; }

    public DbSet<LogAuditoria> LogAuditorias { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Charge> Charges { get; set; }
    public DbSet<ChargeType> ChargeTypes { get; set; }
    public DbSet<Convention> Conventions { get; set; }
    public DbSet<ConventionValue> ConventionValues { get; set; }
    public DbSet<DirectGroup> DirectGroups { get; set; }
    public DbSet<DirectLRP> DirectLRPs { get; set; }
    public DbSet<DirectLRPOV> DirectLRPOVs { get; set; }
    public DbSet<DirectLRPV> DirectLRPVs { get; set; }
    public DbSet<DirectOV> DirectOVs { get; set; }
    public DbSet<DirectOVC> DirectOVCs { get; set; }
    public DbSet<DirectPayrollConcept> DirectPayrollConcepts { get; set; }
    public DbSet<DirectPayrollSettlement> DirectPayrollSettlements { get; set; }
    public DbSet<Group> Groups { get; set; }
    public DbSet<LaborRemunerationParameters> LaborRemunerationParameterses { get; set; }
    public DbSet<LaborRemunerationParametersValue> LaborRemunerationParametersValues { get; set; }
    public DbSet<NormativeArticle> NormativeArticles { get; set; }
    public DbSet<NormativeChapter> NormativeChapters { get; set; }
    public DbSet<Normative> Normatives { get; set; }
    public DbSet<PayrollConcept> PayrollConcepts { get; set; }
    public DbSet<PayrollSettlement> PayrollSettlements { get; set; }
    public DbSet<LaborRemunerationParametersOtherValue> LaborRemunerationParametersOtherValues { get; set; }
    public DbSet<FacebookNewsItem> FacebookNewsItems { get; set; }
    public DbSet<SupportRequest> SupportRequests { get; set; }


    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.HasDefaultSchema("Admi");

        builder.Entity<City>()
            .HasIndex(x => new { x.StateId, x.Name })
            .IsUnique()
            .HasDatabaseName("IX_Cities_StateId_Name");

        builder.Entity<Country>()
            .HasIndex(x => x.Name)
            .IsUnique()
            .HasDatabaseName("IX_Countries_Name");

        builder.Entity<Neighborhood>()
            .HasIndex(x => new { x.CityId, x.Name })
            .IsUnique();

        builder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.UserId)
                .IsRequired()
                .HasMaxLength(450);

            entity.Property(x => x.TokenHash)
                .IsRequired()
                .HasMaxLength(64)
                .IsUnicode(false);

            entity.Property(x => x.ReplacedByTokenHash)
                .HasMaxLength(64)
                .IsUnicode(false);

            entity.HasIndex(x => x.TokenHash)
                .IsUnique();

            entity.HasIndex(x => new { x.UserId, x.ExpiresAt });

            entity.HasIndex(x => x.FamilyId);

            entity.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
        });

        builder.Entity<State>()
            .HasIndex(x => new { x.CountryId, x.Name })
            .IsUnique();

        builder.Entity<Statu>()
            .HasIndex(x => new { x.Name, x.Nivel })
            .IsUnique();

        builder.Entity<Category>()
            .HasIndex(x => x.Name)
            .IsUnique();

        builder.Entity<Charge>()
            .HasIndex(x => new { x.GroupId, x.Name })
            .IsUnique();

        builder.Entity<ChargeType>()
            .HasIndex(x => x.Name )
            .IsUnique();

        builder.Entity<Convention>()
            .HasIndex(x => x.Name)
            .IsUnique();

        builder.Entity<DirectGroup>()
            .HasIndex(x => x.Name)
            .IsUnique();

        builder.Entity<DirectLRP>()
            .HasIndex(x => x.Name)
            .IsUnique();

        builder.Entity<Group>()
            .HasIndex(x => new { x.CategoryId, x.Name })
            .IsUnique();

        builder.Entity<LaborRemunerationParameters>()
            .HasIndex(x => x.Name)
            .IsUnique();

        builder.Entity<Normative>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.HasIndex(x => x.Name);

                entity.Property(x => x.Name)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(x => x.Description)
                    .IsRequired();

                entity.HasMany(x => x.Chapters)
                    .WithOne(x => x.Normative)
                    .HasForeignKey(x => x.NormativeId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

        builder.Entity<NormativeChapter>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.HasIndex(x => new { x.Name,x.NormativeId });

                entity.Property(x => x.Name)
                    .HasMaxLength(150)
                    .IsRequired();

                entity.Property(x => x.Description)
                    .IsRequired();

                entity.HasIndex(x => new { x.NormativeId, x.SortOrder });

                entity.HasMany(x => x.Articles)
                    .WithOne(x => x.NormativeChapter)
                    .HasForeignKey(x => x.NormativeChapterId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

        builder.Entity<NormativeArticle>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.HasIndex(x => new { x.Name, x.NormativeChapterId });
                entity.Property(x => x.Name)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(x => x.Description)
                    .IsRequired();

                entity.Property(x => x.Content)
                    .IsRequired();

                entity.HasIndex(x => new { x.NormativeChapterId, x.SortOrder });
            });

        builder.Entity<DirectOVC>()
            .HasIndex(x => x.Name)
            .IsUnique();


        builder.Entity<PayrollConcept>()
            .HasIndex(x => x.Name)
            .IsUnique();

        builder.Entity<PayrollConcept>()
            .HasOne(x => x.LRP)
            .WithMany(x => x.PayrollConcepts)
            .HasForeignKey(x => x.LRPId)
            .IsRequired(false);

        builder.Entity<User>()
            .HasOne(x => x.Charge)
            .WithMany(x => x.Users)
            .HasForeignKey(x => x.ChargeId)
            .IsRequired(false);



        // Creación del índice

        builder.Entity<User>()
            .HasIndex(x => x.LastName);

        builder.Entity<User>()
            .HasIndex(x => x.FirstName);

        builder.Entity<Charge>()
            .HasIndex(x => x.Name);

        builder.Entity<Category>()
            .HasIndex(x => x.Name);

        builder.Entity<PayrollSettlement>()
            .HasIndex(x => x.UserId);


        builder.Entity<LaborRemunerationParametersValue>(entity =>
        {
            entity.ToTable("LaborRemunerationParametersValues", "Lnpa");

            entity.HasIndex(e => new { e.StatuId, e.LRPId })
                .IncludeProperties(e => new { e.GroupId, e.Date, e.Value })
                .HasDatabaseName("IX_LaborRemunerationParametersValues_StatuId_LRPId_Incl");
        });

        // 2. Índice cubridor para [Lnpa].[LaborRemunerationParametersOtherValues]
        builder.Entity<LaborRemunerationParametersOtherValue>(entity =>
        {
            entity.ToTable("LaborRemunerationParametersOtherValues", "Lnpa");

            entity.HasIndex(e => new { e.StatuId, e.LRPId })
                .IncludeProperties(e => new { e.Value })
                .HasDatabaseName("IX_LaborRemunerationParametersOtherValues_StatuId_LRPId_Incl");
        });



        DisableCascadingDelete(builder);

    }

    private static void DisableCascadingDelete(ModelBuilder builder)
    {
        var relationships = builder.Model
            .GetEntityTypes()
            .SelectMany(x => x.GetForeignKeys());

        foreach (var relationship in relationships)
        {
            relationship.DeleteBehavior = DeleteBehavior.Restrict;
        }
    }
}
