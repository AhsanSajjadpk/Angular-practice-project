using System;
using System.Collections.Generic;
using MODELS_DLL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace MODELS_DLL.Data;

public partial class ERPCoreContextDataAnnotations : DbContext
{    
    private readonly IConfiguration _configuration;

    public ERPCoreContextDataAnnotations(
        DbContextOptions<ERPCoreContextDataAnnotations> options,
        IConfiguration configuration) : base(options)
    {
        _configuration = configuration;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var conn = _configuration.GetConnectionString("DefaultConnection");
            optionsBuilder.UseSqlServer(conn);
        }
    }

    public virtual DbSet<CFG_tblActivity> CFG_tblActivities { get; set; }

    public virtual DbSet<CFG_tblBranch> CFG_tblBranches { get; set; }

    public virtual DbSet<CFG_tblCompany> CFG_tblCompanies { get; set; }

    public virtual DbSet<CFG_tblCompanyConfig> CFG_tblCompanyConfigs { get; set; }

    public virtual DbSet<CFG_tblCompanyFeature> CFG_tblCompanyFeatures { get; set; }

    public virtual DbSet<CFG_tblCustomList> CFG_tblCustomLists { get; set; }

    public virtual DbSet<CFG_tblDivision> CFG_tblDivisions { get; set; }

    public virtual DbSet<CFG_tblFeatureDetail> CFG_tblFeatureDetails { get; set; }

    public virtual DbSet<CFG_tblFeatureHead> CFG_tblFeatureHeads { get; set; }

    public virtual DbSet<CFG_tblFeatureParam> CFG_tblFeatureParams { get; set; }

    public virtual DbSet<CFG_tblFeatureParamMapping> CFG_tblFeatureParamMappings { get; set; }

    public virtual DbSet<CFG_tblFeatureReportParam> CFG_tblFeatureReportParams { get; set; }

    public virtual DbSet<CFG_tblFiscalYear> CFG_tblFiscalYears { get; set; }

    public virtual DbSet<CFG_tblForgetPassword> CFG_tblForgetPasswords { get; set; }

    public virtual DbSet<CFG_tblLevelLength> CFG_tblLevelLengths { get; set; }

    public virtual DbSet<CFG_tblPwdPolicy> CFG_tblPwdPolicies { get; set; }
    public virtual DbSet<CFG_TblPwdHistory> CFG_tblPwdHistories { get; set; }

    public virtual DbSet<CFG_tblRole> CFG_tblRoles { get; set; }

    public virtual DbSet<CFG_tblRoleRight> CFG_tblRoleRights { get; set; }

    public virtual DbSet<CFG_tblSystemLog> CFG_tblSystemLogs { get; set; }

    public virtual DbSet<CFG_tblTranFormat> CFG_tblTranFormats { get; set; }

    public virtual DbSet<CFG_tblUser> CFG_tblUsers { get; set; }
    public virtual DbSet<CFG_tblActiveUserSessions> CFG_tblActiveUserSession { get; set; }

    public virtual DbSet<CFG_tblUserFavourite> CFG_tblUserFavourites { get; set; }

    public virtual DbSet<CFG_tblUserGrp> CFG_tblUserGrps { get; set; }

    public virtual DbSet<CFG_tblUserMapping> CFG_tblUserMappings { get; set; }

    public virtual DbSet<CFG_tblUserPeriodSetting> CFG_tblUserPeriodSettings { get; set; }

    public virtual DbSet<CFG_tblClosing> CFG_TblClosings { get; set; }
    public virtual DbSet<GEN_tblBank> GEN_tblBanks { get; set; }

    public virtual DbSet<GEN_tblCountry> GEN_tblCountries { get; set; }

    public virtual DbSet<GEN_tblCurrency> GEN_tblCurrencies { get; set; }
    public virtual DbSet<GEN_tblDocumentType> GEN_tblDocumentTypes { get; set; }
    public virtual DbSet<GEN_tblPaymentMode> GEN_tblPaymentModes { get; set; }

    public virtual DbSet<GEN_tblPaymentTerm> GEN_tblPaymentTerms { get; set; }

    public virtual DbSet<GEN_tblProject> GEN_tblProjects { get; set; }

    public virtual DbSet<GEN_tblTaxDetail> GEN_tblTaxDetails { get; set; }

    public virtual DbSet<GEN_tblTaxHead> GEN_tblTaxHeads { get; set; }

    public virtual DbSet<GL_AccountCategory> GL_AccountCategories { get; set; }

    public virtual DbSet<GL_ChartOfAccount> GL_ChartOfAccounts { get; set; }

    public virtual DbSet<GL_CostCenter> GL_CostCenters { get; set; }

    public virtual DbSet<GL_VoucherType> GL_VoucherTypes { get; set; }

    public virtual DbSet<GL_tblBeneficiary> GL_tblBeneficiaries { get; set; }

    public virtual DbSet<GL_tblVoucherDetail> GL_tblVoucherDetails { get; set; }

    public virtual DbSet<GL_tblVoucherHead> GL_tblVoucherHeads { get; set; }

    public virtual DbSet<PUR_tblPurchaseInvoiceDetail> PUR_tblPurchaseInvoiceDetails { get; set; }

    public virtual DbSet<PUR_tblPurchaseInvoiceHead> PUR_tblPurchaseInvoiceHeads { get; set; }

    public virtual DbSet<SAL_tblSaleInvoiceDetail> SAL_tblSaleInvoiceDetails { get; set; }

    public virtual DbSet<SAL_tblSaleInvoiceHead> SAL_tblSaleInvoiceHeads { get; set; }

    public virtual DbSet<SC_TblPartyCategory> SC_tblPartyCategories { get; set; }

    public virtual DbSet<SC_tblDrCrDetail> SC_tblDrCrDetails { get; set; }

    public virtual DbSet<SC_tblDrCrHead> SC_tblDrCrHeads { get; set; }

    public virtual DbSet<SC_tblItem> SC_tblItems { get; set; }

    public virtual DbSet<SC_tblParty> SC_tblParties { get; set; }

    public virtual DbSet<SC_tblPartyAdjustment> SC_tblPartyAdjustments { get; set; }

    public virtual DbSet<SC_tblRecPayDetail> SC_tblRecPayDetails { get; set; }

    public virtual DbSet<SC_tblRecPayHead> SC_tblRecPayHeads { get; set; }

    public virtual DbSet<SC_tblItemType> SC_tblItemTypes { get; set; }

    public virtual DbSet<SC_tblUOM> SC_tblUOMs { get; set; }

    public virtual DbSet<vw_GL_ChartOfAccountLevel> vw_GL_ChartOfAccountLevels { get; set; }

    public virtual DbSet<vw_GL_ChartOfAccountLevel2> vw_GL_ChartOfAccountLevel2s { get; set; }

    public virtual DbSet<vw_GL_ChartOfAccountLevel3> vw_GL_ChartOfAccountLevel3s { get; set; }

    public virtual DbSet<vw_GL_ChartOfAccountLevel4> vw_GL_ChartOfAccountLevel4s { get; set; }

    public virtual DbSet<vw_GL_ChartOfAccountLevel5> vw_GL_ChartOfAccountLevel5s { get; set; }

    public virtual DbSet<vw_GL_ChartOfAccountLevel6> vw_GL_ChartOfAccountLevel6s { get; set; }

    public virtual DbSet<vw_GL_ChartOfAccountLevel7> vw_GL_ChartOfAccountLevel7s { get; set; }


//    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//        => optionsBuilder.UseSqlServer("Server=192.168.0.213;Database=ERP;User ID=sa;Password=Erp$ql258;Encrypt=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CFG_tblActivity>(entity =>
        {
            entity.HasKey(e => e.ActivityID).HasName("PK__CFG_tblA__45F4A7F1007717C7");

            entity.ToTable("CFG_tblActivity");

            entity.Property(e => e.ActivityID).ValueGeneratedNever();
            entity.Property(e => e.ActivityName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CFG_tblBranch>(entity =>
        {
            entity.HasKey(e => e.BranchID).HasName("PK__CFG_tblB__A1682FA5FC96BE84");

            entity.ToTable("CFG_tblBranch");

            entity.Property(e => e.BranchID).ValueGeneratedNever();
            entity.Property(e => e.Address)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.BranchCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.BranchName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.BranchPrefix)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.Fax)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.LogoURL)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            entity.Property(e => e.NTN)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.POBOX)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.STRN)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.Telephone)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
        });

        modelBuilder.Entity<CFG_tblCompany>(entity =>
        {
            entity.HasKey(e => e.CompanyID).HasName("PK__CFG_tblC__2D971C4C326338E6");

            entity.ToTable("CFG_tblCompany");

            entity.Property(e => e.CompanyID).ValueGeneratedNever();
            entity.Property(e => e.Address)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.CompanyName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.CompanyPin)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.Email)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.Fax)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.LogoURL)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            entity.Property(e => e.NTN)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.POBox)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.STRN)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.Telephone)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.Website)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
        });

        modelBuilder.Entity<CFG_tblCompanyConfig>(entity =>
        {
            entity.HasKey(e => e.ConfigID);

            entity.ToTable("CFG_tblCompanyConfig");

            entity.Property(e => e.ConfigID).ValueGeneratedNever();
            entity.Property(e => e.ConfigName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ConfigValue)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Module)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PossibleValues)
                .HasMaxLength(50)
                .IsFixedLength();
        });

        modelBuilder.Entity<CFG_tblCompanyFeature>(entity =>
        {
            entity.HasKey(e => e.FeatureID).HasName("PK__CFG_tblC__82230A29FEC5FCF0");

            entity.Property(e => e.FeatureID).ValueGeneratedNever();

            entity.HasOne(d => d.Company).WithMany(p => p.CFG_tblCompanyFeatures)
                .HasForeignKey(d => d.CompanyID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CFG_tblCo__Compa__382F5661");

            entity.HasOne(d => d.Feature).WithOne(p => p.CFG_tblCompanyFeature)
                .HasForeignKey<CFG_tblCompanyFeature>(d => d.FeatureID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CFG_tblCo__Featu__39237A9A");
        });

        modelBuilder.Entity<CFG_tblCustomList>(entity =>
        {
            entity.HasKey(e => e.CustomListID);

            entity.ToTable("CFG_tblCustomList");

            entity.Property(e => e.CustomListID).ValueGeneratedNever();
            entity.Property(e => e.CustomListName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CustomListValue)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FillType)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CFG_tblDivision>(entity =>
        {
            entity.HasKey(e => e.DivisionID);

            entity.ToTable("CFG_tblDivision");

            entity.Property(e => e.DivisionID).ValueGeneratedNever();
            entity.Property(e => e.Address)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.DivisionCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.DivisionName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.Fax)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.LogoURL)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            entity.Property(e => e.NTN)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.POBox)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.STRN)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.Telephone)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("");
        });

        modelBuilder.Entity<CFG_tblFeatureDetail>(entity =>
        {
            entity.HasKey(e => e.FeatureDetailID).HasName("PK__CFG_tblF__2B543EDC5E4AB097");

            entity.ToTable("CFG_tblFeatureDetail");

            entity.Property(e => e.FeatureDetailID).ValueGeneratedNever();

            entity.HasOne(d => d.Activity).WithMany(p => p.CFG_tblFeatureDetails)
                .HasForeignKey(d => d.ActivityID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CFG_tblFe__Activ__0BE6BFCF");

            entity.HasOne(d => d.Feature).WithMany(p => p.CFG_tblFeatureDetails)
                .HasForeignKey(d => d.FeatureID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CFG_tblFe__Featu__3B0BC30C");
        });

        modelBuilder.Entity<CFG_tblFeatureHead>(entity =>
        {
            entity.HasKey(e => e.FeatureID).HasName("PK__CFG_tblF__82230A293BCC6126");

            entity.ToTable("CFG_tblFeatureHead");

            entity.Property(e => e.FeatureID).ValueGeneratedNever();
            entity.Property(e => e.Active).HasDefaultValue(false);
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.FeatureName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FeatureType)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.FeatureURL)
                .HasMaxLength(100)
                .HasDefaultValue("");
            entity.Property(e => e.IconURL)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.RecordType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("C");
        });

        modelBuilder.Entity<CFG_tblFeatureParam>(entity =>
        {
            entity.HasKey(e => e.ParameterID).HasName("PK__CFG_tblF__F80C6297D22D7A34");

            entity.ToTable("CFG_tblFeatureParam");

            entity.Property(e => e.ParameterID).ValueGeneratedNever();
            entity.Property(e => e.CustomFillType)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.ParameterTitle)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.ParameterType)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
        });

        modelBuilder.Entity<CFG_tblFeatureParamMapping>(entity =>
        {
            entity.HasKey(e => e.PMID).HasName("PK__CFG_tblF__5C86FF66766489B8");

            entity.ToTable("CFG_tblFeatureParamMapping");

            entity.Property(e => e.PMID).ValueGeneratedNever();
            entity.Property(e => e.DefaultOperator)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.DefaultValue)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.FeatureID).HasDefaultValue(-1L);
            entity.Property(e => e.ParameterID).HasDefaultValue(-1L);
        });

        modelBuilder.Entity<CFG_tblFeatureReportParam>(entity =>
        {
            entity.HasKey(e => e.ReportParamID).HasName("PK__CFG_tblF__64D4840BB0C25837");

            entity.ToTable("CFG_tblFeatureReportParam");

            entity.Property(e => e.ReportParamID).ValueGeneratedNever();
            entity.Property(e => e.ColumnName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.FeatureID).HasDefaultValue(-1L);
            entity.Property(e => e.GlobalParamName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.PMID).HasDefaultValue(-1L);
            entity.Property(e => e.ParameterID).HasDefaultValue(-1L);
            entity.Property(e => e.ReportParamName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.ReportParamType)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.ReportParamValue)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.TableName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.WhereClause)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasDefaultValue("");
        });

        modelBuilder.Entity<CFG_tblFiscalYear>(entity =>
        {
            entity.HasKey(e => e.FiscalID);

            entity.ToTable("CFG_tblFiscalYear");

            entity.Property(e => e.FiscalID).ValueGeneratedNever();
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.FiscalYear)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            entity.Property(e => e.StartDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<CFG_tblForgetPassword>(entity =>
        {
            entity.HasKey(e => e.ForgetPasswordID).HasName("PK_CFG_tblChangePassword");

            entity.ToTable("CFG_tblForgetPassword");

            entity.Property(e => e.Email)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e._2FA)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("2FA");
            entity.Property(e => e.createdOn).HasColumnType("datetime");
        });

        modelBuilder.Entity<CFG_tblLevelLength>(entity =>
        {
            entity.HasKey(e => e.TranID);

            entity.ToTable("CFG_tblLevelLength");

            entity.Property(e => e.TranID).ValueGeneratedNever();
        });

        modelBuilder.Entity<CFG_tblPwdPolicy>(entity =>
        {
            entity.HasKey(e => e.TranID);

            entity.ToTable("CFG_tblPwdPolicy");

            entity.Property(e => e.TranID).ValueGeneratedNever();
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<CFG_TblPwdHistory>(entity =>
        {
            entity.HasKey(e => e.TranID);

            entity.ToTable("CFG_TblPwdHistory");

            entity.Property(e => e.TranID).ValueGeneratedNever();
        });

        modelBuilder.Entity<CFG_tblRole>(entity =>
        {
            entity.HasKey(e => e.RoleID).HasName("PK__CFG_tblR__8AFACE3A39BF7024");

            entity.ToTable("CFG_tblRole");

            entity.Property(e => e.RoleID).ValueGeneratedNever();
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            entity.Property(e => e.RoleTilte)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CFG_tblRoleRight>(entity =>
        {
            entity.HasKey(e => e.TranID);
        });

        modelBuilder.Entity<CFG_tblSystemLog>(entity =>
        {
            entity.HasKey(e => e.TranID);

            entity.Property(e => e.AccessFrom)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.AccessTime)
                .HasMaxLength(8)
                .IsUnicode(false);
            entity.Property(e => e.DetailInfo)
                .HasMaxLength(5000)
                .IsUnicode(false);
            entity.Property(e => e.HeaderInfo)
                .HasMaxLength(2000)
                .IsUnicode(false);
            entity.Property(e => e.Info)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.LogType)
                .HasMaxLength(2)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CFG_tblTranFormat>(entity =>
        {
            entity.HasKey(e => e.TranID).HasName("PK__CFG_tblT__F70896290961BCC9");

            entity.ToTable("CFG_tblTranFormat");

            entity.Property(e => e.TokenName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TokenType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TokenValue)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CFG_tblUser>(entity =>
        {
            entity.HasKey(e => e.UserID).HasName("PK__CFG_tblU__1788CCACC12DDEC2");

            entity.ToTable("CFG_tblUser");

            entity.Property(e => e.UserID).ValueGeneratedNever();
            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.DisableComments)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ExpiryComments)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.LastLoginDate).HasColumnType("datetime");
            entity.Property(e => e.LastPwdChangeDate).HasColumnType("datetime");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            entity.Property(e => e.Password)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.UserFullName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.UserName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.UserNature)
                .HasMaxLength(1)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CFG_tblUserFavourite>(entity =>
        {
            entity.HasNoKey();
        });

        modelBuilder.Entity<CFG_tblUserGrp>(entity =>
        {
            entity.HasKey(e => e.UserGroupID);

            entity.ToTable("CFG_tblUserGrp");

            entity.Property(e => e.UserGroupID).ValueGeneratedNever();
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            entity.Property(e => e.UserGroupName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CFG_tblUserMapping>(entity =>
        {
            entity.HasKey(e => e.TranID);

            entity.ToTable("CFG_tblUserMapping");

            entity.Property(e => e.TranID).ValueGeneratedNever();
        });

        modelBuilder.Entity<CFG_tblUserPeriodSetting>(entity =>
        {
            entity.HasKey(e => e.TranID);

            entity.ToTable("CFG_tblUserPeriodSetting");

            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.EntryFromDate).HasColumnType("datetime");
            entity.Property(e => e.EntryToDate).HasColumnType("datetime");
            entity.Property(e => e.StartDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<GEN_tblBank>(entity =>
        {
            entity.HasKey(e => e.BankID);

            entity.ToTable("GEN_tblBank");

            entity.Property(e => e.BankID).ValueGeneratedNever();
            entity.Property(e => e.AccountNo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.BankCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.BankName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.BranchAddress)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.BranchCode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.BranchName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.IBAN)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            entity.Property(e => e.SwiftCode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
        });

        modelBuilder.Entity<GEN_tblCountry>(entity =>
        {
            entity.HasKey(e => e.CountryID).HasName("PK_CFG_tblCountry");

            entity.ToTable("GEN_tblCountry");

            entity.Property(e => e.CountryID).ValueGeneratedNever();
            entity.Property(e => e.Active).HasDefaultValue(true);
            entity.Property(e => e.CountryName)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<GEN_tblCurrency>(entity =>
        {
            entity.HasKey(e => e.CurrencyID).HasName("PK__GEN_tblC__14470B101B158B6B");

            entity.ToTable("GEN_tblCurrency");

            entity.Property(e => e.CurrencyID).ValueGeneratedNever();
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.CurrencyName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CurrencySymbol)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<GEN_tblDocumentType>(entity =>
        {
            entity.HasKey(e => e.DocumentTypeID)
                  .HasName("PK_GEN_tblDocumentType");

            entity.ToTable("GEN_tblDocumentType");

            entity.Property(e => e.DocumentTypeID)
                  .ValueGeneratedNever(); // Assuming you're assigning the ID manually

            entity.Property(e => e.DocumentTypeCode)
                  .HasMaxLength(20)
                  .IsUnicode(false); // Adjust length/type if needed

            entity.Property(e => e.DocumentType)
                  .HasMaxLength(100)
                  .IsUnicode(false); // Adjust length/type if needed

            entity.Property(e => e.Description)
                  .HasMaxLength(500)
                  .IsUnicode(false); // Optional

            entity.Property(e => e.FeatureID)
                  .IsRequired(false); // Nullable

            entity.Property(e => e.VoucherTypeID)
                  .IsRequired(false); // Nullable          
            entity.Property(e => e.CompanyID);
        });



        modelBuilder.Entity<GEN_tblPaymentMode>(entity =>
        {
            entity.HasKey(e => e.PaymentModeID);

            entity.ToTable("GEN_tblPaymentMode");

            entity.Property(e => e.PaymentModeID).ValueGeneratedNever();
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            entity.Property(e => e.PaymentModeCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.PaymentModeName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PaymentModeType)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("");
        });

        modelBuilder.Entity<GEN_tblPaymentTerm>(entity =>
        {
            entity.HasKey(e => e.PaymentTermID);

            entity.ToTable("GEN_tblPaymentTerm");

            entity.Property(e => e.PaymentTermID).ValueGeneratedNever();
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            entity.Property(e => e.PaymentTermCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.PaymentTermName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<GEN_tblProject>(entity =>
        {
            entity.HasKey(e => e.ProjectID);

            entity.ToTable("GEN_tblProject");

            entity.Property(e => e.ProjectID).ValueGeneratedNever();
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.EndTime).HasColumnType("datetime");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            entity.Property(e => e.ProjectCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ProjectName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.StartTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<GEN_tblTaxDetail>(entity =>
        {
            entity.HasKey(e => new { e.TaxID, e.TaxDetailID });

            entity.ToTable("GEN_tblTaxDetail");

            entity.Property(e => e.TaxDetailID).ValueGeneratedOnAdd();
            entity.Property(e => e.ApplyOn)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.CalculationType)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.Description)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("");
        });

        modelBuilder.Entity<GEN_tblTaxHead>(entity =>
        {
            entity.HasKey(e => e.TaxID);

            entity.ToTable("GEN_tblTaxHead");

            entity.Property(e => e.TaxID).ValueGeneratedNever();
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            entity.Property(e => e.TaxCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TaxName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TaxType)
                .HasMaxLength(2)
                .IsUnicode(false);
        });

        modelBuilder.Entity<GL_AccountCategory>(entity =>
        {
            entity.HasKey(e => e.AccountCategoryID);

            entity.ToTable("GL_AccountCategory");

            entity.Property(e => e.AccountCategoryID).ValueGeneratedNever();
            entity.Property(e => e.AccountCategoryName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.AccountGroup)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<GL_ChartOfAccount>(entity =>
        {
            entity.HasKey(e => e.AccountID);

            entity.ToTable("GL_ChartOfAccount");

            entity.Property(e => e.AccountID).ValueGeneratedNever();
            entity.Property(e => e.AccountCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.AccountName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.AccountNature)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.AccountType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            entity.Property(e => e.Notes)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.OldCode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
        });

        modelBuilder.Entity<GL_CostCenter>(entity =>
        {
            entity.HasKey(e => e.CostCenterID);

            entity.ToTable("GL_CostCenter");

            entity.Property(e => e.Active).HasDefaultValue(true);
            entity.Property(e => e.CostCenterCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CostCenterName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CostCenterType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<GL_VoucherType>(entity =>
        {
            entity.HasKey(e => e.VoucherTypeID);

            entity.ToTable("GL_VoucherType");

            entity.Property(e => e.VoucherTypeID).ValueGeneratedNever();
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.DefaultAccountID).HasDefaultValueSql("('')");
            entity.Property(e => e.EntryType)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.LastVoucherNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            entity.Property(e => e.VoucherCategory)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.VoucherPrefix)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.VoucherTypeName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<GL_tblBeneficiary>(entity =>
        {
            entity.HasKey(e => e.BeneficiaryID);

            entity.ToTable("GL_tblBeneficiary");

            entity.Property(e => e.BeneficiaryID).ValueGeneratedNever();
            entity.Property(e => e.Address)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.BeneficiaryCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.BeneficiaryName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ContactNo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
        });

        modelBuilder.Entity<GL_tblVoucherDetail>(entity =>
        {
            entity.HasKey(e => new { e.TranID, e.TranDtlID });

            entity.ToTable("GL_tblVoucherDetail");

            entity.Property(e => e.TranDtlID).ValueGeneratedOnAdd();
            entity.Property(e => e.BankStatus)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.ChequeDate).HasColumnType("datetime");
            entity.Property(e => e.ChequeNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.HeaderRow)
                .IsRequired()
                .HasDefaultValueSql("('')");
            entity.Property(e => e.Narration)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasDefaultValue("");
        });

        modelBuilder.Entity<GL_tblVoucherHead>(entity =>
        {
            entity.HasKey(e => e.TranID).HasName("PK_GL_tblVoucherHead_1");

            entity.ToTable("GL_tblVoucherHead");

            entity.Property(e => e.TranID).ValueGeneratedNever();
            entity.Property(e => e.ApprovalStatus)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.EntryType)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            entity.Property(e => e.ReferenceDate).HasColumnType("datetime");
            entity.Property(e => e.ReferenceNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.Remarks)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.Source)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.VoucherDate).HasColumnType("datetime");
            entity.Property(e => e.VoucherID)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PUR_tblPurchaseInvoiceDetail>(entity =>
        {
            entity.HasKey(e => new { e.TranID, e.TranDtlID });

            entity.ToTable("PUR_tblPurchaseInvoiceDetail");

            entity.Property(e => e.TranDtlID)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.TransactionDate).HasColumnType("datetime");
            entity.Property(e => e.TransactionID)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PUR_tblPurchaseInvoiceHead>(entity =>
        {
            entity.HasKey(e => e.TranID);

            entity.ToTable("PUR_tblPurchaseInvoiceHead");

            entity.Property(e => e.TranID).ValueGeneratedNever();
            entity.Property(e => e.BillDate).HasColumnType("datetime");
            entity.Property(e => e.BillNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            entity.Property(e => e.RefDate).HasColumnType("datetime");
            entity.Property(e => e.RefNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.Remarks)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.TransactionDate).HasColumnType("datetime");
            entity.Property(e => e.DocumentTypeID);


        });

        modelBuilder.Entity<SAL_tblSaleInvoiceDetail>(entity =>
        {
            entity.HasKey(e => new { e.TranID, e.TranDtlID });

            entity.ToTable("SAL_tblSaleInvoiceDetail");

            entity.Property(e => e.TranID).ValueGeneratedOnAdd();
            entity.Property(e => e.DeliveryDate).HasColumnType("datetime");
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.TransactionDate).HasColumnType("datetime");
            entity.Property(e => e.TransactionID)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<SAL_tblSaleInvoiceHead>(entity =>
        {
            entity.HasKey(e => e.TranID);

            entity.ToTable("SAL_tblSaleInvoiceHead");

            entity.Property(e => e.TranID).ValueGeneratedNever();
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.DueDate).HasColumnType("datetime");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            entity.Property(e => e.RefDate).HasColumnType("datetime");
            entity.Property(e => e.RefNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.Remarks)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.TransactionDate).HasColumnType("datetime");
            entity.Property(e => e.TransactionID)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DocumentTypeID)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("");
        });

        modelBuilder.Entity<SC_TblPartyCategory>(entity =>
        {
            entity.HasKey(e => e.PartyCategoryID);

            entity.ToTable("SC_tblPartyCategory");

            entity.Property(e => e.PartyCategoryID).ValueGeneratedNever();
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            entity.Property(e => e.PartyCategoryCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.PartyCategoryName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<SC_tblDrCrDetail>(entity =>
        {
            entity.HasKey(e => new { e.TranID, e.TranDtlID });

            entity.ToTable("SC_tblDrCrDetail");

            entity.Property(e => e.TransactionDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<SC_tblDrCrHead>(entity =>
        {
            entity.HasKey(e => e.TranID);

            entity.ToTable("SC_tblDrCrHead");

            entity.Property(e => e.TranID).ValueGeneratedNever();
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            entity.Property(e => e.Nature)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.ReferenceDate).HasColumnType("datetime");
            entity.Property(e => e.ReferenceNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.Remarks)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.TransactionDate).HasColumnType("datetime");

        });

        modelBuilder.Entity<SC_tblItem>(entity =>
        {
            entity.HasKey(e => e.ItemID);

            entity.ToTable("SC_tblItem");

            entity.Property(e => e.ItemID).ValueGeneratedNever();
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.ItemCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ItemName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ItemTag)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            entity.Property(e => e.OldCode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
        });

        modelBuilder.Entity<SC_tblParty>(entity =>
        {
            entity.HasKey(e => e.PartyID);

            entity.ToTable("SC_tblParty");

            entity.Property(e => e.PartyID).ValueGeneratedNever();
            entity.Property(e => e.Address)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.BankAccountCode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.BillingAddress)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.BranchCode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.BranchName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            entity.Property(e => e.NIC)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.NTN)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.OldCode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.PartyCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.PartyName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PartyStatus)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.PartyType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("C");
            entity.Property(e => e.STRN)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.Telephone)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("");
        });

        modelBuilder.Entity<SC_tblPartyAdjustment>(entity =>
        {
            entity.HasKey(e => e.PartyAdjustmentId).HasName("PK_CFG_tblPartyAdjustment");
            entity.ToTable("SC_tblPartyAdjustment");


            entity.Property(e => e.AdjustmentDate).HasColumnType("datetime");
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.RefType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<SC_tblRecPayDetail>(entity =>
        {
            entity.HasKey(e => new { e.TranID, e.TranDtlID });

            entity.ToTable("SC_tblRecPayDetail");

            entity.Property(e => e.TransactionDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<SC_tblRecPayHead>(entity =>
        {
            entity.HasKey(e => e.TranID);

            entity.ToTable("SC_tblRecPayHead");

            entity.Property(e => e.TranID).ValueGeneratedNever();
            entity.Property(e => e.BankDate).HasColumnType("datetime");
            entity.Property(e => e.BankStatus)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.InstrumentDate).HasColumnType("datetime");
            entity.Property(e => e.InstrumentNumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            entity.Property(e => e.Nature)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.ReferenceDate).HasColumnType("datetime");
            entity.Property(e => e.ReferenceNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.Remarks)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.TransactionDate).HasColumnType("datetime");
            entity.Property(e => e.TransactionID)
                 .HasMaxLength(50)
                 .IsUnicode(false);
        });

        modelBuilder.Entity<SC_tblItemType>(entity =>
        {
            entity.HasKey(e => e.TypeID);

            entity.ToTable("SC_tblItemType");

            entity.Property(e => e.TypeID).ValueGeneratedNever();
            entity.Property(e => e.TypeCode)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.TypeName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TypePrefix)
                .HasMaxLength(3)
                .IsUnicode(false);
        });

        modelBuilder.Entity<SC_tblUOM>(entity =>
        {
            entity.HasKey(e => e.UOMID);

            entity.ToTable("SC_tblUOM");

            entity.Property(e => e.UOMID).ValueGeneratedNever();
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            entity.Property(e => e.UOMCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.UOMName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<vw_GL_ChartOfAccountLevel>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_GL_ChartOfAccountLevel");

            entity.Property(e => e.AccountType)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.FifthLevelAccountCode)
                .HasMaxLength(13)
                .IsUnicode(false);
            entity.Property(e => e.FirstLevelAccountCode)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.FourthLevelAccountCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.SecondLevelAccountCode)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.SeventhLevelAccountCode)
                .HasMaxLength(19)
                .IsUnicode(false);
            entity.Property(e => e.SixthLevelAccountCode)
                .HasMaxLength(16)
                .IsUnicode(false);
            entity.Property(e => e.ThirdLevelAccountCode)
                .HasMaxLength(6)
                .IsUnicode(false);
        });

        modelBuilder.Entity<vw_GL_ChartOfAccountLevel2>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_GL_ChartOfAccountLevel2");

            entity.Property(e => e.AccountCode)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.AccountName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Level1AccountCode)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Level1AccountName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<vw_GL_ChartOfAccountLevel3>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_GL_ChartOfAccountLevel3");

            entity.Property(e => e.AccountCode)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.AccountName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Level1AccountCode)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Level1AccountName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Level2AccountCode)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.Level2AccountName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<vw_GL_ChartOfAccountLevel4>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_GL_ChartOfAccountLevel4");

            entity.Property(e => e.AccountCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.AccountName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Level1AccountCode)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Level1AccountName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Level2AccountCode)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.Level2AccountName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Level3AccountCode)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.Level3AccountName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<vw_GL_ChartOfAccountLevel5>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_GL_ChartOfAccountLevel5");

            entity.Property(e => e.AccountCode)
                .HasMaxLength(13)
                .IsUnicode(false);
            entity.Property(e => e.AccountName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Level1AccountCode)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Level1AccountName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Level2AccountCode)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.Level2AccountName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Level3AccountCode)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.Level3AccountName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Level4AccountCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Level4AccountName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<vw_GL_ChartOfAccountLevel6>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_GL_ChartOfAccountLevel6");

            entity.Property(e => e.AccountCode)
                .HasMaxLength(16)
                .IsUnicode(false);
            entity.Property(e => e.AccountName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Level1AccountCode)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Level1AccountName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Level2AccountCode)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.Level2AccountName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Level3AccountCode)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.Level3AccountName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Level4AccountCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Level4AccountName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Level5AccountCode)
                .HasMaxLength(13)
                .IsUnicode(false);
            entity.Property(e => e.Level5AccountName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<vw_GL_ChartOfAccountLevel7>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_GL_ChartOfAccountLevel7");

            entity.Property(e => e.AccountCode)
                .HasMaxLength(19)
                .IsUnicode(false);
            entity.Property(e => e.AccountName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Level1AccountCode)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Level1AccountName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Level2AccountCode)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.Level2AccountName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Level3AccountCode)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.Level3AccountName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Level4AccountCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Level4AccountName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Level5AccountCode)
                .HasMaxLength(13)
                .IsUnicode(false);
            entity.Property(e => e.Level5AccountName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Level6AccountCode)
                .HasMaxLength(16)
                .IsUnicode(false);
            entity.Property(e => e.Level6AccountName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
