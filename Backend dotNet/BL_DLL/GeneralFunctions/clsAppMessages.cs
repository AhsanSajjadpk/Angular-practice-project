using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Azure;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BL_DLL.General
{
    public static class AppMessages
    {
        public const string UnknownError = "Unknown error occurred.";
        public const string ValidationError = "Validation failed.";
        public const string NotFound = "Record not found.";
        public const string NotComplete = "Transaction is not completed.";
        public const string AlreadyInUse = "Record is already in use.";
        public const string Insert = "Record is inserted.";
        public const string NoVoucherForClosing = "There is no voucher for year closing.";
        public const string Generate = "Record is generated.";
        public const string Update = "Record is updated.";
        public const string Delete = "Record is deleted.";
        public const string Fetch = "Record is fetched.";
        public const string Upload = "Record is uploaded.";
        public const string Duplicate = "Duplicate record found.";
        public const string UploadError = "Error in uploading.";
        public const string Success = "Success";
        public const string ClosingLastYear = "Please close last year first";
        public const string Error = "Error";
        public const string NotAccess = "No Access";
        public const string NoFetchRight = "You don't have rights to fetch data.";
        public const string NoCreateRight = "You don't have rights to create data.";
        public const string NoGenerateRight = "You don't have rights to generate data.";
        public const string NoUpdateRight = "You don't have rights to update data.";
        public const string NoDeleteRight = "You don't have rights to delete data.";
        public const string NoViewRight = "You don't have rights to view data.";
        public const string NoFileUpload = "No file was uploaded.";
        public const string OnlyExcel = "Invalid file type. Only Excel files are allowed.";
        public const string InvalidMimeType = "Invalid MIME type. The file is not recognized as an Excel document.";
        public const string NoWorkSheetFound = "No worksheet found.";
        public const string DeleteInUsed = "Transaction cannot be deleted because it is in use.";
        public const string PasswordChanged = "Password Change Successfully.";
        public const string DuplicateVoucherName = "Voucher name should not be duplicate.";
        public const string DuplicateVoucherPrefix = "Voucher prefix should not be duplicate.";
        public const string DuplicateFound = "Record is duplicated.";
        public const string ChequeDateMandatory = "Cheque Date is Mandatory.";
        public const string ChequeNoMandatory = "Cheque No is Mandatory.";
        public const string PostedDataLocked = "Posted data cannot be deleted";
        public const string AdjustedAmountGreater = "Adjustment Amount can not be greater than invoice amount";
        public const string PeriodNotAllowed = "You are not allowed to make entries in this period";
        public const string CloseMonth = "A month closing already exists for this date.you cannot be do any operations.";
        public const string PartialSuccess = "Some records couldn't be deleted.";
    }
}
