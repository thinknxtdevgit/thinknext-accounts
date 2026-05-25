using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Org.BouncyCastle.Asn1.IsisMtt.X509;
using ThinknextSoft.Models;


namespace ThinknextSoft.Dbcontext
{
    public class AppDbcontext : DbContext
    {
        public AppDbcontext(DbContextOptions<AppDbcontext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PendingFeeDTO>().HasNoKey();

            modelBuilder.Entity<UserMaster>()
            .HasKey(u => u.UserName);
            modelBuilder.Entity<MasterCompany>()
             .HasKey(mc => mc.CompanyId);
            modelBuilder.Entity<MasterCompanycourse>()
             .HasKey(mc => mc.SerialNo);
            modelBuilder.Entity<MasterCourses>().HasNoKey();
            modelBuilder.Entity<MasterTrainingBatch>().HasNoKey();
            modelBuilder.Entity<MasterSession>().HasKey(e => e.id);
             modelBuilder.Entity<Pendingresult>().HasNoKey();
            modelBuilder.Entity<SubLedger>().HasNoKey();
            modelBuilder.Entity<MasterBank>().HasNoKey();
            modelBuilder.Entity<MasterFeeCategory>().HasNoKey();
            modelBuilder.Entity<Ledger>()
        .HasKey(l => l.TransactionID); 
            modelBuilder.Entity<Classess>()
        .HasKey(c => c.ClassId);
            modelBuilder.Entity<Classess>()
      .ToTable("Class");
            modelBuilder.Entity<MasterStudentCourses>().HasNoKey();
            modelBuilder.Entity<MasterInstallment>().HasNoKey(); modelBuilder.Entity<Installment>()
        .HasKey(i => i.InstalmentIdno);
            modelBuilder.Entity<MasterInstallment>()
    .HasKey(x => x.InstallmentID);



        }
        public DbSet<RoleAccess> RoleAccess { get; set; }
        public DbSet<RoleRedirect> RoleRedirect { get; set; }
        public DbSet<AllowedSystem> AllowedSystems { get; set; }
        public DbSet<DayClose> DayClose { get; set; }
        public DbSet<Timetable> Timetables { get; set; }
        public DbSet<PendingFeeDTO> PendingFeeDTO { get; set; }

        public DbSet<UserMaster> UserMaster { get; set; }
        public DbSet<MasterHeads> MasterHeads { get; set; }
        public DbSet<MasterFeeCategory> MasterFeeCategory { get; set; }
        public DbSet<MasterBank> MasterBank { get; set; }
        public DbSet<MasterSession> MasterSession { get; set; }
        public DbSet<MasterCourses> MasterCourses { get; set; }
        public DbSet<MasterTrainingBatch> MasterTrainingBatch { get; set; }
        public DbSet<SubLedger> SubLedger { get; set; }
        public DbSet<Ledger> Ledger { get; set; }
        public DbSet<Admission> Admissions { get; set; }
        public DbSet<MasterStudentCollege> MasterStudentCollege { get; set; }
        public DbSet<Enquiry> Enquiries { get; set; }
        public DbSet<MasterStudentCourses> MasterStudentCourses { get; set; }
        public DbSet<Pendingresult> Pendingresult { get; set; }
        public DbSet<MasterInstallment> MasterInstallment { get; set; }

      // public DbSet<MasterCompany> MasterCompanies { get; set; }
        public DbSet<MasterCompany> MasterCompanies { get; set; }
        public DbSet<MasterCompanycourse> MasterCoursesnew { get; set; }
        public DbSet<MasterBatchCodes> MasterBatchCodes { get; set; }
        public DbSet<MasterSemester> MasterSemester { get; set; }
        public DbSet<Installment> instalmentRecord { get; set; }
      //  public DbSet<CertificateStudent> CertificateNew { get; set; }

        //sch////

        public DbSet<Classess> Class { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Teacher> Teacher { get; set; }
        public DbSet<Student> Student { get; set; }
        public DbSet<Mark> Marks { get; set; }
        public DbSet<Attendance> Attendance { get; set; }

        private void CheckTimeRestriction()
        {
            var indiaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            TimeSpan currentTime = TimeZoneInfo
                .ConvertTimeFromUtc(DateTime.UtcNow, indiaTimeZone)
                .TimeOfDay;

            TimeSpan startTime = new TimeSpan(8, 30, 0);   // 9:00 AM
            TimeSpan endTime = new TimeSpan(20, 0, 0);   // 6:45 PM

            // OUTSIDE WORKING HOURS
            if (currentTime < startTime || currentTime > endTime)
            {
                var entries = ChangeTracker.Entries()
                    .Where(e =>
                        e.State == EntityState.Added ||
                        e.State == EntityState.Modified ||
                        e.State == EntityState.Deleted)
                    .ToList();

                foreach (var entry in entries)
                {
                    string tableName = entry.Metadata.GetTableName();

                    if (!string.Equals(tableName, "Enquiries", StringComparison.OrdinalIgnoreCase))
                    {
                        throw new InvalidOperationException(
                            $"System allowed only between 9:00 AM to 2:58 PM. Blocked table: {tableName}"
                        );
                    }
                }
            }
        }


        public override int SaveChanges()
        {
            CheckTimeRestriction();
            return base.SaveChanges();
        }

        public override async Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            CheckTimeRestriction();
            return await base.SaveChangesAsync(cancellationToken);
        }








    }
}