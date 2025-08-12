using BL_DLL.AdminRepository;
using BL_DLL.Controller.Configuration;
using BL_DLL.Controller.GeneralLedger;
using BL_DLL.Controller.SupplyChain;
using BL_DLL.Controller;
using BL_DLL.General;
using BL_DLL.GeneralRepo;
using BL_DLL.PurchaseRepo;
using BL_DLL.UserRepo;
using ERP_BLL.Classes;
using Microsoft.Extensions.Options;
using static BL_DLL.General.Email;
using BL_DLL.WorkFlowRepo;
using BL_DLL.AdminRepo.Features;
using BL_DLL.AdminRepo;
using BL_DLL.MessageRepo;
using MODELS_DLL.Models;
using BL_DLL.HumanResourceRepo;
using BL_DLL.SupplyChainRepo;
using BL_DLL.GeneralFunctions;


namespace CoreAngular.Server.DIContainer
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Configuration Bindings
            services.AddSingleton<IConfiguration>(configuration);
            services.Configure<EncryptionSettings>(configuration.GetSection("Encryption"));
            services.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));

            // Utility / Helper Services
            services.AddSingleton<clsExcelUtility>();
            services.AddSingleton<clsNetworkUtils>();
            services.AddSingleton<clsEncryption>();
            services.AddScoped<clsGeneralFunction>();
            services.AddSingleton<clsReports>();
            services.AddScoped<clsReportsData>();
            services.AddScoped<clsWorkFlowUtility>();

            // Email Service
            services.AddScoped<Email>(sp =>
            {
                var settings = sp.GetRequiredService<IOptions<EmailSettings>>().Value;
                var encryption = sp.GetRequiredService<clsEncryption>();
                return new Email(settings, encryption);
            });

            // Repositories
            services.AddScoped<UserRoleRepository>();
            services.AddScoped<GeneralRepository>();
            services.AddScoped<CostCenterRepository>();
            services.AddScoped<ChartOfAccountRepository>();
            services.AddScoped<CurrencyRepository>();
            services.AddScoped<BranchRepository>();
            services.AddScoped<BankRepository>();
            services.AddScoped<ClosingRepository>();
            services.AddScoped<BeneficiaryRepository>();
            services.AddScoped<FeatureHeadRepository>();
            services.AddScoped<TaxRepository>();
            services.AddScoped<CompanyRepository>();
            services.AddScoped<VoucherRepository>();
            services.AddScoped<ProjectRepository>();
            services.AddScoped<PartyCategoryRepository>();
            services.AddScoped<TypeRepository>();
            services.AddScoped<UOMRepository>();
            services.AddScoped<GLRepository>();
            services.AddScoped<PaymentModeRepository>();
            services.AddScoped<PaymentTermsRepository>();
            services.AddScoped<PartyRepository>();
            services.AddScoped<SalesInvoiceRepository>();
            services.AddScoped<PurchaseInvoiceRepository>();
            services.AddScoped<ItemRepository>();
            services.AddScoped<DocumentTypeRepository>();
            services.AddScoped<PartyAdjustmentRepository>();
            services.AddScoped<ReceiptPaymentRepository>();
            services.AddScoped<DebitCreditNoteRepository>();
            services.AddScoped<AdminRepository>();
            services.AddScoped<AdminRepository>();
            services.AddScoped<TemplateRepository>();
            services.AddScoped<TemplateDetailRepository>();
            services.AddScoped<UserGroupRepository>();
            services.AddScoped<UserGroupMappingRepository>();
            services.AddScoped<WorkFlowGroupRepository>();
            services.AddScoped<WFGroupMappingRepository>();
            services.AddScoped<WorkFlowRepository>();
            services.AddScoped<WorkFlowDetailRepository>();
            services.AddScoped<FeatureParamRepository>();
            services.AddScoped<FeatureReportParamRepository>();
            services.AddScoped<FeatureParamMappingRepository>();
            services.AddScoped<FeatureColumnRepository>();
            services.AddScoped<WFConditionRepo>();
            services.AddScoped<ReportDesignerRepository>();
            services.AddScoped<MessageRepository>();
            services.AddScoped<AreaRepository>();
            services.AddScoped<CityRepository>();
            services.AddScoped<CountryRepository>();
            services.AddScoped<RegionRepository>();
            services.AddScoped<TerritoryRepository>();
            services.AddScoped<ZoneRepository>();
            services.AddScoped<EmployeeRepository>();
            services.AddScoped<PricelistRepository>();
            services.AddScoped<PurchaseOrderRepository>();
            services.AddScoped<ItemCategoryRepository>();
            services.AddScoped<WarehouseRepository>();
            services.AddScoped<ItemClassificationRepository>();
            services.AddScoped<PurchaseQuotationRepository>();
            services.AddScoped<ItemGroupRepository>();
            services.AddScoped<StocktypeRepository>();
            services.AddScoped<PartyGroupRepository>();
            services.AddScoped<PartyContactRepository>();
            services.AddScoped<TransporterRepository>();
            services.AddScoped<PartyDeliveryLocationRepository>();
            services.AddScoped<RequisitionRepository>();
            services.AddScoped<PurchaseGRNRepository>();
            services.AddScoped<PurchaseInvoiceReturnRepository>();
            services.AddScoped<POReturnRepository>();

            return services;
        }
    }
}
