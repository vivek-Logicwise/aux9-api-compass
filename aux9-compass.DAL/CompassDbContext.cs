using aux9_compass.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace aux9_compass.DAL
{
    public sealed class CompassDbContext : DbContext
    {
        public CompassDbContext(DbContextOptions<CompassDbContext> options) : base(options)
        {
        }

        public DbSet<AuthorizationEntry> AuthorizationEntries => Set<AuthorizationEntry>();
        public DbSet<TblPayerMasterList> TblPayerMasterLists => Set<TblPayerMasterList>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AuthorizationEntry>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Email).HasMaxLength(320).IsRequired();
                entity.Property(x => x.App).HasMaxLength(100).IsRequired();
                entity.Property(x => x.IsActive).IsRequired();
                entity.Property(x => x.CreatedUtc).IsRequired();
                entity.HasIndex(x => new { x.Email, x.App }).IsUnique();
            });

            modelBuilder.Entity<TblPayerMasterList>(entity =>
            {
                entity.ToTable("tblPayerMasterList");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Cgmcom).HasColumnName("CGMCom");
                entity.Property(e => e.Cgmdual).HasColumnName("CGMDual");
                entity.Property(e => e.Cgmmarket).HasMaxLength(2250).HasColumnName("CGMMarket");
                entity.Property(e => e.Cgmmedicaid).HasColumnName("CGMMedicaid");
                entity.Property(e => e.Cgmmedicare).HasColumnName("CGMMedicare");
                entity.Property(e => e.Cgmother).HasMaxLength(1).HasColumnName("CGMOther");
                entity.Property(e => e.ClaimsOther).HasMaxLength(1350);
                entity.Property(e => e.ContactInfoCom).HasMaxLength(1850);
                entity.Property(e => e.ContactInfoDual).HasMaxLength(1300);
                entity.Property(e => e.ContactInfoMarket).HasMaxLength(1850);
                entity.Property(e => e.ContactInfoMedicaid).HasMaxLength(1800);
                entity.Property(e => e.ContactInfoMedicare).HasMaxLength(1850);
                entity.Property(e => e.ContactInfoOther).HasMaxLength(800);
                entity.Property(e => e.FeeSchedCom).HasColumnName("feeSchedCom");
                entity.Property(e => e.FeeSchedDual).HasColumnName("feeSchedDual");
                entity.Property(e => e.FeeSchedMarket).HasColumnName("feeSchedMarket");
                entity.Property(e => e.FeeSchedMedicaid).HasColumnName("feeSchedMedicaid");
                entity.Property(e => e.FeeSchedMedicare).HasColumnName("feeSchedMedicare");
                entity.Property(e => e.FeeSchedOther).HasMaxLength(1).HasColumnName("feeSchedOther");
                entity.Property(e => e.FootCom).HasMaxLength(1150);
                entity.Property(e => e.FootDual).HasMaxLength(2800);
                entity.Property(e => e.FootMarket).HasMaxLength(1150);
                entity.Property(e => e.FootMedicaid).HasMaxLength(2800);
                entity.Property(e => e.FootMedicare).HasMaxLength(1300);
                entity.Property(e => e.FootOther).HasMaxLength(1);
                entity.Property(e => e.FormularyPlan).HasColumnName("Formulary_Plan");
                entity.Property(e => e.ForwardCom).HasMaxLength(750);
                entity.Property(e => e.ForwardDual).HasMaxLength(1700);
                entity.Property(e => e.ForwardMarket).HasMaxLength(750);
                entity.Property(e => e.ForwardMedicaid).HasMaxLength(750);
                entity.Property(e => e.ForwardMedicare).HasMaxLength(750);
                entity.Property(e => e.ForwardOther).HasMaxLength(1);
                entity.Property(e => e.GenInfo).HasMaxLength(3000);
                entity.Property(e => e.GenInfoCom).HasColumnName("genInfoCom");
                entity.Property(e => e.GenInfoDual).HasColumnName("genInfoDual");
                entity.Property(e => e.GenInfoMarket).HasColumnName("genInfoMarket");
                entity.Property(e => e.GenInfoMedicaid).HasColumnName("genInfoMedicaid");
                entity.Property(e => e.GenInfoMedicare).HasColumnName("genInfoMedicare");
                entity.Property(e => e.GenInfoOther).HasMaxLength(1450).HasColumnName("genInfoOther");
                entity.Property(e => e.InsuranceIdcom).HasColumnName("InsuranceIDCom");
                entity.Property(e => e.InsuranceIddual).HasColumnName("InsuranceIDDual");
                entity.Property(e => e.InsuranceIdmarket).HasMaxLength(1400).HasColumnName("InsuranceIDMarket");
                entity.Property(e => e.InsuranceIdmedicaid).HasColumnName("InsuranceIDMedicaid");
                entity.Property(e => e.InsuranceIdmedicare).HasColumnName("InsuranceIDMedicare");
                entity.Property(e => e.InsuranceIdother).HasMaxLength(1200).HasColumnName("InsuranceIDOther");
                entity.Property(e => e.InsuranceLogo).HasMaxLength(100).HasColumnName("Insurance_Logo");
                entity.Property(e => e.Ltacom).HasMaxLength(2400).HasColumnName("LTACom");
                entity.Property(e => e.Ltadual).HasMaxLength(2250).HasColumnName("LTADual");
                entity.Property(e => e.Ltamarket).HasMaxLength(2400).HasColumnName("LTAMarket");
                entity.Property(e => e.Ltamedicaid).HasMaxLength(2050).HasColumnName("LTAMedicaid");
                entity.Property(e => e.Ltamedicare).HasMaxLength(2050).HasColumnName("LTAMedicare");
                entity.Property(e => e.Ltaother).HasMaxLength(500).HasColumnName("LTAOther");
                entity.Property(e => e.MaternityCom).HasMaxLength(2450);
                entity.Property(e => e.MaternityDual).HasMaxLength(2450);
                entity.Property(e => e.MaternityMarket).HasMaxLength(2450);
                entity.Property(e => e.MaternityMedicaid).HasMaxLength(2450);
                entity.Property(e => e.MaternityMedicare).HasMaxLength(2450);
                entity.Property(e => e.MaternityOther).HasMaxLength(1);
                entity.Property(e => e.MdcdMco).HasMaxLength(50);
                entity.Property(e => e.MdcrGuidelines).HasMaxLength(50).HasColumnName("Mdcr_Guidelines");
                entity.Property(e => e.NetworkStatusOther).HasMaxLength(500);
                entity.Property(e => e.OstoUroCom).HasMaxLength(700).HasColumnName("Osto_UroCom");
                entity.Property(e => e.OstoUroDual).HasMaxLength(550).HasColumnName("Osto_UroDual");
                entity.Property(e => e.OstoUroMarket).HasMaxLength(550).HasColumnName("Osto_UroMarket");
                entity.Property(e => e.OstoUroMedicaid).HasMaxLength(550).HasColumnName("Osto_UroMedicaid");
                entity.Property(e => e.OstoUroMedicare).HasMaxLength(550).HasColumnName("Osto_UroMedicare");
                entity.Property(e => e.OstoUroOther).HasMaxLength(1300).HasColumnName("Osto_UroOther");
                entity.Property(e => e.PayerCode).HasMaxLength(50).HasColumnName("payerCode");
                entity.Property(e => e.PriorAuthCom).HasMaxLength(2800);
                entity.Property(e => e.PriorAuthDual).HasMaxLength(2800);
                entity.Property(e => e.PriorAuthMarket).HasMaxLength(2800);
                entity.Property(e => e.PriorAuthMedicaid).HasMaxLength(2800);
                entity.Property(e => e.PriorAuthMedicare).HasMaxLength(2950);
                entity.Property(e => e.PriorAuthOther).HasMaxLength(550);
                entity.Property(e => e.Title).HasMaxLength(100);
                entity.Property(e => e.WoundCom).HasMaxLength(2950);
                entity.Property(e => e.WoundDual).HasMaxLength(1900);
                entity.Property(e => e.WoundMarket).HasMaxLength(2950);
                entity.Property(e => e.WoundMedicaid).HasMaxLength(2800);
                entity.Property(e => e.WoundMedicare).HasMaxLength(2950);
                entity.Property(e => e.WoundOther).HasMaxLength(500);
            });
        }
    }
}
