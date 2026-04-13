using GoatLab.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace GoatLab.Server.Data;

public class GoatLabDbContext : DbContext
{
    public GoatLabDbContext(DbContextOptions<GoatLabDbContext> options) : base(options) { }

    // Herd
    public DbSet<Goat> Goats => Set<Goat>();
    public DbSet<GoatPhoto> GoatPhotos => Set<GoatPhoto>();
    public DbSet<GoatDocument> GoatDocuments => Set<GoatDocument>();
    public DbSet<Barn> Barns => Set<Barn>();
    public DbSet<Pen> Pens => Set<Pen>();

    // Health & Medical
    public DbSet<MedicalRecord> MedicalRecords => Set<MedicalRecord>();
    public DbSet<Medication> Medications => Set<Medication>();
    public DbSet<MedicineCabinetItem> MedicineCabinetItems => Set<MedicineCabinetItem>();
    public DbSet<WeightRecord> WeightRecords => Set<WeightRecord>();
    public DbSet<FamachaScore> FamachaScores => Set<FamachaScore>();
    public DbSet<BodyConditionScore> BodyConditionScores => Set<BodyConditionScore>();

    // Breeding & Kidding
    public DbSet<BreedingRecord> BreedingRecords => Set<BreedingRecord>();
    public DbSet<KiddingRecord> KiddingRecords => Set<KiddingRecord>();
    public DbSet<Kid> Kids => Set<Kid>();
    public DbSet<HeatDetection> HeatDetections => Set<HeatDetection>();

    // Production & Sales
    public DbSet<MilkLog> MilkLogs => Set<MilkLog>();
    public DbSet<Lactation> Lactations => Set<Lactation>();
    public DbSet<MilkTestDay> MilkTestDays => Set<MilkTestDay>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<Purchase> Purchases => Set<Purchase>();
    public DbSet<HarvestRecord> HarvestRecords => Set<HarvestRecord>();
    public DbSet<Transaction> Transactions => Set<Transaction>();

    // Mapping & Grazing
    public DbSet<Pasture> Pastures => Set<Pasture>();
    public DbSet<PastureConditionLog> PastureConditionLogs => Set<PastureConditionLog>();
    public DbSet<PastureRotation> PastureRotations => Set<PastureRotation>();
    public DbSet<MapMarker> MapMarkers => Set<MapMarker>();
    public DbSet<GrazingArea> GrazingAreas => Set<GrazingArea>();

    // Care Guide
    public DbSet<CareArticle> CareArticles => Set<CareArticle>();

    // Suppliers & Inventory
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<FeedInventory> FeedInventory => Set<FeedInventory>();

    // Shows & Appraisals
    public DbSet<ShowRecord> ShowRecords => Set<ShowRecord>();
    public DbSet<LinearAppraisal> LinearAppraisals => Set<LinearAppraisal>();

    // Calendar & Tasks
    public DbSet<CalendarEvent> CalendarEvents => Set<CalendarEvent>();
    public DbSet<EventCompletion> EventCompletions => Set<EventCompletion>();
    public DbSet<Checklist> Checklists => Set<Checklist>();
    public DbSet<ChecklistItem> ChecklistItems => Set<ChecklistItem>();
    public DbSet<ChecklistCompletion> ChecklistCompletions => Set<ChecklistCompletion>();

    // Vaccination protocols
    public DbSet<VaccinationProtocol> VaccinationProtocols => Set<VaccinationProtocol>();
    public DbSet<ProtocolDose> ProtocolDoses => Set<ProtocolDose>();

    // Settings
    public DbSet<AppSetting> AppSettings => Set<AppSetting>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Goat self-referencing pedigree relationships
        modelBuilder.Entity<Goat>()
            .HasOne(g => g.Sire)
            .WithMany(g => g.OffspringAsSire)
            .HasForeignKey(g => g.SireId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Goat>()
            .HasOne(g => g.Dam)
            .WithMany(g => g.OffspringAsDam)
            .HasForeignKey(g => g.DamId)
            .OnDelete(DeleteBehavior.SetNull);

        // Breeding: Doe and Buck are both goats — prevent cascade cycles
        modelBuilder.Entity<BreedingRecord>()
            .HasOne(b => b.Doe)
            .WithMany()
            .HasForeignKey(b => b.DoeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<BreedingRecord>()
            .HasOne(b => b.Buck)
            .WithMany()
            .HasForeignKey(b => b.BuckId)
            .OnDelete(DeleteBehavior.SetNull);

        // KiddingRecord -> Kid goat (optional)
        modelBuilder.Entity<KiddingRecord>()
            .HasOne(k => k.KidGoat)
            .WithMany()
            .HasForeignKey(k => k.KidGoatId)
            .OnDelete(DeleteBehavior.SetNull);

        // Kid -> KiddingRecord (cascade) and Kid -> LinkedGoat (optional)
        modelBuilder.Entity<Kid>()
            .HasOne(k => k.KiddingRecord)
            .WithMany(kr => kr.Kids)
            .HasForeignKey(k => k.KiddingRecordId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Kid>()
            .HasOne(k => k.LinkedGoat)
            .WithMany()
            .HasForeignKey(k => k.LinkedGoatId)
            .OnDelete(DeleteBehavior.SetNull);

        // Sale -> Goat (optional)
        modelBuilder.Entity<Sale>()
            .HasOne(s => s.Goat)
            .WithMany()
            .HasForeignKey(s => s.GoatId)
            .OnDelete(DeleteBehavior.SetNull);

        // Transaction -> Goat (optional, for cost-per-goat)
        modelBuilder.Entity<Transaction>()
            .HasOne(t => t.Goat)
            .WithMany()
            .HasForeignKey(t => t.GoatId)
            .OnDelete(DeleteBehavior.SetNull);

        // HarvestRecord -> Goat (optional)
        modelBuilder.Entity<HarvestRecord>()
            .HasOne(h => h.Goat)
            .WithMany()
            .HasForeignKey(h => h.GoatId)
            .OnDelete(DeleteBehavior.SetNull);

        // CalendarEvent -> Goat (optional)
        modelBuilder.Entity<CalendarEvent>()
            .HasOne(c => c.Goat)
            .WithMany()
            .HasForeignKey(c => c.GoatId)
            .OnDelete(DeleteBehavior.SetNull);

        // Purchase -> Goat / Supplier (set-null on delete)
        modelBuilder.Entity<Purchase>()
            .HasOne(p => p.Goat)
            .WithMany()
            .HasForeignKey(p => p.GoatId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Purchase>()
            .HasOne(p => p.Supplier)
            .WithMany()
            .HasForeignKey(p => p.SupplierId)
            .OnDelete(DeleteBehavior.SetNull);

        // EventCompletion -> CalendarEvent (cascade)
        modelBuilder.Entity<EventCompletion>()
            .HasOne(c => c.CalendarEvent)
            .WithMany(e => e.Completions)
            .HasForeignKey(c => c.CalendarEventId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<EventCompletion>()
            .HasIndex(c => new { c.CalendarEventId, c.OccurrenceDate })
            .IsUnique();

        // ProtocolDose -> Protocol (cascade); -> Medication (set null)
        modelBuilder.Entity<ProtocolDose>()
            .HasOne(d => d.VaccinationProtocol)
            .WithMany(p => p.Doses)
            .HasForeignKey(d => d.VaccinationProtocolId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ProtocolDose>()
            .HasOne(d => d.Medication)
            .WithMany()
            .HasForeignKey(d => d.MedicationId)
            .OnDelete(DeleteBehavior.SetNull);

        // Lactation -> Goat (cascade); TestDay -> Lactation (cascade)
        modelBuilder.Entity<Lactation>()
            .HasOne(l => l.Goat)
            .WithMany()
            .HasForeignKey(l => l.GoatId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Lactation>()
            .HasOne(l => l.KiddingRecord)
            .WithMany()
            .HasForeignKey(l => l.KiddingRecordId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<MilkTestDay>()
            .HasOne(t => t.Lactation)
            .WithMany(l => l.TestDays)
            .HasForeignKey(t => t.LactationId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Lactation>().HasIndex(l => new { l.GoatId, l.FreshenDate });
        modelBuilder.Entity<MilkTestDay>().HasIndex(t => t.TestDate);

        // Shows / Appraisals — cascade-delete with goat
        modelBuilder.Entity<ShowRecord>()
            .HasOne(s => s.Goat)
            .WithMany()
            .HasForeignKey(s => s.GoatId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<LinearAppraisal>()
            .HasOne(l => l.Goat)
            .WithMany()
            .HasForeignKey(l => l.GoatId)
            .OnDelete(DeleteBehavior.Cascade);

        // AppSettings unique key
        modelBuilder.Entity<AppSetting>()
            .HasIndex(s => s.Key)
            .IsUnique();

        // Indexes for common queries
        modelBuilder.Entity<Goat>().HasIndex(g => g.Status);
        modelBuilder.Entity<Goat>().HasIndex(g => g.Name);
        modelBuilder.Entity<MedicalRecord>().HasIndex(m => m.NextDueDate);
        modelBuilder.Entity<MilkLog>().HasIndex(m => m.Date);
        modelBuilder.Entity<Transaction>().HasIndex(t => t.Date);
        modelBuilder.Entity<CalendarEvent>().HasIndex(c => c.Start);
        modelBuilder.Entity<ChecklistCompletion>().HasIndex(c => c.Date);

        // Seed data
        SeedData.Seed(modelBuilder);
    }
}
