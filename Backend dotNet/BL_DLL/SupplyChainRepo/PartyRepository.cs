using Azure;
using BL_DLL.Controller;
using BL_DLL.Controller.Configuration;
using BL_DLL.Controller.SupplyChain;
using BL_DLL.General;
using BL_DLL.GeneralRepo;
using Dapper;
using DocumentFormat.OpenXml.Wordprocessing;
using ERP_BLL.Classes;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MODELS_DLL.Data;
using MODELS_DLL.Models;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Reflection;
using static BL_DLL.Controller.Configuration.SalesInvoiceRepository;
using static ERP_BLL.Classes.clsGeneralFunction;
using static Org.BouncyCastle.Asn1.Cmp.Challenge;


public class PartyRepository
{
    private readonly SqlConnection _con;

    private readonly clsGeneralFunction objgeneral;
    public readonly PartyCategoryRepository _partyCatRepo;
    public readonly PaymentModeRepository _paymentMode;
    public readonly PaymentTermsRepository _paymentTerm;
    public readonly TaxRepository _taxRepo;
    public readonly ChartOfAccountRepository _chartOfAccountRepo;
    public PartyRepository(clsGeneralFunction general, PartyCategoryRepository? partyCatRepo,
        PaymentModeRepository? paymentModeRepo, PaymentTermsRepository? _paytermRepo, TaxRepository? tax, ChartOfAccountRepository? coaRepo)
    {
        objgeneral = general;
        _partyCatRepo = partyCatRepo;
        string connectionString = GetConnectionString();
        _con = new SqlConnection(connectionString);
        _paymentMode = paymentModeRepo;
        _paymentTerm = _paytermRepo;
        _taxRepo = tax;
        _chartOfAccountRepo = coaRepo;
    }

    public PartyResult GetParties(long companyId, PartyFilter filter)
    {
        using (IDbConnection db = new SqlConnection(GetConnectionString()))
        {
            var parameters = new DynamicParameters();
            parameters.Add("@CompanyID", companyId);
            parameters.Add("@PartyName", filter.PartyName);
            parameters.Add("@PartyCode", filter.PartyCode);
            parameters.Add("@PartyType", filter.PartyType);
            parameters.Add("@Active", filter.Active);
            parameters.Add("@PageNumber", filter.PageNumber );
            parameters.Add("@PageSize", filter.PageSize);
            parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

            List<SC_tblParty> list=  db.Query<SC_tblParty>(
                "sp_GetParties",
                parameters,
                commandType: CommandType.StoredProcedure
            ).ToList();

            int totalCount = parameters.Get<int>("@TotalCount");

            return new PartyResult
            {
                parties = list,
                TotalCount = totalCount
            };
        }
    }
    public class PartyResult
    {
        public List<SC_tblParty> parties { get; set; }
        public int TotalCount { get; set; }
    }

    public SC_tblParty GetPartyById(long id)
    {
        using var conn = new SqlConnection(GetConnectionString());
        return conn.QueryFirstOrDefault<SC_tblParty>("sp_GetPartyById", new { PartyID = id }, commandType: CommandType.StoredProcedure);
    }

    public long GetPartyIdFromName(string PartyName)
    {
        SC_tblParty item;
        using (var connection = new SqlConnection(GetConnectionString()))
        {
            string sql = "SELECT TOP 1 * FROM SC_tblParty WHERE PartyName = @PartyName";
            item = connection.QueryFirstOrDefault<SC_tblParty>(sql, new { PartyName });
        }
        if(item!=null)
        {
            return item.PartyID;
        }
        else { return 0; }
    }

    public async Task<int> CreateParty(SC_tblParty entity)
    {
        using (IDbConnection db = new SqlConnection(GetConnectionString()))
        {
            int tranId = GetMaxID(TableNames.tblParty.TableName, TableNames.tblParty.PrimaryKey);
            //entity.PartyCategoryID = tranId;

            string code = GenerateTransactionID(Convert.ToInt64(FeatureTable.Party), entity.CompanyID, DateTime.Now, tranId, 0);

            entity.PartyCode = code;
            var p = new DynamicParameters();
            p.Add("@PartyID", tranId);
            p.Add("@PartyCode", entity.PartyCode);
            p.Add("@PartyType", entity.PartyType);
            p.Add("@PartyName", entity.PartyName);
            p.Add("@PartyCategoryID", entity.PartyCategoryID);
            p.Add("@Telephone", entity.Telephone);
            p.Add("@Email", entity.Email);
            p.Add("@Address", entity.Address);
            p.Add("@BillingAddress", entity.BillingAddress);
            p.Add("@PartyStatus", entity.PartyStatus);
            p.Add("@PaymentTermID", entity.PaymentTermID);
            p.Add("@PaymentModeID", entity.PaymentModeID);
            p.Add("@BankAccountCode", entity.BankAccountCode);
            p.Add("@BranchCode", entity.BranchCode);
            p.Add("@BranchName", entity.BranchName);
            p.Add("@IsRegistered", entity.IsRegistered);
            p.Add("@STRN", entity.STRN);
            p.Add("@Filer", entity.Filer);
            p.Add("@NIC", entity.NIC);
            p.Add("@NTN", entity.NTN);
            p.Add("@TaxID", entity.TaxID);
            p.Add("@RegAdvTaxRate", entity.RegAdvTaxRate);
            p.Add("@UnRegAdvTaxRate", entity.UnRegAdvTaxRate);
            p.Add("@ReceivableAccountID", entity.ReceivableAccountID);
            p.Add("@AdvReceivableAccountID", entity.AdvReceivableAccountID);
            p.Add("@PayableAccountID", entity.PayableAccountID);
            p.Add("@AdvPayableAccountID", entity.AdvPayableAccountID);
            p.Add("@RegAdvTaxAccountID", entity.RegAdvTaxAccountID);
            p.Add("@UnRegAdvTaxAccountID", entity.UnRegAdvTaxAccountID);
            p.Add("@OldCode", entity.OldCode);
            p.Add("@Active", entity.Active);

            p.Add("@CommissionAgentID", entity.CommissionAgentID);
            p.Add("@PartyContactID", entity.PartyContactID);
            p.Add("@NativeTag", entity.NativeTag);

            p.Add("@CompanyID", entity.CompanyID);
            p.Add("@CreatedUserID", entity.CreatedUserID);

            await db.ExecuteAsync("sp_CreateParty", p, commandType: CommandType.StoredProcedure);

            return tranId;
        }

    }

    public async Task<int> UpdateParty(SC_tblParty entity)
    {
        using var db = new SqlConnection(GetConnectionString());

        var p = new DynamicParameters();
        p.Add("@PartyID", entity.PartyID);
        p.Add("@PartyCode", entity.PartyCode);
        p.Add("@PartyType", entity.PartyType);
        p.Add("@PartyName", entity.PartyName);
        p.Add("@PartyCategoryID", entity.PartyCategoryID);
        p.Add("@Telephone", entity.Telephone);
        p.Add("@Email", entity.Email);
        p.Add("@Address", entity.Address);
        p.Add("@BillingAddress", entity.BillingAddress);
        p.Add("@PartyStatus", entity.PartyStatus);
        p.Add("@PaymentTermID", entity.PaymentTermID);
        p.Add("@PaymentModeID", entity.PaymentModeID);
        p.Add("@BankAccountCode", entity.BankAccountCode);
        p.Add("@BranchCode", entity.BranchCode);
        p.Add("@BranchName", entity.BranchName);
        p.Add("@IsRegistered", entity.IsRegistered);
        p.Add("@STRN", entity.STRN);
        p.Add("@Filer", entity.Filer);
        p.Add("@NIC", entity.NIC);
        p.Add("@NTN", entity.NTN);
        p.Add("@TaxID", entity.TaxID);
        p.Add("@RegAdvTaxRate", entity.RegAdvTaxRate);
        p.Add("@UnRegAdvTaxRate", entity.UnRegAdvTaxRate);
        p.Add("@ReceivableAccountID", entity.ReceivableAccountID);
        p.Add("@AdvReceivableAccountID", entity.AdvReceivableAccountID);
        p.Add("@PayableAccountID", entity.PayableAccountID);
        p.Add("@AdvPayableAccountID", entity.AdvPayableAccountID);
        p.Add("@RegAdvTaxAccountID", entity.RegAdvTaxAccountID);
        p.Add("@UnRegAdvTaxAccountID", entity.UnRegAdvTaxAccountID);
        p.Add("@OldCode", entity.OldCode);
        p.Add("@Active", entity.Active);
        p.Add("@CompanyID", entity.CompanyID);

        p.Add("@CommissionAgentID", entity.CommissionAgentID);
        p.Add("@PartyContactID", entity.PartyContactID);
        p.Add("@NativeTag", entity.NativeTag);

        p.Add("@ModifiedUserID", entity.ModifiedUserID);

        int retval = await db.ExecuteAsync(sql: "dbo.sp_UpdateParty", param: p, commandType: CommandType.StoredProcedure, commandTimeout: 30);

        return retval;

    }

    public async Task<int> DeleteParty(long partyId)
    {
        using (IDbConnection db = new SqlConnection(GetConnectionString()))
        {
            var parameters = new DynamicParameters();
            parameters.Add("@PartyID", partyId);

            return await db.ExecuteAsync("sp_DeleteParty", parameters, commandType: CommandType.StoredProcedure);
        }
    }

    public async Task<int> DeleteMultipleParty(List<long> Ids)
    {
        using (IDbConnection db = new SqlConnection(GetConnectionString()))
        {
            db.Open();
            using (var transaction = db.BeginTransaction())
            {
                try
                {
                    int totalRowsAffected = 0;
                    foreach (var id in Ids)
                    {
                        //string res = objgeneral.CheckDeleteValidation("PartyID", id, TableNameEnum.SC_tblParty.ToString());
                        ////if (res == "")
                        //{
                            var parameters = new DynamicParameters();
                            parameters.Add("@PartyID", id);
                            
                            int rowsAffected = await db.ExecuteAsync(
                                "sp_DeleteParty",
                                parameters,
                                transaction: transaction,
                                commandType: CommandType.StoredProcedure);

                            totalRowsAffected += rowsAffected;
                        //}
                        //else
                        //{
                        //    throw new Exception("Delete conflict");
                        //}
                    }

                    transaction.Commit();
                    return totalRowsAffected;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }



    #region Use Dapper 
    public List<PartyLedgerReport> GetPartyLedger(pParamModel pParamModel)  
    {
        List<PartyLedgerReport> dt_PartyLedgerReport = new List<PartyLedgerReport>();
        try
        {
            string strExecSP = "", pWhereClause = "";

            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();

            dt_PartyLedgerReport = _con.Query<PartyLedgerReport>("sp_SC_PartyLedger", new
            {
                @FromDate = pParamModel.BetweenFromDate,
                @ToDate = pParamModel.BetweenToDate,
                @BranchFrom = pParamModel.BranchIDFrom,
                @BranchTo = pParamModel.BranchIDTo,
                @PartyIDFrom = pParamModel.PartyIDFrom,
                @PartyIDTo = pParamModel.PartyIDTo,
                @PartyType = pParamModel.pPartyType,
                @CompanyID = pParamModel.pCompanyID,
            }, commandType: CommandType.StoredProcedure).ToList();
            _con.Close();

            dt_PartyLedgerReport = dt_PartyLedgerReport.OrderBy(x => x.SEQ).ToList();
        }
        catch (Exception)
        {
            _con.Close();
            dt_PartyLedgerReport = new List<PartyLedgerReport>();
        }

        return dt_PartyLedgerReport;
    }
    public List<PartyOutstandingReport> GetPartyOutStanding(pParamModel pParamModel)
    {
        List<PartyOutstandingReport> dt_PartyOutstandingReport = new List<PartyOutstandingReport>();
        try
        {
            string strExecSP = "", pWhereClause = "";

            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();

            dt_PartyOutstandingReport = _con.Query<PartyOutstandingReport>("sp_GL_PartyOutstanding", new
            {
                @FromDate = pParamModel.BetweenFromDate,
                @ToDate = pParamModel.BetweenToDate,
                @BranchFrom = pParamModel.BranchIDFrom,
                @BranchTo = pParamModel.BranchIDTo,
                @PartyIDFrom = pParamModel.PartyIDFrom,
                @PartyIDTo = pParamModel.PartyIDTo,
                //@PartyType = pParamModel.pPartyType,
                @CompanyID = pParamModel.pCompanyID,
                @Nature = pParamModel.Nature.Equals("All") ? "A" : pParamModel.Nature,
            }, commandType: CommandType.StoredProcedure).ToList();
            _con.Close();

        }
        catch (Exception)
        {
            _con.Close();
            dt_PartyOutstandingReport = new List<PartyOutstandingReport>();
        }

        return dt_PartyOutstandingReport;
    }

    public List<CollectionDetailReport> GetCollectionDetail(pParamModel pParamModel)
    {
        List<CollectionDetailReport> dt_CollectionDetailReport = new List<CollectionDetailReport>();
        try
        {
            string strQuery = "", pWhereClause = "";
            var parameters = new Dictionary<string, object>();

            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();

            if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
                pWhereClause = " AND TransactionDate Between @FromDate AND @ToDate ";

            if (pParamModel.Branch.Count() > 0)
                pWhereClause += " AND BranchID IN @BranchID ";

            if (pParamModel.Party.Count() > 0)
                pWhereClause += " AND PartyID IN @PartyID ";

            if (!string.IsNullOrWhiteSpace(pParamModel.pPartyType) && (pParamModel.pPartyType.Equals("C") || pParamModel.pPartyType.Equals("S")))
                pWhereClause += " AND PartyType = @PartyType ";
            else if (!string.IsNullOrWhiteSpace(pParamModel.pPartyType) && pParamModel.pPartyType.Equals("B"))
                pWhereClause += " AND PartyType IN ('C','S') ";

            if (!string.IsNullOrWhiteSpace(pParamModel.Nature) && !pParamModel.Nature.Equals("All"))
                pWhereClause += " AND Nature = @Nature ";

            if (pParamModel.pDocumentTypeList.Count() > 0)
                pWhereClause += " AND DocumentTypeID IN @DocumentTypeID ";

            strQuery = @$"SELECT TransactionID,TransactionDate,/*TranType,*/ BankStatus,PartyCategoryCode,PartyCategoryName,/*PartyGroupCode,PartyGroupTitle,*/PartyCode,PartyName,
                    ReferenceNo,ReferenceDate,Remarks,PaymentModeCode,PaymentModeName,BankName,ProjectCode,ProjectName,CostCenterCode,CostCenterName,TaxCode,TaxName,
                    Amount,TaxableAmount1,TaxRate1,TaxAmount1 As Tax1, TaxableAmount2,TaxRate2, TaxAmount2 as Tax2, TaxableAmount3,TaxRate3,TaxAmount3 as Tax3,
                    /*Writeoff,*/NetAmount
                    FROM vw_SC_PartyPaymentReceipt
                    INNER JOIN CFG_tblCompany ON vw_SC_PartyPaymentReceipt.CompanyID= CFG_tblCompany.CompanyID 
                    WHERE vw_SC_PartyPaymentReceipt.CompanyID = @CompanyID {pWhereClause} ";

            parameters = new Dictionary<string, object>();

            if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
            {
                parameters.Add("@FromDate", pParamModel.BetweenFromDate);
                parameters.Add("@ToDate", pParamModel.BetweenToDate);
            }

            if (pParamModel.Party.Count() > 0)
                parameters.Add("@PartyID", pParamModel.Party);

            if (!string.IsNullOrWhiteSpace(pParamModel.pPartyType) && (pParamModel.pPartyType.Equals("C") || pParamModel.pPartyType.Equals("S")))
                parameters.Add("@PartyType", pParamModel.pPartyType);

            if (!string.IsNullOrWhiteSpace(pParamModel.Nature) && !pParamModel.Nature.Equals("All"))
                parameters.Add("@Nature", pParamModel.Nature);

            if (pParamModel.pDocumentTypeList.Count() > 0)
                parameters.Add("@DocumentTypeID", pParamModel.pDocumentTypeList);


            parameters.Add("@CompanyID", pParamModel.pCompanyID);
            dt_CollectionDetailReport = _con.Query<CollectionDetailReport>(strQuery, parameters).ToList();

            _con.Close();

        }
        catch (Exception)
        {
            _con.Close();
            dt_CollectionDetailReport = new List<CollectionDetailReport>();
        }

        return dt_CollectionDetailReport;
    }
    public List<CollectionSummaryReport> GetCollectionSummary(pParamModel pParamModel)
    {
        List<CollectionSummaryReport> dt_CollectionSummaryReport = new List<CollectionSummaryReport>();
        try
        {
            string strQuery = "", pWhereClause = "";
            var parameters = new Dictionary<string, object>();

            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();

            if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
                pWhereClause = " AND TransactionDate Between @FromDate AND @ToDate ";

            if (pParamModel.Branch.Count() > 0)
                pWhereClause += " AND BranchID IN @BranchID ";

            if (pParamModel.Party.Count() > 0)
                pWhereClause += " AND PartyID IN @PartyID ";

            if (!string.IsNullOrWhiteSpace(pParamModel.pPartyType) && (pParamModel.pPartyType.Equals("C") || pParamModel.pPartyType.Equals("S")))
                pWhereClause += " AND PartyType = @PartyType ";
            else if (!string.IsNullOrWhiteSpace(pParamModel.pPartyType) && pParamModel.pPartyType.Equals("B"))
                pWhereClause += " AND PartyType IN ('C','S') ";

            if (!string.IsNullOrWhiteSpace(pParamModel.Nature) && !pParamModel.Nature.Equals("All"))
                pWhereClause += " AND Nature = @Nature ";

            if (pParamModel.pDocumentTypeList.Count() > 0)
                pWhereClause += " AND DocumentTypeID IN @DocumentTypeID ";

            strQuery = @$"SELECT TransactionID,TransactionDate,/*TranType,*/BankStatus,PartyCategoryCode,PartyCategoryName,/*PartyGroupCode,PartyGroupTitle,*/PartyCode,PartyName,
                    ReferenceNo,ReferenceDate,Remarks,PaymentModeCode,PaymentModeName,BankName,TotalAmount As Amount,TotalTaxAmount1 as Tax1, TotalTaxAmount2 as Tax2,
                    TotalTaxAmount3 as Tax3,/*TotalWriteoff As WriteOff,*/TotalNetAmount As NetAmount
                    FROM vw_SC_PartyPaymentReceipt
                    INNER JOIN CFG_tblCompany ON vw_SC_PartyPaymentReceipt.CompanyID= CFG_tblCompany.CompanyID 
                    WHERE vw_SC_PartyPaymentReceipt.CompanyID = @CompanyID {pWhereClause} 
                    GROUP BY TransactionID,TransactionDate,/*TranType,*/BankStatus,PartyCategoryCode,PartyCategoryName,/*PartyGroupCode,PartyGroupTitle,*/PartyCode,PartyName,
                    ReferenceNo,ReferenceDate,Remarks,PaymentModeCode,PaymentModeName,BankName,TotalAmount,TotalTaxAmount1, TotalTaxAmount2,
                    TotalTaxAmount3,/*TotalWriteoff*/TotalNetAmount ";

            parameters = new Dictionary<string, object>();

            if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
            {
                parameters.Add("@FromDate", pParamModel.BetweenFromDate);
                parameters.Add("@ToDate", pParamModel.BetweenToDate);
            }

            if (pParamModel.Party.Count() > 0)
                parameters.Add("@PartyID", pParamModel.Party);

            if (!string.IsNullOrWhiteSpace(pParamModel.pPartyType) && (pParamModel.pPartyType.Equals("C") || pParamModel.pPartyType.Equals("S")))
                parameters.Add("@PartyType", pParamModel.pPartyType);

            if (!string.IsNullOrWhiteSpace(pParamModel.Nature) && !pParamModel.Nature.Equals("All"))
                parameters.Add("@Nature", pParamModel.Nature);

            if (pParamModel.pDocumentTypeList.Count() > 0)
                parameters.Add("@DocumentTypeID", pParamModel.pDocumentTypeList);

            parameters.Add("@CompanyID", pParamModel.pCompanyID);

            dt_CollectionSummaryReport = _con.Query<CollectionSummaryReport>(strQuery, parameters).ToList();

            _con.Close();

        }
        catch (Exception)
        {
            _con.Close();
            dt_CollectionSummaryReport = new List<CollectionSummaryReport>();
        }

        return dt_CollectionSummaryReport;
    }
    public List<PaymentDetailReport> GetPaymentDetail(pParamModel pParamModel)
    {
        List<PaymentDetailReport> dt_PaymentDetailReport = new List<PaymentDetailReport>();
        try
        {
            string strQuery = "", pWhereClause = "";
            var parameters = new Dictionary<string, object>();

            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();


            if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
                pWhereClause = " AND TransactionDate Between @FromDate AND @ToDate ";

            if (pParamModel.Branch.Count() > 0)
                pWhereClause += " AND BranchID IN @BranchID ";

            if (pParamModel.Party.Count() > 0)
                pWhereClause += " AND PartyID IN @PartyID ";

            if (!string.IsNullOrWhiteSpace(pParamModel.pPartyType) && (pParamModel.pPartyType.Equals("C") || pParamModel.pPartyType.Equals("S")))
                pWhereClause += " AND PartyType = @PartyType ";
            else if (!string.IsNullOrWhiteSpace(pParamModel.pPartyType) && pParamModel.pPartyType.Equals("B"))
                pWhereClause += " AND PartyType IN ('C','S') ";

            if (!string.IsNullOrWhiteSpace(pParamModel.Nature) && !pParamModel.Nature.Equals("All"))
                pWhereClause += " AND Nature = @Nature ";

            if (pParamModel.pDocumentTypeList.Count() > 0)
                pWhereClause += " AND DocumentTypeID IN @DocumentTypeID ";

            strQuery = @$"SELECT TransactionID,TransactionDate,/*TranType,*/BankStatus,PartyCategoryCode,PartyCategoryName,/*PartyGroupCode,PartyGroupTitle,*/PartyCode,PartyName,
                    ReferenceNo,ReferenceDate,Remarks,PaymentModeCode,PaymentModeName,BankName,ProjectCode,ProjectName,CostCenterCode,CostCenterName,TaxCode,TaxName,
                    Amount,TaxableAmount1,TaxRate1,TaxAmount1 As Tax1, TaxableAmount2,TaxRate2, TaxAmount2 as Tax2, TaxableAmount3,TaxRate3,TaxAmount3 as Tax3,
                    /*Writeoff,*/NetAmount
                    FROM vw_SC_PartyPaymentReceipt
                    INNER JOIN CFG_tblCompany ON vw_SC_PartyPaymentReceipt.CompanyID= CFG_tblCompany.CompanyID 
                    WHERE vw_SC_PartyPaymentReceipt.CompanyID = @CompanyID {pWhereClause} ";

            parameters = new Dictionary<string, object>();

            if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
            {
                parameters.Add("@FromDate", pParamModel.BetweenFromDate);
                parameters.Add("@ToDate", pParamModel.BetweenToDate);
            }

            if (pParamModel.Party.Count() > 0)
                parameters.Add("@PartyID", pParamModel.Party);

            if (!string.IsNullOrWhiteSpace(pParamModel.pPartyType) && (pParamModel.pPartyType.Equals("C") || pParamModel.pPartyType.Equals("S")))
                parameters.Add("@PartyType", pParamModel.pPartyType);

            if (!string.IsNullOrWhiteSpace(pParamModel.Nature) && !pParamModel.Nature.Equals("All"))
                parameters.Add("@Nature", pParamModel.Nature);

            if (pParamModel.pDocumentTypeList.Count() > 0)
                parameters.Add("@DocumentTypeID", pParamModel.pDocumentTypeList);

            parameters.Add("@CompanyID", pParamModel.pCompanyID);

            dt_PaymentDetailReport = _con.Query<PaymentDetailReport>(strQuery, parameters).ToList();

            _con.Close();

        }
        catch (Exception)
        {
            _con.Close();
            dt_PaymentDetailReport = new List<PaymentDetailReport>();
        }

        return dt_PaymentDetailReport;
    }
    public List<PaymentSummaryReport> GetPaymentSummary(pParamModel pParamModel)
    {
        List<PaymentSummaryReport> dt_PaymentSummaryReport = new List<PaymentSummaryReport>();
        try
        {
            string strQuery = "", pWhereClause = "";
            var parameters = new Dictionary<string, object>();

            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();

            if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
                pWhereClause = " AND TransactionDate Between @FromDate AND @ToDate ";

            if (pParamModel.Branch.Count() > 0)
                pWhereClause += " AND BranchID IN @BranchID ";

            if (pParamModel.Party.Count() > 0)
                pWhereClause += " AND PartyID IN @PartyID ";

            if (!string.IsNullOrWhiteSpace(pParamModel.pPartyType) && (pParamModel.pPartyType.Equals("C") || pParamModel.pPartyType.Equals("S")))
                pWhereClause += " AND PartyType = @PartyType ";
            else if (!string.IsNullOrWhiteSpace(pParamModel.pPartyType) && pParamModel.pPartyType.Equals("B"))
                pWhereClause += " AND PartyType IN ('C','S') ";

            if (!string.IsNullOrWhiteSpace(pParamModel.Nature) && !pParamModel.Nature.Equals("All") && !pParamModel.Nature.Equals("-1"))
                pWhereClause += " AND Nature = @Nature ";

            if (pParamModel.pDocumentTypeList.Count() > 0)
                pWhereClause += " AND DocumentTypeID IN @DocumentTypeID ";

            strQuery = @$"SELECT TransactionID,TransactionDate,/*TranType,*/BankStatus,PartyCategoryCode,PartyCategoryName,/*PartyGroupCode,PartyGroupTitle,*/PartyCode,PartyName,
                    ReferenceNo,ReferenceDate,Remarks,PaymentModeCode,PaymentModeName,BankName,TotalAmount As Amount,TotalTaxAmount1 as Tax1, TotalTaxAmount2 as Tax2,
                    TotalTaxAmount3 as Tax3,/*TotalWriteoff As WriteOff,*/TotalNetAmount As NetAmount
                    FROM vw_SC_PartyPaymentReceipt
                    INNER JOIN CFG_tblCompany ON vw_SC_PartyPaymentReceipt.CompanyID= CFG_tblCompany.CompanyID
                    WHERE vw_SC_PartyPaymentReceipt.CompanyID = @CompanyID {pWhereClause} 
                    GROUP BY
                    TransactionID,TransactionDate,/*TranType,*/BankStatus,PartyCategoryCode,PartyCategoryName,/*PartyGroupCode,PartyGroupTitle,*/PartyCode,PartyName,
                    ReferenceNo,ReferenceDate,Remarks,PaymentModeCode,PaymentModeName,BankName,TotalAmount,TotalTaxAmount1, TotalTaxAmount2,
                    TotalTaxAmount3 ,/*TotalWriteoff,*/TotalNetAmount ";

            parameters = new Dictionary<string, object>();

            if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
            {
                parameters.Add("@FromDate", pParamModel.BetweenFromDate);
                parameters.Add("@ToDate", pParamModel.BetweenToDate);
            }

            if (pParamModel.Party.Count() > 0)
                parameters.Add("@PartyID", pParamModel.Party);

            if (!string.IsNullOrWhiteSpace(pParamModel.pPartyType) && (pParamModel.pPartyType.Equals("C") || pParamModel.pPartyType.Equals("S")))
                parameters.Add("@PartyType", pParamModel.pPartyType);

            if (!string.IsNullOrWhiteSpace(pParamModel.Nature) && !pParamModel.Nature.Equals("All"))
                parameters.Add("@Nature", pParamModel.Nature);

            if (pParamModel.pDocumentTypeList.Count() > 0)
                parameters.Add("@DocumentTypeID", pParamModel.pDocumentTypeList);


            parameters.Add("@CompanyID", pParamModel.pCompanyID);
            dt_PaymentSummaryReport = _con.Query<PaymentSummaryReport>(strQuery, parameters).ToList();
            _con.Close();

        }
        catch (Exception)
        {
            _con.Close();
            dt_PaymentSummaryReport = new List<PaymentSummaryReport>();
        }

        return dt_PaymentSummaryReport;
    }
    public List<DebitAndCreditNoteDetailReport> GetDebitAndCreditNoteDetail(pParamModel pParamModel)
    {
        List<DebitAndCreditNoteDetailReport> dt_DRCRNoteDetailReport = new List<DebitAndCreditNoteDetailReport>();
        try
        {
            string strQuery = "", pWhereClause = "";
            var parameters = new Dictionary<string, object>();

            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();

            if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
                pWhereClause = " AND TransactionDate Between @FromDate AND @ToDate ";

            if (pParamModel.Branch.Count() > 0)
                pWhereClause = " AND BranchID IN @BranchID ";

            if (pParamModel.Party.Count() > 0)
                pWhereClause = " AND PartyID IN @PartyID ";

            if (!string.IsNullOrWhiteSpace(pParamModel.pPartyType) && (pParamModel.pPartyType.Equals("C") || pParamModel.pPartyType.Equals("S")))
                pWhereClause += " AND PartyType = @PartyType ";
            else if (!string.IsNullOrWhiteSpace(pParamModel.pPartyType) && pParamModel.pPartyType.Equals("B"))
                pWhereClause += " AND PartyType IN ('C','S') ";

            if (!string.IsNullOrWhiteSpace(pParamModel.Nature) && !pParamModel.Nature.Equals("All"))
                pWhereClause += " AND Nature = @Nature ";

            if (!string.IsNullOrWhiteSpace(pParamModel.pDocumentType))
                pWhereClause += " AND DocumentTypeID = @DocumentTypeID ";

            strQuery = @$"SELECT TransactionID, ISNULL(CONVERT(VARCHAR, TransactionDate, 103), '') AS TransactionDate, PartyName, 
                     (CASE WHEN PartyType = 'C' THEN  'Customer' WHEN PartyType = 'S' THEN  'Supplier' ELSE 'Both' END) AS PartyType,
                     ReferenceNo,ISNULL(CONVERT(VARCHAR, ReferenceDate, 103), '') AS ReferenceDate,Remarks ,ProjectName,AccountName, CostCenterName,TaxName,
                     Amount,TaxableAmount1,TaxRate1,TaxAmount1 As Tax1, TaxableAmount2,TaxRate2, TaxAmount2 as Tax2, TaxableAmount3,TaxRate3,TaxAmount3 as Tax3, TaxableAmount4,TaxRate4,TaxAmount4 as Tax4,
                     TaxableAmount5,TaxRate5,TaxAmount5 as Tax5, NetAmount, DocumentType, '' AS Status
                     FROM vw_SC_Party_DRCR  
                     INNER JOIN CFG_tblCompany ON vw_SC_Party_DRCR.CompanyID= CFG_tblCompany.CompanyID 
                     WHERE vw_SC_Party_DRCR.CompanyID = @CompanyID {pWhereClause}";

            parameters = new Dictionary<string, object>();

            if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
            {
                parameters.Add("@FromDate", pParamModel.BetweenFromDate);
                parameters.Add("@ToDate", pParamModel.BetweenToDate);
            }

            if (pParamModel.Party.Count() > 0)
                parameters.Add("@PartyID", pParamModel.Party);

            if (!string.IsNullOrWhiteSpace(pParamModel.pPartyType) && (pParamModel.pPartyType.Equals("C") || pParamModel.pPartyType.Equals("S")))
                parameters.Add("@PartyType", pParamModel.pPartyType);

            if (!string.IsNullOrWhiteSpace(pParamModel.Nature) && !pParamModel.Nature.Equals("All"))
                parameters.Add("@Nature", pParamModel.Nature);

            if (!string.IsNullOrWhiteSpace(pParamModel.pDocumentType))
                parameters.Add("@DocumentTypeID", pParamModel.pDocumentType);

            parameters.Add("@CompanyID", pParamModel.pCompanyID);
            dt_DRCRNoteDetailReport = _con.Query<DebitAndCreditNoteDetailReport>(strQuery, parameters).ToList();

            _con.Close();

        }
        catch (Exception)
        {
            _con.Close();
            dt_DRCRNoteDetailReport = new List<DebitAndCreditNoteDetailReport>();
        }

        return dt_DRCRNoteDetailReport;
    }
    public List<DebitAndCreditNoteSummaryReport> GetDebitAndCreditNoteSummary(pParamModel pParamModel)
    {
        List<DebitAndCreditNoteSummaryReport> dt_DRCRNoteSummaryReport = new List<DebitAndCreditNoteSummaryReport>();
        try
        {
            string strQuery = "", pWhereClause = "";
            var parameters = new Dictionary<string, object>();

            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();

            if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
                pWhereClause = " AND TransactionDate Between @FromDate AND @ToDate ";

            if (pParamModel.Party.Count() > 0)
                pWhereClause = " AND BranchID IN @BranchID ";

            if (pParamModel.Party.Count() > 0)
                pWhereClause = " AND PartyID IN @PartyID ";

            if (!string.IsNullOrWhiteSpace(pParamModel.pPartyType) && (pParamModel.pPartyType.Equals("C") || pParamModel.pPartyType.Equals("S")))
                pWhereClause += " AND PartyType = @PartyType ";
            else if (!string.IsNullOrWhiteSpace(pParamModel.pPartyType) && pParamModel.pPartyType.Equals("B"))
                pWhereClause += " AND PartyType IN ('C','S') ";

            if (!string.IsNullOrWhiteSpace(pParamModel.Nature) && !pParamModel.Nature.Equals("All"))
                pWhereClause += " AND Nature = @Nature ";

            if (!string.IsNullOrWhiteSpace(pParamModel.pDocumentType))
                pWhereClause += " AND DocumentTypeID = @DocumentTypeID ";

            strQuery = @$"SELECT TransactionID,TransactionDate,DocumentType, PartyCategoryCode,PartyCategoryName,PartyCode,PartyName,
                     ReferenceNo,ReferenceDate,Remarks,TotalAmount As Amount,TotalTaxAmount1 as Tax1, TotalTaxAmount2 as Tax2,
                     TotalTaxAmount3 as Tax3,/*TotalWriteoff As WriteOff,*/TotalNetAmount As NetAmount, '' AS Status
                     FROM vw_SC_Party_DRCR 
                     INNER JOIN CFG_tblCompany ON vw_SC_Party_DRCR.CompanyID= CFG_tblCompany.CompanyID 
                     WHERE vw_SC_Party_DRCR.CompanyID = @CompanyID {pWhereClause} 
                     GROUP BY 
                     TransactionID,TransactionDate,DocumentType,PartyCategoryCode,PartyCategoryName,PartyCode,PartyName,
                     ReferenceNo,ReferenceDate,Remarks,TotalAmount,TotalTaxAmount1, TotalTaxAmount2,
                     TotalTaxAmount3,TotalNetAmount ";

            parameters = new Dictionary<string, object>();

            if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
            {
                parameters.Add("@FromDate", pParamModel.BetweenFromDate);
                parameters.Add("@ToDate", pParamModel.BetweenToDate);
            }

            if (pParamModel.Party.Count() > 0)
                parameters.Add("@PartyID", pParamModel.Party);

            if (!string.IsNullOrWhiteSpace(pParamModel.pPartyType) && (pParamModel.pPartyType.Equals("C") || pParamModel.pPartyType.Equals("S")))
                parameters.Add("@PartyType", pParamModel.pPartyType);

            if (!string.IsNullOrWhiteSpace(pParamModel.Nature) && !pParamModel.Nature.Equals("All"))
                parameters.Add("@Nature", pParamModel.Nature);

            if (!string.IsNullOrWhiteSpace(pParamModel.pDocumentType))
                parameters.Add("@DocumentTypeID", pParamModel.pDocumentType);

            parameters.Add("@CompanyID", pParamModel.pCompanyID);

            dt_DRCRNoteSummaryReport = _con.Query<DebitAndCreditNoteSummaryReport>(strQuery, parameters).ToList();

            _con.Close();

        }
        catch (Exception)
        {
            _con.Close();
            dt_DRCRNoteSummaryReport = new List<DebitAndCreditNoteSummaryReport>();
        }

        return dt_DRCRNoteSummaryReport;
    }
    public DataTable PartyAging(pParamModel pParamModel, int intFeatureID, int intCompanyID)
    {
        DataTable dt = new DataTable();
        try
        {
            string strFrDate;
            string strBusinessUnit = "", strNature = "", strParty = "", strSR = "";
            string strWhere = "", strSRSalesWhere = "", strSQL = "";

            DataTable dtReport = new DataTable();
            string strTempTableName = "#TMP" + DateTime.Now.ToString("ddMMyyHHmmss");

            strFrDate = pParamModel.pTxtDate; //clsSmartUtility.ConvertToServerFormat(pds.Tables[0].Rows[0][0], "MM/dd/yyyy").ToString(ServerDateFormat);
            strBusinessUnit = string.Join(",", pParamModel.Branch); //pds.Tables[0].Rows[0][3].ToString();
            strNature = string.Join(",", pParamModel.Nature); //pds.Tables[0].Rows[0][8].ToString();
            strParty = string.Join(",", pParamModel.Party); //pds.Tables[0].Rows[0][13].ToString();

            if (DateTime.TryParse(strFrDate, out DateTime dtFrDate))
                strFrDate = dtFrDate.ToString(ServerDateFormat);
            else
                strFrDate = "";

            var filters = new System.Text.StringBuilder();
            if (pParamModel.Branch.Count() > 0)
                strWhere = " AND BranchID IN @BranchID ";

            if (pParamModel.Party.Count() > 0)
                strWhere += " AND PartyID IN @PartyID ";

            strWhere += strNature == "R"
                ? " AND PartyID IN (SELECT PartyID FROM SC_tblParty WHERE PartyType IN ('C','B')) "
                : " AND PartyID IN (SELECT PartyID FROM SC_tblParty WHERE PartyType IN ('S','B')) ";

            string strType = strNature == "R" ? "Debit" : "Credit";
            string strAdvanceType = strNature == "R" ? "Credit" : "Debit";

            var parameters = new Dictionary<string, object>();
            if (intFeatureID == 67)
            {
                if (strNature.Trim().Equals("R"))
                {
                    if (!string.IsNullOrWhiteSpace(strSR))
                        strSRSalesWhere = " AND SAL_tblSaleInvoiceHead.SRID IN @SRID ";

                    strSQL = @$"SELECT PartyName,TransactionID,Date,Trantype,Type,Amount,Round((Amount-AdjustedAmount),2) As RemainingAmount, 
                          CaSE WHEN Age>Creditdays THEN Round((Amount-AdjustedAmount),2) Else 0 END OverDue,Age 
                          FROM (						    
                          SELECT TransactionID, TransactionDate As Date,'Debit' As TranType,'Customer Bills' As Type, PartyID, TotalGrossAmount as Amount, 
                          ISNULL((SELECT SUM(AdjustmentAmount) FROM SC_tblPartyAdjustment WHERE RefType='SI' AND RefID=SAL_tblSaleInvoiceHead.TranID),0) As AdjustedAmount, 
                          CompanyID,DATEDIFF(DAY,TransactionDate,GetDate()) As Age,0 As 'SEQ' FROM SAL_tblSaleInvoiceHead  
                          Where TransactionDate<= @TransactionDate AND CompanyID= @CompanyID {strWhere} {strSRSalesWhere} ";
                }
                else
                {
                    strSQL = @$"SELECT PartyName,TransactionID,Date,TranType,Type,Amount,Round((Amount-AdjustedAmount),2) As RemainingAmount,  
                          CASE WHEN Age>Creditdays THEN Round((Amount-AdjustedAmount),2) Else 0 END OverDue,Age  
                          FROM (						     
                          SELECT TransactionID, TransactionDate As Date,'Credit' As TranType,'Supplier Bills' As Type, PartyID, TotalGrossAmount as Amount,  
                          ISNULL((SELECT SUM(AdjustmentAmount) FROM SC_tblPartyAdjustment WHERE RefType='PI' AND RefID=PUR_tblPurchaseInvoiceHead.TranID),0) As AdjustedAmount,  
                          CompanyID,DATEDIFF(DAY,TransactionDate,GetDate()) As Age,0 As 'SEQ' FROM PUR_tblPurchaseInvoiceHead   
                          Where TransactionDate<= @TransactionDate AND CompanyID= @CompanyID  {strWhere} ";
                }

                strSQL += @$" UNION ALL  
                          SELECT TransactionID, TransactionDate As Date,'Debit' As TranType,'Debit Note' As Type, PartyID,TotalNetAmount as Amount,  
                          ISNULL((SELECT SUM(AdjustmentAmount) FROM SC_tblPartyAdjustment WHERE RefType='DN' AND TranID=SC_tblDrCrHead.TranID),0) As AdjustedAmount,  
                          CompanyID,DATEDIFF(DAY,TransactionDate,GetDate()) As Age,0 As 'SEQ' FROM SC_tblDrCrHead   
                          Where Nature= @Nature AND Type='D' AND TransactionDate<= @TransactionDate AND CompanyID = @CompanyID
                         {strWhere} 
                           Union ALL  
                          SELECT TransactionID, TransactionDate As Date,'Credit' As TranType,'Credit Note' As Type, PartyID,TotalNetAmount as Amount,  
                          ISNULL((SELECT SUM(AdjustmentAmount) FROM SC_tblPartyAdjustment WHERE RefType='CN' AND TranID=SC_tblDrCrHead.TranID),0) As AdjustedAmount, 
                          CompanyID,DATEDIFF(DAY,TransactionDate,GetDate()) As Age,0 As 'SEQ' FROM SC_tblDrCrHead   
                          Where Nature= @Nature AND Type='C' AND TransactionDate<= @TransactionDate AND CompanyID= @CompanyID
                         {strWhere}
                           ) as tmp  
                          INNER JOIN SC_tblParty ON tmp.PartyID=SC_tblParty.PartyID 
                          INNER JOIN GEN_tblPaymentTerm ON SC_tblParty.PaymentTermID = GEN_tblPaymentTerm.PaymentTermID
                          WHERE Round((Amount-AdjustedAmount),2)<>0  
                          AND TranType= @TranType ";

                parameters = new Dictionary<string, object>();

                if (pParamModel.Branch.Count() > 0)
                    parameters.Add("@BranchID", pParamModel.Branch);

                if (pParamModel.Party.Count() > 0)
                    parameters.Add("@PartyID", pParamModel.Party);

                if (!string.IsNullOrWhiteSpace(strSR))
                    parameters.Add("@SRID", strSR);

                if (!string.IsNullOrWhiteSpace(pParamModel.Nature))
                    parameters.Add("@Nature", pParamModel.Nature);

                parameters.Add("@TransactionDate", strFrDate);
                parameters.Add("@TranType", strType);
                parameters.Add("@CompanyID", intCompanyID);

                dtReport = LoadDataTableWithParams(strSQL, parameters);
            }
            else if (intFeatureID == 68)
            {
                if (strNature.Trim().Equals("R"))
                {
                    if (!string.IsNullOrWhiteSpace(strSR))
                        strSRSalesWhere = " AND SAL_tblSaleInvoiceHead.SRID IN @SRID ";

                    strSQL = @$"SELECT PartyName,TransactionID,Date,Trantype,Type,Amount,Round((Amount-AdjustedAmount),2) As RemainingAmount,  
                          CaSE WHEN Age>Creditdays THEN Round((Amount-AdjustedAmount),2) Else 0 END OverDue,Age,0 As Advance  
                          FROM (						     
                          SELECT TransactionID, TransactionDate As Date,'Debit' As TranType,'Customer Bills' As Type, PartyID,TotalGrossAmount as Amount,  
                          ISNULL((SELECT SUM(AdjustmentAmount) FROM SC_tblPartyAdjustment WHERE RefType='SI' AND RefID=SAL_tblSaleInvoiceHead.TranID),0) As AdjustedAmount,  
                          CompanyID,DATEDIFF(DAY,TransactionDate,GetDate()) As Age,0 As 'SEQ' FROM SAL_tblSaleInvoiceHead   
                          Where TransactionDate<= @TransactionDate AND CompanyID= @CompanyID  {strWhere} {strSRSalesWhere} ";
                }
                else
                {
                    strSQL = @$"SELECT PartyName,TransactionID,Date,TranType,Type,Amount,Round((Amount-AdjustedAmount),2) As RemainingAmount,  
                          CaSE WHEN Age>Creditdays THEN Round((Amount-AdjustedAmount),2) Else 0 END OverDue,Age  
                          FROM (						     
                          SELECT TransactionID, TransactionDate As Date,'Credit' As TranType,'Supplier Bills' As Type, PartyID, TotalGrossAmount as Amount,  
                          ISNULL((SELECT SUM(AdjustmentAmount) FROM SC_tblPartyAdjustment WHERE RefType='PI' AND RefID=PUR_tblPurchaseInvoiceHead.TranID),0) As AdjustedAmount,  
                          CompanyID,DATEDIFF(DAY,TransactionDate,GetDate()) As Age,0 As 'SEQ' FROM PUR_tblPurchaseInvoiceHead   
                          Where TransactionDate<= @TransactionDate AND CompanyID= @CompanyID  {strWhere} ";
                }

                strSQL += @$"UNION ALL  
                          SELECT TransactionID, TransactionDate As Date,'Debit' As TranType,'Debit Note' As Type, PartyID,TotalNetAmount as Amount,  
                          ISNULL((SELECT SUM(AdjustmentAmount) FROM SC_tblPartyAdjustment WHERE RefType='DN' AND TranID=SC_tblDrCrHead.TranID),0) As AdjustedAmount, 
                          CompanyID,DATEDIFF(DAY,TransactionDate,GetDate()) As Age,0 As 'SEQ' FROM SC_tblDrCrHead   
                          Where Nature= @Nature AND Type='D' AND TransactionDate<= @TransactionDate AND CompanyID= @CompanyID
                         {strWhere}
                           Union ALL  
                          SELECT TransactionID, TransactionDate As Date,'Credit' As TranType,'Credit Note' As Type, PartyID,TotalNetAmount as Amount,  
                          ISNULL((SELECT SUM(AdjustmentAmount) FROM SC_tblPartyAdjustment WHERE RefType='CN' AND TranID=SC_tblDrCrHead.TranID),0) As AdjustedAmount, 
                          CompanyID,DATEDIFF(DAY,TransactionDate,GetDate()) As Age,0 As 'SEQ' FROM SC_tblDrCrHead   
                          Where Nature= @Nature AND Type='C' AND TransactionDate<= @TransactionDate AND CompanyID= @CompanyID
                          {strWhere}
                           ) as tmp  
                          INNER JOIN SC_tblParty ON tmp.PartyID=SC_tblParty.PartyID  
                          INNER JOIN GEN_tblPaymentTerm ON SC_tblParty.PaymentTermID = GEN_tblPaymentTerm.PaymentTermID
                          WHERE Round((Amount-AdjustedAmount),2)<>0  
                          AND TranType= @TranType ";

                parameters = new Dictionary<string, object>();

                if (pParamModel.Branch.Count() > 0)
                    parameters.Add("@BranchID", pParamModel.Branch);

                if (pParamModel.Party.Count() > 0)
                    parameters.Add("@PartyID", pParamModel.Party);

                if (!string.IsNullOrWhiteSpace(strSR))
                    parameters.Add("@SRID", strSR);

                if (pParamModel.Nature.Count() > 0)
                    parameters.Add("@Nature", pParamModel.Nature);

                parameters.Add("@TransactionDate", strFrDate);
                parameters.Add("@TranType", strType);
                parameters.Add("@CompanyID", intCompanyID);

                dtReport = LoadDataTableWithParams(strSQL, parameters);
                using (Microsoft.Data.SqlClient.SqlConnection cn = new Microsoft.Data.SqlClient.SqlConnection(GetConnectionString()))
                using (Microsoft.Data.SqlClient.SqlCommand cmd = new Microsoft.Data.SqlClient.SqlCommand())
                {
                    cmd.Connection = cn;

                    ConvertDataTableToHashtable(dtReport, strTempTableName, cn);

                    strSQL = @$"SELECT PartyName,IsNULL([1-30],0) As Days_1_30,IsNULL([31-60],0) As Days_31_60,IsNULL([61-90],0) As Days_61_90,IsNULL([> 90],0) As Days_Over_90,  
                      (IsNULL([1-30],0)+IsNULL([31-60],0)+IsNULL([61-90],0)+IsNULL([> 90],0)) As Total, IsNULL([Advance],0) As [Advance]  
                      FROM (  
                      SELECT PartyName,RemainingAmount As Amount,'1-30' as Slabs FROM {strTempTableName}  
                       WHERE Age <=30 AND TranType= @TranType
                      Union ALL  
                      SELECT PartyName,RemainingAmount As Amount,'31-60' as Slabs FROM {strTempTableName} 
                       WHERE Age BETWEEN 31 AND 60 AND TranType= @TranType 
                      Union ALL  
                      SELECT PartyName,RemainingAmount As Amount,'61-90' as Slabs FROM {strTempTableName} 
                       WHERE Age BETWEEN 61 AND 90 AND TranType= @TranType  
                      Union ALL  
                      SELECT PartyName,RemainingAmount As Amount,'> 90' as Slabs FROM {strTempTableName} 
                       WHERE Age >90 AND TranType= @TranType 
                      Union ALL  
                      SELECT PartyName,RemainingAmount As Amount,'Advance' as Slabs FROM {strTempTableName} 
                       WHERE TranType= @AdvanceType  
                      ) As Temp PIVOT(SUM(Amount) FOR Slabs IN ([1-30],[31-60],[61-90],[> 90],[Advance])) As p ";

                    parameters = new Dictionary<string, object>();

                    if (!string.IsNullOrWhiteSpace(strType))
                        parameters.Add("@TranType", strType);

                    if (!string.IsNullOrWhiteSpace(strType))
                        parameters.Add("@AdvanceType", strAdvanceType);

                    foreach (var param in parameters)
                        cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);

                    dtReport = GetDataFromHashTable(strSQL, strTempTableName, cmd);
                }
            }



            // ====== Report Options  ========
            if (dtReport.Rows.Count > 0)
                dt = dtReport;

        }
        catch (Exception ex)
        {
            // Log the exception if needed
            // For now, optionally add the exception info to the DataSet for debugging
            DataTable errorTable = new DataTable("Error");
            errorTable.Columns.Add("Message", typeof(string));
            errorTable.Rows.Add(ex.Message);
            dt = errorTable;
        }

        return dt;
    }

    public DataSet GetReceiptAndPaymentDocumentReport(pParamModel pParamModel)
    {
        DataSet dsReport = new DataSet();
        List<PartyReceiptAndPaymentDocumentReport> partyReceiptAndPaymentReportList = new List<PartyReceiptAndPaymentDocumentReport>();
        List<PartyAdjustmentReport> partyAdjustmentReportList = new List<PartyAdjustmentReport>();
        try
        {
            string strQuery = "", strDetailQuery = "", pWhereClause = "", pWhereClause2 = "";
            var parameters = new Dictionary<string, object>();

            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();

            if (!pParamModel.BetweenFromDate.Equals("1900-01-01") && DateTime.TryParse(pParamModel.BetweenFromDate, out DateTime dtFrDate))
                pParamModel.BetweenFromDate = dtFrDate.ToString(ServerDateFormat);
            else
                pParamModel.BetweenFromDate = "";

            if (!pParamModel.BetweenToDate.Equals("1900-01-01") && DateTime.TryParse(pParamModel.BetweenToDate, out DateTime dtToDate))
                pParamModel.BetweenToDate = dtToDate.ToString(ServerDateFormat);
            else
                pParamModel.BetweenToDate = "";

            if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
                pWhereClause = " AND TransactionDate Between @FromDate AND @ToDate ";

            if (pParamModel.pTransactioNo != null && pParamModel.pTransactioNo.Count() > 0)
                pWhereClause += " AND TranID IN @TranID ";

            strQuery = @$"SELECT TranID, TransactionID,TransactionDate,PartyCode,PartyName,CurrencySymbol,TotalNetAmount, BankID, ReferenceNo, ReferenceDate, Remarks, Nature, ISNULL(BankName, '') AS BankName,
                        PaymentModeName
                        FROM vw_SC_PartyPaymentReceipt
                        INNER JOIN CFG_tblCompany ON vw_SC_PartyPaymentReceipt.CompanyID= CFG_tblCompany.CompanyID
                        WHERE vw_SC_PartyPaymentReceipt.CompanyID = @CompanyID {pWhereClause}";

            if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
            {
                parameters.Add("@FromDate", pParamModel.BetweenFromDate);
                parameters.Add("@ToDate", pParamModel.BetweenToDate);
            }

            if (pParamModel.pTransactioNo != null && pParamModel.pTransactioNo.Count() > 0)
                parameters.Add("@TranID", pParamModel.pTransactioNo);

            parameters.Add("@CompanyID", pParamModel.pCompanyID);

            partyReceiptAndPaymentReportList = _con.Query<PartyReceiptAndPaymentDocumentReport>(strQuery, parameters).ToList();

            // Load first table
            DataTable dtHeader = new DataTable();
            if (partyReceiptAndPaymentReportList.Count() > 0)
                dtHeader = ToDataTable(partyReceiptAndPaymentReportList);

            dtHeader.TableName = "Table";
            dsReport.Tables.Add(dtHeader);

            var parameters2 = new Dictionary<string, object>();
            if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
                pWhereClause2 = " WHERE INV.TransactionDate Between @FromDate AND @ToDate ";

            if (pParamModel.pTransactioNo != null && pParamModel.pTransactioNo.Count() > 0)
                pWhereClause2 += " AND PA.TranID IN @TranID ";

            // Detail query
            strDetailQuery = @$"SELECT PA.TranID, INV.TransactionID AS RefTransactionID, INV.TransactionDate AS RefTransactionDate, ISNULL(INV.TotalGrossAmount, 0) AS RefAmount, 
                        ISNULL(PA.AdjustmentAmount, 0) AS AdjustedAmount, RefType
                        FROM SC_tblPartyAdjustment PA
                        INNER JOIN vw_SC_CustomerBills INV ON PA.RefID = INV.TranID
                        AND PA.RefType ='SI' {pWhereClause2}

                        Union 

                        SELECT PA.TranID, INV.TransactionID AS RefTransactionID, INV.TransactionDate AS RefTransactionDate, ISNULL(INV.TotalGrossAmount, 0) AS RefAmount, 
                        ISNULL(PA.AdjustmentAmount, 0) AS AdjustedAmount, RefType
                        FROM SC_tblPartyAdjustment PA
                        INNER JOIN PUR_tblPurchaseInvoiceHead INV ON PA.RefID = INV.TranID
                        AND PA.RefType ='PI' {pWhereClause2}

                        Union 

                        SELECT PA.TranID, INV.TransactionID AS RefTransactionID, INV.TransactionDate AS RefTransactionDate, ISNULL(INV.TotalNetAmount, 0) AS RefAmount, 
                        ISNULL(PA.AdjustmentAmount, 0) AS AdjustedAmount, RefType
                        FROM SC_tblPartyAdjustment PA
                        INNER JOIN SC_tblDrCrHead INV ON PA.RefID = INV.TranID
                        AND PA.RefType ='DN' {pWhereClause2}

                        Union 

                        SELECT PA.TranID, INV.TransactionID AS RefTransactionID, INV.TransactionDate AS RefTransactionDate, ISNULL(INV.TotalNetAmount, 0) AS RefAmount, 
                        ISNULL(PA.AdjustmentAmount, 0) AS AdjustedAmount, RefType
                        FROM SC_tblPartyAdjustment PA
                        INNER JOIN SC_tblDrCrHead INV ON PA.RefID = INV.TranID
                        AND PA.RefType ='CN' {pWhereClause2} ";


            if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
            {
                parameters2.Add("@FromDate", pParamModel.BetweenFromDate);
                parameters2.Add("@ToDate", pParamModel.BetweenToDate);
            }

            if (pParamModel.pTransactioNo != null && pParamModel.pTransactioNo.Count() > 0)
                parameters2.Add("@TranID", pParamModel.pTransactioNo);

            // Load second table
            partyAdjustmentReportList = _con.Query<PartyAdjustmentReport>(strDetailQuery, parameters2).ToList();
            _con.Close();

            // Load first table
            DataTable dtDetail = new DataTable();
            //if (partyAdjustmentReportList.Count() > 0)
                dtDetail = ToDataTable(partyAdjustmentReportList);

            dtDetail.TableName = "Adjustment";
            dsReport.Tables.Add(dtDetail);
        }
        catch (Exception)
        {
            _con.Close();
            dsReport = new DataSet(); // return empty dataset on error
        }

        return dsReport;
    }

    public List<DebitAndCreditNoteDocumentReport> GetDebitCreditNoteDocumentReport(pParamModel pParamModel)
    {
        List<DebitAndCreditNoteDocumentReport> dt_DrCrNoteDocumentREport = new List<DebitAndCreditNoteDocumentReport>();
        try
        {
            string strQuery = "", pWhereClause = "";
            var parameters = new Dictionary<string, object>();

            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();

            if (!pParamModel.BetweenFromDate.Equals("1900-01-01") && DateTime.TryParse(pParamModel.BetweenFromDate, out DateTime dtFrDate))
                pParamModel.BetweenFromDate = dtFrDate.ToString(ServerDateFormat);
            else
                pParamModel.BetweenFromDate = "";

            if (!pParamModel.BetweenToDate.Equals("1900-01-01") && DateTime.TryParse(pParamModel.BetweenToDate, out DateTime dtToDate))
                pParamModel.BetweenToDate = dtToDate.ToString(ServerDateFormat);
            else
                pParamModel.BetweenToDate = "";

            if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
                pWhereClause = " AND TransactionDate Between @FromDate AND @ToDate ";

            if (pParamModel.pTransactioNo.Count() > 0)
                pWhereClause += " AND TransactionID IN @TransactionID ";

            strQuery = @$"SELECT TransactionID,TransactionDate,BranchName, ReferenceNo, ReferenceDate, PartyName, DocumentType, Remarks, Nature,AccountCode,
                        AccountName, NetAmount, TotalNetAmount
                        FROM vw_SC_Party_DRCR
                        INNER JOIN CFG_tblCompany ON vw_SC_Party_DRCR.CompanyID= CFG_tblCompany.CompanyID 
                        WHERE vw_SC_Party_DRCR.CompanyID = @CompanyID {pWhereClause}";

            if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
            {
                parameters.Add("@FromDate", pParamModel.BetweenFromDate);
                parameters.Add("@ToDate", pParamModel.BetweenToDate);
            }

            if (pParamModel.pTransactioNo.Count() > 0)
                parameters.Add("@TransactionID", pParamModel.pTransactioNo);

            parameters.Add("@CompanyID", pParamModel.pCompanyID);

            dt_DrCrNoteDocumentREport = _con.Query<DebitAndCreditNoteDocumentReport>(strQuery, parameters).ToList();

            _con.Close();

        }
        catch (Exception)
        {
            _con.Close();
            dt_DrCrNoteDocumentREport = new List<DebitAndCreditNoteDocumentReport>();
        }

        return dt_DrCrNoteDocumentREport;
    }

    #endregion

    private long GetIdSafe(DataTable table, DataRow row, string columnName, int lineNumber, List<string> errorList)
    {
        try
        {
            string code = row[columnName]?.ToString()?.Trim();
            int columnNumber = table.Columns.IndexOf(columnName) + 1; // +1 for 1-based index

            if (string.IsNullOrEmpty(code) || code == "0")
                return 0;

            if (columnName.Contains("Account"))
            {
                var account = _chartOfAccountRepo.GetAccountByCode(code).Result;

                if (account == null)
                    throw new Exception("Account not found");

                return account.AccountID;
            }
            else if (columnName.Contains("PaymentMode"))
            {
                long account = _paymentMode.GetPaymentModeByName(code);

                if (account == 0)
                    throw new Exception("Payment Mode not found");

                return account;
            }
            else if (columnName.Contains("PaymentTerm"))
            {
                long account = _paymentTerm.GetPaymentTermByName(code);

                if (account == 0)
                    throw new Exception("Payment Term not found");

                return account;
            }
            else
            {
                long taxId = _taxRepo.getTaxByName(row["Tax"]?.ToString()?.Trim(),"SI");
                if (taxId == 0)
                    throw new Exception("Tax not found");

                return taxId;
            }
        }
        catch (Exception ex)
        {
            string rawValue = row[columnName]?.ToString() ?? "NULL";
            int columnNumber = table.Columns.IndexOf(columnName) + 1;

            string errorMsg = $"[Row {lineNumber}, Col {columnNumber}] Column: '{columnName}', Value: '{rawValue}' → {ex.Message}";

            errorList.Add(errorMsg);
            Console.WriteLine(errorMsg);

            return 0;
        }
    }


    public async Task<ApiResponse> UploadPartyData(DataTable dataTable, int companyId, int userid)
    {
        ApiResponse response = new ApiResponse();

        try
        {
            var validationResults = new List<string>();
            bool isValid = false;

            // 1. Get required columns from DTO
            var requiredColumns = typeof(PartyDTO)
             .GetProperties(BindingFlags.Public | BindingFlags.Instance)
             .Where(p => p.GetCustomAttribute<RequiredAttribute>() != null)
             .Select(p => p.Name)
             .ToList();

            var fileColumns = dataTable.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToList();

            var missingCols = requiredColumns.Except(fileColumns, StringComparer.OrdinalIgnoreCase).ToList();

            if (missingCols.Any())
            {
                response.StatusCode = 400;
                response.MessageStatus = "Error";
                response.Message = $"Missing required columns: {string.Join(", ", missingCols)}";
                response.Data = missingCols;
                return response;
            }
            // 2. Check for empty values in required columns
            var rowsWithMissingValues = new List<string>();

            for (int i = 0; i < dataTable.Rows.Count; i++)
            {
                foreach (var col in requiredColumns)
                {
                    var actualCol = fileColumns.FirstOrDefault(f => string.Equals(f, col, StringComparison.OrdinalIgnoreCase));
                    if (actualCol != null)
                    {
                        var value = dataTable.Rows[i][actualCol]?.ToString();
                        if (string.IsNullOrWhiteSpace(value))
                        {
                            rowsWithMissingValues.Add($"Row {i + 1}, Column '{actualCol}' is empty");
                        }
                    }
                }
            }

            if (rowsWithMissingValues.Any())
            {
                response.StatusCode = 400;
                response.MessageStatus = "Error";
                response.Message = "Required fields can not contain empty values.";
                response.Data = rowsWithMissingValues;
                return response;
            }
            //Check Duplicate PartyName with PartyType
            var duplicatePartyNames = new List<string>();

            foreach (DataRow row in dataTable.Rows)
            {
                var name = row["PartyName"]?.ToString()?.Trim();
                var strn = row["STRN"]?.ToString()?.Trim();
                var ntn = row["NTN"]?.ToString()?.Trim();
                var nic = row["NIC"]?.ToString()?.Trim();

                using (IDbConnection db = new SqlConnection(GetConnectionString()))
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@CompanyID", companyId);
                    parameters.Add("@PartyName", string.IsNullOrWhiteSpace(name) ? DBNull.Value : name, DbType.String);
                    if (!string.IsNullOrEmpty(strn))
                    {
                        parameters.Add("@strn", string.IsNullOrWhiteSpace(strn) ? DBNull.Value : strn, DbType.String);
                    }
                    if (!string.IsNullOrEmpty(ntn))
                    {
                        parameters.Add("@ntn", string.IsNullOrWhiteSpace(ntn) ? DBNull.Value : ntn, DbType.String);
                    }
                    if (!string.IsNullOrEmpty(nic))
                    {
                        parameters.Add("@nic", string.IsNullOrWhiteSpace(nic) ? DBNull.Value : nic, DbType.String);
                    }

                    parameters.Add("ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

                    db.Execute("sp_CheckPartyDuplicate", parameters, commandType: CommandType.StoredProcedure);

                    int result = parameters.Get<int>("ReturnValue");

                    if (result == 1)
                    {
                        duplicatePartyNames.Add(name); // Track duplicate PartyNames
                    }
                }
            }

            if (duplicatePartyNames.Any())
            {
                response.StatusCode = 400;
                response.MessageStatus = "Error";
                response.Message = $"Duplicate PartyName, STRN, NTN, NIC combination(s) already exist for: {string.Join(", ", duplicatePartyNames.Distinct())}";
                response.Data = duplicatePartyNames.Distinct().ToList();
                return response;
            }
            var accoutnNumberCheck = new List<string>();
            int lineNumber = 0;


            //Check Account exists
            foreach (DataRow row in dataTable.Rows)
            {
                lineNumber++;
                var receivableAccountCode = row["ReceivableAccount"]?.ToString()?.Trim();
                var AdvReceivableAccountCode = row["AdvReceivableAccount"]?.ToString()?.Trim();
                var PayableAccountCode = row["PayableAccount"]?.ToString()?.Trim();
                var AdvPayableAccountCode = row["AdvPayableAccount"]?.ToString()?.Trim();
                var RegAdvTaxAccountCode = row["RegAdvTaxAccount"]?.ToString()?.Trim();
                var UnRegAdvTaxAccountCode = row["UnRegAdvTaxAccount"]?.ToString()?.Trim();
                long paymentTermID;
                long paymentModeID;
                long TaxID;
                try
                {

                    long receivableAccountId = GetIdSafe(dataTable, row, "ReceivableAccount", lineNumber, accoutnNumberCheck);

                    long AdvReceivableAccountId = GetIdSafe(dataTable, row, "AdvReceivableAccount", lineNumber, accoutnNumberCheck);

                    long PayableAccountId = GetIdSafe(dataTable, row, "PayableAccount", lineNumber, accoutnNumberCheck);

                    long AdvPayableAccountId = GetIdSafe(dataTable, row, "AdvPayableAccount", lineNumber, accoutnNumberCheck);

                    long RegAdvTaxAccountId = GetIdSafe(dataTable, row, "RegAdvTaxAccount", lineNumber, accoutnNumberCheck);

                    long UnRegAdvTaxAccountId = GetIdSafe(dataTable, row, "UnRegAdvTaxAccount", lineNumber, accoutnNumberCheck);

                    paymentTermID = GetIdSafe(dataTable, row, "PaymentTerm", lineNumber, accoutnNumberCheck);

                    paymentModeID = GetIdSafe(dataTable, row, "PaymentMode", lineNumber, accoutnNumberCheck);

                    TaxID = GetIdSafe(dataTable, row, "Tax", lineNumber, accoutnNumberCheck);

                    // Use accountId as needed
                }
                catch (Exception ex)
                {
                    accoutnNumberCheck.Add(ex.Message);
                    Console.WriteLine($"Error at line {lineNumber}: {ex.Message}");
                }
            }
            if (accoutnNumberCheck.Any())
            {
                response.StatusCode = 400;
                response.MessageStatus = "Error";
                response.Message = $"Data not exist for: {string.Join(", ", accoutnNumberCheck.Distinct())}";
                response.Data = accoutnNumberCheck.Distinct().ToList();
                return response;
            }

            //Insert in table
            foreach (DataRow row in dataTable.Rows)
            {
                string rawPartyType = row["PartyType"]?.ToString()?.Trim();
                string partyStatus = row["PartyStatus"]?.ToString()?.Trim();
                bool isRegistered = (
                    row["IsRegistered"]?.ToString()?.Trim().ToLower() == "true" ||
                    row["IsRegistered"]?.ToString()?.Trim().ToLower() == "yes"
                ) ? true : false;
                bool isFiler = (
                    row["Filer"]?.ToString()?.Trim().ToLower() == "true" ||
                    row["Filer"]?.ToString()?.Trim().ToLower() == "yes"
                ) ? true : false;
                bool active = (
                    row["active"]?.ToString()?.Trim().ToLower() == "true" ||
                    row["active"]?.ToString()?.Trim().ToLower() == "yes"
                ) ? true : false;

                var receivableAccountCode = row["ReceivableAccount"]?.ToString()?.Trim();
                var AdvReceivableAccountCode = row["AdvReceivableAccount"]?.ToString()?.Trim();
                var PayableAccountCode = row["PayableAccount"]?.ToString()?.Trim();
                var AdvPayableAccountCode = row["AdvPayableAccount"]?.ToString()?.Trim();
                var RegAdvTaxAccountCode = row["RegAdvTaxAccount"]?.ToString()?.Trim();
                var UnRegAdvTaxAccountCode = row["UnRegAdvTaxAccount"]?.ToString()?.Trim();
                int tranId = GetMaxID(TableNames.tblParty.TableName, TableNames.tblParty.PrimaryKey);

                var dto = new SC_tblParty
                {

                    PartyID = tranId,
                    PartyCode = GenerateTransactionID(Convert.ToInt64(FeatureTable.Party), companyId, DateTime.Now, tranId, 0),

                    PartyType = rawPartyType?.ToLower() switch
                    {
                        "customer" => "C",
                        "supplier" => "S",
                        null or "" or "both" => "B",
                        _ => rawPartyType
                    },

                    PartyName = row["PartyName"]?.ToString()?.Trim(),
                    PartyCategoryID = _partyCatRepo.GetPartyCategoryByName(row["PartyCategory"]?.ToString()?.Trim()).Result.PartyCategoryID,

                    Telephone = row["Telephone"]?.ToString()?.Trim(),
                    Email = row["Email"]?.ToString()?.Trim(),

                    Address = row["Address"]?.ToString()?.Trim(),
                    BillingAddress = row["BillingAddress"]?.ToString()?.Trim(),

                    PartyStatus = partyStatus?.ToLower() switch
                    {
                        "client" => "CL",
                        "prospect" => "PP",
                        "Customer" => "CU",
                        _ => partyStatus
                    },

                    PaymentTermID = _paymentTerm.GetPaymentTermByName(row["PaymentTerm"]?.ToString()?.Trim()),

                    PaymentModeID = _paymentMode.GetPaymentModeByName(row["PaymentMode"]?.ToString()?.Trim()),

                    BankAccountCode = row["BankAccountCode"]?.ToString()?.Trim(),

                    BranchCode = row["BranchCode"]?.ToString()?.Trim(),

                    BranchName = row["BranchName"]?.ToString()?.Trim(),

                    IsRegistered = isRegistered,

                    STRN = row["STRN"]?.ToString()?.Trim(),

                    Filer = isFiler,

                    NIC = row["NIC"]?.ToString()?.Trim(),

                    NTN = row["NTN"]?.ToString()?.Trim(),

                    TaxID = _taxRepo.getTaxByName(row["Tax"]?.ToString()?.Trim(),"SI"),

                    RegAdvTaxRate = row["RegAdvTaxRate"] != DBNull.Value ? Convert.ToDouble(row["RegAdvTaxRate"]) : 0.0,

                    UnRegAdvTaxRate = row["UnRegAdvTaxRate"] != DBNull.Value ? Convert.ToDouble(row["RegAdvTaxRate"]) : 0.0,

                    ReceivableAccountID = GetIdSafe(dataTable, row, "ReceivableAccount", lineNumber, accoutnNumberCheck),

                    AdvReceivableAccountID = GetIdSafe(dataTable, row, "AdvReceivableAccount", lineNumber, accoutnNumberCheck),

                    PayableAccountID = GetIdSafe(dataTable, row, "PayableAccount", lineNumber, accoutnNumberCheck),

                    AdvPayableAccountID = GetIdSafe(dataTable, row, "AdvPayableAccount", lineNumber, accoutnNumberCheck),

                    RegAdvTaxAccountID = GetIdSafe(dataTable, row, "RegAdvTaxAccount", lineNumber, accoutnNumberCheck),

                    UnRegAdvTaxAccountID = GetIdSafe(dataTable, row, "UnRegAdvTaxAccount", lineNumber, accoutnNumberCheck),

                    OldCode = row["OldCode"]?.ToString()?.Trim(),

                    Active = active,
                    CompanyID = companyId,
                    CreatedUserID = userid
                };

                int result = await CreateParty(dto);

            }

            if (validationResults.Count > 0)
            {
                response.MessageStatus = "Error";
                response.StatusCode = 400;
                response.Data = null;
                response.Message = string.Join(", ", validationResults);
                objgeneral.InsertSystemLogs(null, null, validationResults, Convert.ToInt64(FeatureTable.ChartOfAccount), Convert.ToInt64(Activity.Import),
                    userid, 0, "", "User import Party", "EX", companyId);

                return response;
            }
            else
            {
                response.MessageStatus = "Success";
                response.StatusCode = 200;
                response.Data = "Party successfully imported.";
                response.Message = "Party Data successfully imported.";
                return response;

            }
        }
        catch (Exception ex)
        {
            response.MessageStatus = "Error";
            response.StatusCode = 500;
            response.Data = null;
            response.Message = ex.Message;
            return response;
        }
    }


    public DashboardTilesAndChartData GetDashboardTotalSaleInvoice(pParamModel pParamModel)
    {
        DashboardTilesAndChartData dt = new DashboardTilesAndChartData();
        try
        {
            string strSQL = "", pWhereClause = "";
            var parameters = new Dictionary<string, object>();

            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();

            if (!pParamModel.BetweenFromDate.Equals("1900-01-01") && DateTime.TryParse(pParamModel.BetweenFromDate, out DateTime dtFrDate))
                pParamModel.BetweenFromDate = dtFrDate.ToString(ServerDateFormat);
            else
                pParamModel.BetweenFromDate = "";

            if (!pParamModel.BetweenToDate.Equals("1900-01-01") && DateTime.TryParse(pParamModel.BetweenToDate, out DateTime dtToDate))
                pParamModel.BetweenToDate = dtToDate.ToString(ServerDateFormat);
            else
                pParamModel.BetweenToDate = "";

            if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
                pWhereClause = " AND TransactionDate Between @FromDate AND @ToDate ";

            if (pParamModel.Branch.Count() > 0)
                pWhereClause += " AND BranchID IN @BranchID ";

            strSQL = $@"Select 'Invoice' AS Title, ISNULL(SUM(TotalGrossAmount), 0) AS [Value] from SAL_tblSaleInvoiceHead WITH (NOLOCK) WHERE CompanyID = @CompanyID {pWhereClause}";

            if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
            {
                parameters.Add("@FromDate", pParamModel.BetweenFromDate);
                parameters.Add("@ToDate", pParamModel.BetweenToDate);
            }

            if (pParamModel.Branch.Count() > 0)
                parameters.Add("@BranchID", pParamModel.Branch);

            parameters.Add("@CompanyID", pParamModel.pCompanyID);

            dt = (DashboardTilesAndChartData)_con.Query<DashboardTilesAndChartData>(strSQL, parameters).FirstOrDefault();

            _con.Close();

        }
        catch (Exception)
        {
            _con.Close();
            dt = new DashboardTilesAndChartData();
        }

        return dt;
    }

    public DashboardTilesAndChartData GetDashboardTotalOutstanding(pParamModel pParamModel)
    {
        DashboardTilesAndChartData dt = new DashboardTilesAndChartData();
        try
        {
            string strSQL = "", pWhereClause = "";
            var parameters = new Dictionary<string, object>();

            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();
            if (!pParamModel.BetweenToDate.Equals("1900-01-01") && DateTime.TryParse(pParamModel.BetweenToDate, out DateTime dtToDate))
                pParamModel.BetweenToDate = dtToDate.ToString(ServerDateFormat);
            else
                pParamModel.BetweenToDate = "";

            if (pParamModel.Branch.Count() > 0)
                pWhereClause += " AND BranchID IN @BranchID ";

            strSQL = $@"SELECT 'Outstanding' AS Title, SUM(Round((Amount-AdjustedAmount),2)) As [Value]
                          FROM (						    
                          SELECT TransactionID, TransactionDate As Date,'Debit' As TranType,'Customer Bills' As Type, PartyID, TotalGrossAmount as Amount, 
                          ISNULL((SELECT SUM(AdjustmentAmount) FROM SC_tblPartyAdjustment WHERE RefType='SI' AND RefID=SAL_tblSaleInvoiceHead.TranID),0) As AdjustedAmount, 
                          CompanyID,DATEDIFF(DAY,TransactionDate,GetDate()) As Age,0 As 'SEQ' FROM SAL_tblSaleInvoiceHead  
                          Where TransactionDate<= @TransactionDate AND CompanyID= @CompanyID 
                          AND PartyID IN (SELECT PartyID FROM SC_tblParty WHERE PartyType IN ('C','B')) {pWhereClause} ";

            strSQL += @$" UNION ALL  
                          SELECT TransactionID, TransactionDate As Date,'Debit' As TranType,'Debit Note' As Type, PartyID,TotalNetAmount as Amount,  
                          ISNULL((SELECT SUM(AdjustmentAmount) FROM SC_tblPartyAdjustment WHERE RefType='DN' AND TranID=SC_tblDrCrHead.TranID),0) As AdjustedAmount,  
                          CompanyID,DATEDIFF(DAY,TransactionDate,GetDate()) As Age,0 As 'SEQ' FROM SC_tblDrCrHead   
                          Where Nature= 'R' AND Type='D' AND TransactionDate<= @TransactionDate AND CompanyID = @CompanyID
                          AND PartyID IN (SELECT PartyID FROM SC_tblParty WHERE PartyType IN ('C','B')) {pWhereClause} 
                           ) as tmp  
                          INNER JOIN SC_tblParty ON tmp.PartyID=SC_tblParty.PartyID 
                          INNER JOIN GEN_tblPaymentTerm ON SC_tblParty.PaymentTermID = GEN_tblPaymentTerm.PaymentTermID
                          WHERE Round((Amount-AdjustedAmount),2)<>0  
                          AND TranType= 'Debit' ";

            if (pParamModel.Branch.Count() > 0)
                parameters.Add("@BranchID", pParamModel.Branch);

            parameters.Add("@TransactionDate", pParamModel.BetweenToDate);
            parameters.Add("@CompanyID", pParamModel.pCompanyID);

            dt = (DashboardTilesAndChartData)_con.Query<DashboardTilesAndChartData>(strSQL, parameters).FirstOrDefault();

            _con.Close();

        }
        catch (Exception)
        {
            _con.Close();
            dt = new DashboardTilesAndChartData();
        }

        return dt;
    }

    public DashboardTilesAndChartData GetDashboardTotalOverDue(pParamModel pParamModel)
    {
        DashboardTilesAndChartData dt = new DashboardTilesAndChartData();
        try
        {
            string strSQL = "", pWhereClause = "";
            var parameters = new Dictionary<string, object>();

            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();

            if (!pParamModel.BetweenToDate.Equals("1900-01-01") && DateTime.TryParse(pParamModel.BetweenToDate, out DateTime dtToDate))
                pParamModel.BetweenToDate = dtToDate.ToString(ServerDateFormat);
            else
                pParamModel.BetweenToDate = "";

            if (pParamModel.Branch.Count() > 0)
                pWhereClause += " AND BranchID IN @BranchID ";

            strSQL = $@"SELECT 'OverDue' AS Title, SUM(CASE WHEN Age>Creditdays THEN Round((Amount-AdjustedAmount),2) Else 0 END) As [Value]
                          FROM (						    
                          SELECT TransactionID, TransactionDate As Date,'Debit' As TranType,'Customer Bills' As Type, PartyID, TotalGrossAmount as Amount, 
                          ISNULL((SELECT SUM(AdjustmentAmount) FROM SC_tblPartyAdjustment WHERE RefType='SI' AND RefID=SAL_tblSaleInvoiceHead.TranID),0) As AdjustedAmount, 
                          CompanyID,DATEDIFF(DAY,DueDate,GetDate()) As Age,0 As 'SEQ' FROM SAL_tblSaleInvoiceHead  
                          Where TransactionDate<= @TransactionDate AND CompanyID= @CompanyID 
                          AND PartyID IN (SELECT PartyID FROM SC_tblParty WHERE PartyType IN ('C','B')) {pWhereClause} ";

            strSQL += @$" UNION ALL  
                          SELECT TransactionID, TransactionDate As Date,'Debit' As TranType,'Debit Note' As Type, PartyID,TotalNetAmount as Amount,  
                          ISNULL((SELECT SUM(AdjustmentAmount) FROM SC_tblPartyAdjustment WHERE RefType='DN' AND TranID=SC_tblDrCrHead.TranID),0) As AdjustedAmount,  
                          CompanyID,DATEDIFF(DAY,TransactionDate,GetDate()) As Age,0 As 'SEQ' FROM SC_tblDrCrHead   
                          Where Nature= 'R' AND Type='D' AND TransactionDate<= @TransactionDate AND CompanyID = @CompanyID
                          AND PartyID IN (SELECT PartyID FROM SC_tblParty WHERE PartyType IN ('C','B')) {pWhereClause} 
                           ) as tmp  
                          INNER JOIN SC_tblParty ON tmp.PartyID=SC_tblParty.PartyID 
                          INNER JOIN GEN_tblPaymentTerm ON SC_tblParty.PaymentTermID = GEN_tblPaymentTerm.PaymentTermID
                          WHERE Round((Amount-AdjustedAmount),2)<>0  
                          AND TranType= 'Debit' ";

            if (pParamModel.Branch.Count() > 0)
                parameters.Add("@BranchID", pParamModel.Branch);

            parameters.Add("@TransactionDate", pParamModel.BetweenToDate);
            parameters.Add("@CompanyID", pParamModel.pCompanyID);

            dt = (DashboardTilesAndChartData)_con.Query<DashboardTilesAndChartData>(strSQL, parameters).FirstOrDefault();

            _con.Close();

        }
        catch (Exception)
        {
            _con.Close();
            dt = new DashboardTilesAndChartData();
        }

        return dt;
    }

    public DashboardTilesAndChartData GetDashboardTotalCollection(pParamModel pParamModel)
    {
        DashboardTilesAndChartData dt = new DashboardTilesAndChartData();
        try
        {
            string strSQL = "", pWhereClause = "";
            var parameters = new Dictionary<string, object>();

            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();

            if (!pParamModel.BetweenFromDate.Equals("1900-01-01") && DateTime.TryParse(pParamModel.BetweenFromDate, out DateTime dtFrDate))
                pParamModel.BetweenFromDate = dtFrDate.ToString(ServerDateFormat);
            else
                pParamModel.BetweenFromDate = "";

            if (!pParamModel.BetweenToDate.Equals("1900-01-01") && DateTime.TryParse(pParamModel.BetweenToDate, out DateTime dtToDate))
                pParamModel.BetweenToDate = dtToDate.ToString(ServerDateFormat);
            else
                pParamModel.BetweenToDate = "";

            if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
                pWhereClause = " AND TransactionDate Between @FromDate AND @ToDate ";

            if (pParamModel.Branch.Count() > 0)
                pWhereClause += " AND BranchID IN @BranchID ";

            strSQL = $@"SELECT 'Collection' AS Title,  ISNULL(SUM(TotalNetAmount), 0) AS [Value] from vw_SC_PartyPaymentReceipt WITH (NOLOCK) 
                    WHERE Nature = 'R' AND CompanyID = @CompanyID {pWhereClause}";

            if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
            {
                parameters.Add("@FromDate", pParamModel.BetweenFromDate);
                parameters.Add("@ToDate", pParamModel.BetweenToDate);
            }

            if (pParamModel.Branch.Count() > 0)
                parameters.Add("@BranchID", pParamModel.Branch);

            parameters.Add("@CompanyID", pParamModel.pCompanyID);

            dt = (DashboardTilesAndChartData)_con.Query<DashboardTilesAndChartData>(strSQL, parameters).FirstOrDefault();

            _con.Close();

        }
        catch (Exception)
        {
            _con.Close();
            dt = new DashboardTilesAndChartData();
        }

        return dt;
    }

    public DashboardTilesAndChartData GetDashboardTotalPayment(pParamModel pParamModel)
    {
        DashboardTilesAndChartData dt = new DashboardTilesAndChartData();
        try
        {
            string strSQL = "", pWhereClause = "";
            var parameters = new Dictionary<string, object>();

            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();

            if (!pParamModel.BetweenFromDate.Equals("1900-01-01") && DateTime.TryParse(pParamModel.BetweenFromDate, out DateTime dtFrDate))
                pParamModel.BetweenFromDate = dtFrDate.ToString(ServerDateFormat);
            else
                pParamModel.BetweenFromDate = "";

            if (!pParamModel.BetweenToDate.Equals("1900-01-01") && DateTime.TryParse(pParamModel.BetweenToDate, out DateTime dtToDate))
                pParamModel.BetweenToDate = dtToDate.ToString(ServerDateFormat);
            else
                pParamModel.BetweenToDate = "";

            if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
                pWhereClause = " AND TransactionDate Between @FromDate AND @ToDate ";

            if (pParamModel.Branch.Count() > 0)
                pWhereClause += " AND BranchID IN @BranchID ";

            strSQL = $@"SELECT 'Payment' AS Title,  ISNULL(SUM(TotalNetAmount), 0) AS [Value] from vw_SC_PartyPaymentReceipt WITH (NOLOCK) 
                        WHERE Nature = 'P' AND CompanyID = @CompanyID {pWhereClause}";

            if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
            {
                parameters.Add("@FromDate", pParamModel.BetweenFromDate);
                parameters.Add("@ToDate", pParamModel.BetweenToDate);
            }

            if (pParamModel.Branch.Count() > 0)
                parameters.Add("@BranchID", pParamModel.Branch);

            parameters.Add("@CompanyID", pParamModel.pCompanyID);

            dt = (DashboardTilesAndChartData)_con.Query<DashboardTilesAndChartData>(strSQL, parameters).FirstOrDefault();

            _con.Close();

        }
        catch (Exception)
        {
            _con.Close();
            dt = new DashboardTilesAndChartData();
        }

        return dt;
    }

    public List<DashboardTilesAndChartData> GetDashboardTopCustomer(pParamModel pParamModel)
    {
        var result = new List<DashboardTilesAndChartData>();
        try
        {
            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();

            string fromDate = DateTime.TryParse(pParamModel.BetweenFromDate, out var dtFr) && pParamModel.BetweenFromDate != "1900-01-01"
                ? dtFr.ToString(ServerDateFormat)
                : string.Empty;

            string toDate = DateTime.TryParse(pParamModel.BetweenToDate, out var dtTo) && pParamModel.BetweenToDate != "1900-01-01"
                ? dtTo.ToString(ServerDateFormat)
                : string.Empty;

            string whereClause = " WHERE SAL_tblSaleInvoiceHead.CompanyID = @CompanyID";
            if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
                whereClause += " AND TransactionDate BETWEEN @FromDate AND @ToDate";

            if (pParamModel.Branch?.Any() == true)
                whereClause += " AND BranchID IN @BranchID";

            string strSQL = $@"
            SELECT 
                SC_tblParty.PartyCode AS PartyCode,
                SC_tblParty.PartyName AS PartyName,
                ISNULL(SUM(SAL_tblSaleInvoiceHead.TotalGrossAmount), 0) AS Amount,
                SAL_tblSaleInvoiceHead.TransactionID AS InvoiceNo,
                CONVERT(VARCHAR, SAL_tblSaleInvoiceHead.TransactionDate, 103) AS InvoiceDate
            FROM SAL_tblSaleInvoiceHead WITH (NOLOCK)
            INNER JOIN SC_tblParty ON SAL_tblSaleInvoiceHead.PartyID = SC_tblParty.PartyID
            {whereClause}
            GROUP BY SC_tblParty.PartyCode, SC_tblParty.PartyName, SAL_tblSaleInvoiceHead.TransactionID, SAL_tblSaleInvoiceHead.TransactionDate
            ORDER BY Amount DESC";

            var parameters = new Dictionary<string, object>
            {
                ["@CompanyID"] = pParamModel.pCompanyID
            };
            if (!string.IsNullOrEmpty(fromDate)) parameters["@FromDate"] = fromDate;
            if (!string.IsNullOrEmpty(toDate)) parameters["@ToDate"] = toDate;
            if (pParamModel.Branch?.Any() == true) parameters["@BranchID"] = pParamModel.Branch;

            var rawDetails = _con.Query<CustomersDetail>(strSQL, parameters).ToList();

            result = rawDetails
                .GroupBy(d => new { d.PartyCode, d.PartyName })
                .Select(g => new DashboardTilesAndChartData
                {
                    Title = g.Key.PartyName,
                    Value = g.Sum(x => x.Amount),
                    CustomersDetail = g.ToList()
                })
                .OrderByDescending(x => x.Value)
                .ToList();

            _con.Close();
        }
        catch (Exception)
        {
            _con.Close();
            result = new List<DashboardTilesAndChartData>();
        }
        finally
        {
            if (_con.State == System.Data.ConnectionState.Open)
                _con.Close();
        }

        return result;

    }

    public List<DashboardTilesAndChartData> GetDashboardTotalOverDueList(pParamModel pParamModel)
    {
        List<DashboardTilesAndChartData> dt = new List<DashboardTilesAndChartData>();
        try
        {
            string strSQL = "", pWhereClause = "";
            var parameters = new Dictionary<string, object>();

            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();

            if (!pParamModel.BetweenToDate.Equals("1900-01-01") && DateTime.TryParse(pParamModel.BetweenToDate, out DateTime dtToDate))
                pParamModel.BetweenToDate = dtToDate.ToString(ServerDateFormat);
            else
                pParamModel.BetweenToDate = "";

            if (pParamModel.Branch.Count() > 0)
                pWhereClause += " AND BranchID IN @BranchID ";

            strSQL = $@"SELECT SC_tblParty.PartyName AS Title, ISNULL(SUM(CASE WHEN Age>Creditdays THEN Round((Amount-AdjustedAmount),2) Else 0 END), 0) As [Value] 
                          FROM (						    
                          SELECT TransactionID, TransactionDate As Date,'Debit' As TranType,'Customer Bills' As Type, PartyID, TotalGrossAmount as Amount, 
                          ISNULL((SELECT SUM(AdjustmentAmount) FROM SC_tblPartyAdjustment WHERE RefType='SI' AND RefID=SAL_tblSaleInvoiceHead.TranID),0) As AdjustedAmount, 
                          CompanyID,DATEDIFF(DAY,TransactionDate,GetDate()) As Age,0 As 'SEQ' FROM SAL_tblSaleInvoiceHead  
                          Where TransactionDate<= @TransactionDate AND CompanyID= @CompanyID 
                          AND PartyID IN (SELECT PartyID FROM SC_tblParty WHERE PartyType IN ('C','B')) {pWhereClause} ";

            strSQL += @$" UNION ALL  
                          SELECT TransactionID, TransactionDate As Date,'Debit' As TranType,'Debit Note' As Type, PartyID,TotalNetAmount as Amount,  
                          ISNULL((SELECT SUM(AdjustmentAmount) FROM SC_tblPartyAdjustment WHERE RefType='DN' AND TranID=SC_tblDrCrHead.TranID),0) As AdjustedAmount,  
                          CompanyID,DATEDIFF(DAY,TransactionDate,GetDate()) As Age,0 As 'SEQ' FROM SC_tblDrCrHead   
                          Where Nature= 'R' AND Type='D' AND TransactionDate<= @TransactionDate AND CompanyID = @CompanyID
                          AND PartyID IN (SELECT PartyID FROM SC_tblParty WHERE PartyType IN ('C','B')) {pWhereClause} 
                           ) as tmp  
                          INNER JOIN SC_tblParty ON tmp.PartyID=SC_tblParty.PartyID 
                          INNER JOIN GEN_tblPaymentTerm ON SC_tblParty.PaymentTermID = GEN_tblPaymentTerm.PaymentTermID
                          WHERE Round((Amount-AdjustedAmount),2)<>0  
                          AND TranType= 'Debit' 
                          GROUP BY SC_tblParty.PartyCode, SC_tblParty.PartyName
                          ORDER BY [Value] DESC";

            if (pParamModel.Branch.Count() > 0)
                parameters.Add("@BranchID", pParamModel.Branch);

            parameters.Add("@TransactionDate", pParamModel.BetweenToDate);
            parameters.Add("@CompanyID", pParamModel.pCompanyID);

            dt = _con.Query<DashboardTilesAndChartData>(strSQL, parameters).ToList();

            _con.Close();

        }
        catch (Exception)
        {
            _con.Close();
            dt = new List<DashboardTilesAndChartData>();
        }

        return dt;
    }

    public List<DashboardTilesAndChartData> GetDashboardTotalCollectionList(pParamModel pParamModel)
    {
        List<DashboardTilesAndChartData> dt = new List<DashboardTilesAndChartData>();
        try
        {
            string strSQL = "", pWhereClause = "";
            var parameters = new Dictionary<string, object>();

            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();

            if (!pParamModel.BetweenFromDate.Equals("1900-01-01") && DateTime.TryParse(pParamModel.BetweenFromDate, out DateTime dtFrDate))
                pParamModel.BetweenFromDate = dtFrDate.ToString(ServerDateFormat);
            else
                pParamModel.BetweenFromDate = "";

            if (!pParamModel.BetweenToDate.Equals("1900-01-01") && DateTime.TryParse(pParamModel.BetweenToDate, out DateTime dtToDate))
                pParamModel.BetweenToDate = dtToDate.ToString(ServerDateFormat);
            else
                pParamModel.BetweenToDate = "";

            if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
                pWhereClause = " AND TransactionDate Between @FromDate AND @ToDate ";

            if (pParamModel.Branch.Count() > 0)
                pWhereClause += " AND BranchID IN @BranchID ";

            strSQL = $@"SELECT PartyName AS Title,  ISNULL(SUM(TotalNetAmount), 0) AS [Value] from vw_SC_PartyPaymentReceipt WITH (NOLOCK) 
                    WHERE Nature = 'R' AND CompanyID = @CompanyID {pWhereClause} 
                    GROUP PartyCode, PartyName 
                    ORDER BY [Value] DESC ";

            if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
            {
                parameters.Add("@FromDate", pParamModel.BetweenFromDate);
                parameters.Add("@ToDate", pParamModel.BetweenToDate);
            }

            if (pParamModel.Branch.Count() > 0)
                parameters.Add("@BranchID", pParamModel.Branch);

            parameters.Add("@CompanyID", pParamModel.pCompanyID);

            dt = _con.Query<DashboardTilesAndChartData>(strSQL, parameters).ToList();

            _con.Close();

        }
        catch (Exception)
        {
            _con.Close();
            dt = new List<DashboardTilesAndChartData>();
        }

        return dt;
    }

    public List<DashboardTilesAndChartData> GetDashboardTotalPaymentList(pParamModel pParamModel)
    {
        List<DashboardTilesAndChartData> dt = new List<DashboardTilesAndChartData>();
        try
        {
            string strSQL = "", pWhereClause = "";
            var parameters = new Dictionary<string, object>();

            if (_con.State == System.Data.ConnectionState.Closed)
                _con.Open();

            if (!pParamModel.BetweenFromDate.Equals("1900-01-01") && DateTime.TryParse(pParamModel.BetweenFromDate, out DateTime dtFrDate))
                pParamModel.BetweenFromDate = dtFrDate.ToString(ServerDateFormat);
            else
                pParamModel.BetweenFromDate = "";

            if (!pParamModel.BetweenToDate.Equals("1900-01-01") && DateTime.TryParse(pParamModel.BetweenToDate, out DateTime dtToDate))
                pParamModel.BetweenToDate = dtToDate.ToString(ServerDateFormat);
            else
                pParamModel.BetweenToDate = "";

            if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
                pWhereClause = " AND TransactionDate Between @FromDate AND @ToDate ";

            if (pParamModel.Branch.Count() > 0)
                pWhereClause += " AND BranchID IN @BranchID ";

            strSQL = $@"SELECT PartyName AS Title,  ISNULL(SUM(TotalNetAmount), 0) AS [Value] from vw_SC_PartyPaymentReceipt WITH (NOLOCK) 
                        WHERE Nature = 'P' AND CompanyID = @CompanyID {pWhereClause} 
                        GROUP BY PartyCode, PartyName 
                        ORDER BY [Value] DESC ";

            if (!string.IsNullOrWhiteSpace(pParamModel.BetweenFromDate) && !string.IsNullOrWhiteSpace(pParamModel.BetweenToDate))
            {
                parameters.Add("@FromDate", pParamModel.BetweenFromDate);
                parameters.Add("@ToDate", pParamModel.BetweenToDate);
            }

            if (pParamModel.Branch.Count() > 0)
                parameters.Add("@BranchID", pParamModel.Branch);

            parameters.Add("@CompanyID", pParamModel.pCompanyID);

            dt = _con.Query<DashboardTilesAndChartData>(strSQL, parameters).ToList();

            _con.Close();

        }
        catch (Exception)
        {
            _con.Close();
            dt = new List<DashboardTilesAndChartData>();
        }

        return dt;
    }
}