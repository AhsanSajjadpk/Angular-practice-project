using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualBasic;
using static ERP_BLL.Classes.clsLoginInfo;
using static System.Net.Mime.MediaTypeNames;
using System.IO.Compression;
using System.Configuration;

namespace ERP_BLL.Classes
{
    public class clsCommonFunction

    {
        

        //public static string LoadFiscalYear(Int32 pCompanyID, DateTime dtDate, string LogCode)
        //{
        //    System.Data.SqlClient.SqlConnection cn = new System.Data.SqlClient.SqlConnection(LoadConnectionString);
        //    System.Data.SqlClient.SqlDataAdapter da = new System.Data.SqlClient.SqlDataAdapter();
        //    System.Data.DataTable dtData = new System.Data.DataTable();
        //    string strSQL;
        //    DateTime strFiscalStartDate, strFiscalEndDate;
        //    string strStartDate;
        //    string strEndDate;

        //    try
        //    {
        //        strSQL = "SELECT FiscalStartDate,FiscalEndDate FROM GEN_tblSetup WHERE CompanyID= " + pCompanyID;

        //        da.SelectCommand = new SqlClient.SqlCommand(strSQL);
        //        da.SelectCommand.Connection = cn;
        //        da.Fill(dtData);

        //        strFiscalStartDate = dtData.Rows[0].Item["FiscalStartDate"];
        //        strFiscalEndDate = dtData.Rows[0].Item["FiscalEndDate"];

        //        if (Month(dtDate) >= 7 & Month(dtDate) <= 12)
        //        {
        //            strStartDate = Strings.Format(strFiscalStartDate, "MM/dd/") + Year(dtDate);
        //            strEndDate = Strings.Format(strFiscalEndDate, "MM/dd/") + Year(dtDate) + 1;
        //        }
        //        else
        //        {
        //            strStartDate = Strings.Format(strFiscalStartDate, "MM/dd/") + Year(dtDate) - 1;
        //            strEndDate = Strings.Format(strFiscalEndDate, "MM/dd/") + Year(dtDate);
        //        }

        //        if (LogCode == "FYS")
        //            LoadFiscalYear = "'" + strStartDate + "' And '" + strEndDate + "'";
        //        else if (LogCode == "PRF")
        //            LoadFiscalYear = strStartDate.Substring(strStartDate.Length - 2) + strEndDate.Substring(strEndDate.Length - 2);
        //        else if (LogCode == "FSD")
        //            LoadFiscalYear = strStartDate;
        //        else if (LogCode == "FED")
        //            LoadFiscalYear = strEndDate;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}
        //public static void CreateID(string strObjectID, object pObject, int intCompanyID, int intLanguageID, string pPrefix = "", string AutoFlag = "", Int64 pRefID = 0)
        //{
        //    try
        //    {
        //        object ctl;
        //        string strTranIDPrefix;
        //        int intTranIDLength;
        //        string strAutoIncrementID, strTranIDName, strTableName, strFormat;
        //        string strID, strAutoID;
        //        DataRow dr;
        //        string[] taginfo;
        //        bool TranIDAuto, TranDateAuto;
        //        string strPrefix = "";
        //        string strPostfix = "";
        //        string strUnitPrefix = "";
        //        string strCustomPrefix = "";
        //        DataTable dtForms = new DataTable();

        //        dtForms = clsCodeDesign.LoadDesignData("ST_tblOb_St");
        //        dtForms.DefaultView.RowFilter = "ObjectID='" + strObjectID + "'"; // And CompanyID=" & intCompanyID

        //        dr = dtForms.DefaultView(0).Row;
        //        strAutoIncrementID = dr.Item("AutoIncrementID");
        //        strTableName = dr.Item("TableName");
        //        TranIDAuto = dr.Item("TranIDAuto");
        //        TranDateAuto = dr.Item("DateAuto");
        //        strFormat = dr.Item("TranIDFormat");
        //        intTranIDLength = dr.Item("TranIDLength");
        //        strTranIDName = dr.Item("TranIDName");

        //        if (pPrefix != "" & dr.Item("TranIDPrefix") != "")
        //            strTranIDPrefix = pPrefix;
        //        else
        //            strTranIDPrefix = dr.Item("TranIDPrefix");

        //        taginfo = dr.Item("TargetField").ToString.Split(",");

        //        if (Strings.UCase(Strings.Mid(strFormat, 2, 1)) == "P")
        //            strCustomPrefix = strTranIDPrefix;

        //        // Unit Working ******************************************************
        //        Ext.Net.ComboBox cboUnit = new Ext.Net.ComboBox();
        //        cboUnit = clsCodeDesign.FindControl(pObject, "cmbCompanyUnit");
        //        if (cboUnit != null)
        //        {
        //            if (cboUnit.Value != null)
        //                strUnitPrefix = clsSmartUtility.LoadSingleValue("SELECT Prefix FROM ST_tblCompanyUnit WHERE CompanyUnitID=" + cboUnit.Value);
        //            else
        //                strUnitPrefix = clsSmartUtility.LoadSingleValue("SELECT Top 1 Prefix FROM ST_tblCompanyUnit Order By CompanyUnitTitle");
        //        }
        //        // ****************************************************************** 

        //        // Get Date Control
        //        Ext.Net.DateField dtp = new Ext.Net.DateField();
        //        string[] dtinfo;
        //        int i;
        //        DateTime dtDate;
        //        // dtDate = Now

        //        if (TranDateAuto == true && dr.Item("TargetDateField").ToString.Trim != "")
        //        {
        //            dtinfo = dr.Item("TargetDateField").ToString.Split(",");

        //            for (i = 0; i <= dtinfo.Length - 1; i++)
        //            {
        //                dtp = clsCodeDesign.FindControl(pObject, dtinfo[i]);
        //                // Set Date
        //                if (dtp.Value == null)
        //                {
        //                    dtp.Value = Now;
        //                    dtDate = Now;
        //                }
        //                else
        //                    dtDate = dtp.Value;
        //            }
        //        }

        //        if (Strings.UCase(Strings.Mid(strFormat, 3, 4)) == "YYYY")
        //            strCustomPrefix = strUnitPrefix + strCustomPrefix + clsSmartUtility.LoadFiscalYear(intCompanyID, dtDate, "PRF");

        //        if (Strings.UCase(Strings.Mid(strFormat, 3, 4)) == "YYMM")
        //            strCustomPrefix = strUnitPrefix + strCustomPrefix + dtDate.ToString("yyMM");

        //        // Set PrimaryKey ID
        //        if (strObjectID == 56)
        //            strAutoID = MaxNO(LoadConnectionString, strTableName, strAutoIncrementID, "", "", 0, 0, " WHERE Type='A' ");
        //        else
        //            strAutoID = MaxNO(LoadConnectionString, strTableName, strAutoIncrementID, "", "", 0, 0);

        //        ctl = clsCodeDesign.FindControl(pObject, taginfo[0]);
        //        ctl.Text = "Auto"; // strAutoID

        //        // Set Hidden Object Value
        //        ctl = clsCodeDesign.FindControl(pObject, "hidAutoID");
        //        if (AutoFlag != "Auto")
        //            ctl.Value = strAutoID;
        //        else
        //            ctl.Value = 0;

        //        if (TranIDAuto == true && strTranIDName.Trim() != "")
        //        {
        //            // Set
        //            DataTable dtFormat = new DataTable();
        //            dtFormat = clsCodeDesign.LoadDesignData("ST_tblOb_TranFormat", " WHERE ObjectID=" + strObjectID + " AND CompanyID=" + intCompanyID);
        //            if (dtFormat.Rows.Count == 0)
        //                dtFormat = clsCodeDesign.LoadDesignData("ST_tblOb_TranFormat", " WHERE ObjectID=" + strObjectID + " AND CompanyID=0");

        //            dtFormat.DefaultView.RowFilter = "TokenType='PRE'";
        //            dtFormat.DefaultView.Sort = "SortIndex";
        //            strPrefix = GeneratePrefix(dtFormat.DefaultView.ToTable, strObjectID, dtDate, strFormat, strTranIDPrefix, intCompanyID, pRefID);

        //            dtFormat.DefaultView.RowFilter = "TokenType='POST'";
        //            dtFormat.DefaultView.Sort = "SortIndex";
        //            if (dtFormat.DefaultView.Count > 0)
        //                strPostfix = GeneratePostfix(dtFormat.DefaultView.ToTable, strObjectID, dtDate, strFormat, strTranIDPrefix, intCompanyID);

        //            if (intLanguageID != 1)
        //                strID = clsCodeDesign.TranslateNumerals(MaxNO(LoadConnectionString, strTableName, strTranIDName, strPrefix, strPostfix, intTranIDLength, intCompanyID), 1, intLanguageID, false);
        //            else if (strObjectID == 56)
        //                strID = MaxNO(LoadConnectionString, strTableName, strTranIDName, strPrefix, strPostfix, intTranIDLength, intCompanyID, " AND Type='A' ");
        //            else
        //                strID = MaxNO(LoadConnectionString, strTableName, strTranIDName, Interaction.IIf(strCustomPrefix != "", strCustomPrefix, strPrefix), strPostfix, intTranIDLength, intCompanyID);

        //            ctl = clsCodeDesign.FindControl(pObject, taginfo[1]);
        //            ctl.Text = strID;
        //            ctl.RawValue = strID;
        //            ctl.Enabled = false;
        //            ctl = clsCodeDesign.FindControl(pObject, "hidTranID");
        //            ctl.Value = strID;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        clsLogInfo.LogObject.Write(LogType.Exception, "Exception caught in Create ID " + Constants.vbCr + Constants.vbLf + " {0}", ex);
        //        throw ex;
        //    }
        //}
        //public static string GeneratePrefix(DataTable pDtFormat, Int64 pObjectID, DateTime pDate, string pSetupFormat, string pSetupPrefix, int pCompanyID, Int64 pRefID)
        //{
        //    string strPrefix = "";
        //    int i;
        //    string strTokenName = "";
        //    string strTokenValue = "";

        //    try
        //    {
        //        if (pDtFormat.Rows.Count > 0)
        //        {
        //            for (i = 0; i <= pDtFormat.Rows.Count - 1; i++)
        //            {
        //                strTokenName = pDtFormat.Rows(i).Item("TokenName");
        //                strTokenValue = pDtFormat.Rows(i).Item("TokenValue");

        //                switch (strTokenName.ToLower())
        //                {
        //                    case "prefix":
        //                        {
        //                            strPrefix += strTokenValue;
        //                            break;
        //                        }

        //                    case "cprefix":
        //                        {
        //                            if (strTokenValue == "JO")
        //                                strPrefix += LoadSingleValue("SELECT TransactionID FROM SAL_tblSOHead WHERE TranID=" + pRefID);
        //                            else if (strTokenValue == "CT")
        //                                strPrefix += LoadSingleValue("SELECT Prefix FROM INV_tblCategory WHERE CategoryID=" + pRefID);// Get ItemCategory Prefix
        //                            break;
        //                        }

        //                    case "sym":
        //                        {
        //                            strPrefix += strTokenValue;
        //                            break;
        //                        }

        //                    case "m":
        //                        {
        //                            strPrefix += pDate.ToString(new string("M", System.Convert.ToInt32(strTokenValue.Length)));
        //                            break;
        //                        }

        //                    case "d":
        //                        {
        //                            strPrefix += pDate.ToString(new string("d", System.Convert.ToInt32(strTokenValue.Length)));
        //                            break;
        //                        }

        //                    case "y":
        //                        {
        //                            strPrefix += pDate.ToString(new string("y", System.Convert.ToInt32(strTokenValue.Length)));
        //                            break;
        //                        }

        //                    case "f":
        //                        {
        //                            strPrefix += clsSmartUtility.LoadFiscalYear(pCompanyID, pDate, "PRF");
        //                            break;
        //                        }

        //                    case "u":
        //                        {
        //                            strPrefix += ""; // get here Company Unit Prefix to part of id
        //                            break;
        //                        }
        //                }
        //            }
        //        }
        //        else
        //        {
        //            if (pSetupFormat.Contains("P"))
        //                strPrefix += pSetupPrefix;

        //            if (pSetupFormat.Contains("YYYY"))
        //                strPrefix += clsSmartUtility.LoadFiscalYear(pCompanyID, pDate, "PRF");

        //            if (pSetupFormat.Contains("YYMM"))
        //                strPrefix += pDate.ToString("yyMM");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        clsLogInfo.LogObject.Write(LogType.Exception, "Exception caught in generate Prefix " + Constants.vbCr + Constants.vbLf + " {0}", ex);
        //        throw ex;
        //    }

        //    return strPrefix;
        //}
        //public static string GeneratePostfix(DataTable pDtFormat, Int64 pObjectID, DateTime pDate, string pSetupFormat, string pSetupPrefix, int pCompanyID)
        //{
        //    string strPostfix = "";
        //    int i;
        //    string strTokenName = "";
        //    string strTokenValue = "";

        //    try
        //    {
        //        if (pDtFormat.Rows.Count > 0)
        //        {
        //            for (i = 0; i <= pDtFormat.Rows.Count - 1; i++)
        //            {
        //                strTokenName = pDtFormat.Rows(i).Item("TokenName");
        //                strTokenValue = pDtFormat.Rows(i).Item("TokenValue");

        //                switch (strTokenName.ToLower())
        //                {
        //                    case "postfix":
        //                        {
        //                            strPostfix += strTokenValue;
        //                            break;
        //                        }

        //                    case "sym":
        //                        {
        //                            strPostfix += strTokenValue;
        //                            break;
        //                        }

        //                    case "m":
        //                        {
        //                            strPostfix += pDate.ToString(new string("M", System.Convert.ToInt32(strTokenValue.Length)));
        //                            break;
        //                        }

        //                    case "d":
        //                        {
        //                            strPostfix += pDate.ToString(new string("d", System.Convert.ToInt32(strTokenValue.Length)));
        //                            break;
        //                        }

        //                    case "y":
        //                        {
        //                            strPostfix += pDate.ToString(new string("y", System.Convert.ToInt32(strTokenValue.Length)));
        //                            break;
        //                        }

        //                    case "f":
        //                        {
        //                            strPostfix += clsSmartUtility.LoadFiscalYear(pCompanyID, pDate, "PRF");
        //                            break;
        //                        }

        //                    case "u":
        //                        {
        //                            strPostfix += ""; // get here Company Unit Prefix to part of id
        //                            break;
        //                        }
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        clsLogInfo.LogObject.Write(LogType.Exception, "Exception caught in generate Prefix " + Constants.vbCr + Constants.vbLf + " {0}", ex);
        //        throw ex;
        //    }

        //    return strPostfix;
        //}
        //public static string CalculateTax(string pTaxRuleID, string pQty, string pRate, string pRP, string pAdvanceTaxRate, string pDis1, string pDis2 = "0", string pDis3 = "0")
        //{
        //    string strSQL;
        //    DataTable dt = new DataTable();
        //    string strTaxInfo = "";
        //    double dblQty, dblRate, dblRP;
        //    double dblAppliedValue;
        //    double dblTaxRate, dblTaxRate1, dblTaxRate2, dblTaxRate3;
        //    double dblTaxAmount, dblTaxAmount1, dblTaxAmount2, dblTaxAmount3;
        //    double dblDis1, dblDis2, dblDis3;

        //    if (Information.IsNumeric(pTaxRuleID) == true)
        //    {
        //        dblQty = Conversion.Val(pQty);
        //        dblRate = Conversion.Val(pRate);
        //        dblRP = Conversion.Val(pRP);
        //        dblDis1 = Conversion.Val(pDis1);
        //        dblDis2 = Conversion.Val(pDis2);
        //        dblDis3 = Conversion.Val(pDis3);

        //        strSQL = "SELECT * "
        //               + "FROM GEN_tblTaxRuleDetail "
        //               + "WHERE TaxRuleID = " + pTaxRuleID + " ORDER BY OrderNo";

        //        dt = clsSmartUtility.LoadDataTable(clsSmartUtility.LoadConnectionString, strSQL);
        //        CalculateTax = "";

        //        if (dt.Rows.Count > 0)
        //        {
        //            foreach (DataRow row in dt.Rows)
        //            {
        //                strTaxInfo += row.Item("BasedOn") + "^" + row.Item("ApplyOn") + "^" + row.Item("Percentage") + "^" + Conversion.Val(pAdvanceTaxRate) + "|";

        //                dblTaxRate = 0;
        //                dblTaxAmount = 0;

        //                switch (row.Item("BasedOn"))
        //                {
        //                    case "G":
        //                        {
        //                            dblAppliedValue = dblQty * dblRate;
        //                            break;
        //                        }

        //                    case "D":
        //                        {
        //                            dblAppliedValue = (dblQty * dblRate) - (dblDis1 + dblDis2 + dblDis3);
        //                            break;
        //                        }

        //                    case "R":
        //                        {
        //                            dblAppliedValue = (dblQty * dblRP);
        //                            break;
        //                        }

        //                    case "T":
        //                        {
        //                            dblAppliedValue = dblTaxAmount1;
        //                            break;
        //                        }

        //                    case "A":
        //                        {
        //                            dblAppliedValue = (dblQty * dblRate) - (dblDis1 + dblDis2 + dblDis3) + dblTaxAmount1 + dblTaxAmount2;
        //                            break;
        //                        }

        //                    case "F":
        //                        {
        //                            dblAppliedValue = (dblQty * dblRP) + dblTaxAmount1;
        //                            break;
        //                        }
        //                }

        //                dblTaxRate = row.Item("Percentage");
        //                dblTaxAmount = (dblAppliedValue * dblTaxRate) / 100;

        //                if (row.Item("ApplyOn") == "Tax1")
        //                {
        //                    dblTaxRate1 = dblTaxRate;
        //                    dblTaxAmount1 = dblTaxAmount;
        //                }
        //                else if (row.Item("ApplyOn") == "Tax2")
        //                {
        //                    dblTaxRate2 = dblTaxRate;
        //                    dblTaxAmount2 = dblTaxAmount;
        //                }
        //                else if (row.Item("ApplyOn") == "Tax3")
        //                {
        //                    dblTaxRate3 = dblTaxRate;
        //                    dblTaxAmount3 = dblTaxAmount;
        //                }
        //            }

        //            // Advance Tax Calculation
        //            dblAppliedValue = (dblQty * dblRate) - (dblDis1 + dblDis2 + dblDis3) + dblTaxAmount1 + dblTaxAmount2;
        //            dblTaxRate3 = Conversion.Val(pAdvanceTaxRate);
        //            dblTaxAmount3 = Math.Round((dblAppliedValue * dblTaxRate3) / 100, 2);
        //        }

        //        if (strTaxInfo != "")
        //            strTaxInfo = Strings.Mid(strTaxInfo, 1, Strings.Len(strTaxInfo) - 1);

        //        CalculateTax = dblTaxRate1 + "," + dblTaxAmount1 + "," + dblTaxRate2 + "," + dblTaxAmount2 + "," + dblTaxRate3 + "," + dblTaxAmount3 + "," + strTaxInfo;
        //    }
        //    else
        //        CalculateTax = "0,0,0,0,0,0,N";

        //    return CalculateTax;
        //}
        //public static string CalculateIncomeTax(string pTaxRuleID, string pTaxable1, string pTaxable2, string pTaxable3)
        //{
        //    string strSQL;
        //    DataTable dt = new DataTable();
        //    string strTaxInfo = "";
        //    double dblAppliedValue;
        //    double dblTaxRate, dblTaxRate1, dblTaxRate2, dblTaxRate3;
        //    double dblTaxAmount, dblTaxAmount1, dblTaxAmount2, dblTaxAmount3;
        //    double dblTaxable1, dblTaxable2, dblTaxable3;

        //    if (Information.IsNumeric(pTaxRuleID) == true)
        //    {
        //        dblTaxable1 = Conversion.Val(pTaxable1);
        //        dblTaxable2 = Conversion.Val(pTaxable2);
        //        dblTaxable3 = Conversion.Val(pTaxable3);

        //        strSQL = "SELECT * "
        //               + "FROM GEN_tblTaxRuleDetail WITH(NOLOCK) "
        //               + "WHERE TaxRuleID = " + pTaxRuleID + " ORDER BY OrderNo";

        //        dt = clsSmartUtility.LoadDataTable(clsSmartUtility.LoadConnectionString, strSQL);
        //        CalculateIncomeTax = "";

        //        if (dt.Rows.Count > 0)
        //        {
        //            foreach (DataRow row in dt.Rows)
        //            {
        //                strTaxInfo += row.Item("BasedOn") + "^" + row.Item("ApplyOn") + "^" + row.Item("Percentage") + "|";

        //                dblTaxRate = 0;
        //                dblTaxAmount = 0;

        //                switch (row.Item("BasedOn"))
        //                {
        //                    case "G":
        //                        {
        //                            dblAppliedValue = dblTaxable1;
        //                            break;
        //                        }

        //                    case "D":
        //                        {
        //                            dblAppliedValue = dblTaxable1;
        //                            break;
        //                        }

        //                    case "T":
        //                        {
        //                            dblAppliedValue = dblTaxable1;
        //                            break;
        //                        }

        //                    case "I":
        //                        {
        //                            dblAppliedValue = dblTaxable1;
        //                            break;
        //                        }

        //                    case "W":
        //                        {
        //                            dblAppliedValue = dblTaxable2;
        //                            break;
        //                        }

        //                    case "E":
        //                        {
        //                            dblAppliedValue = dblTaxable1 + dblTaxAmount1;
        //                            break;
        //                        }

        //                    case "Y":
        //                        {
        //                            dblAppliedValue = dblTaxable3;
        //                            break;
        //                        }
        //                }

        //                dblTaxRate = row.Item("Percentage");
        //                dblTaxAmount = (dblAppliedValue * dblTaxRate) / 100;

        //                if (row.Item("ApplyOn") == "Tax1")
        //                {
        //                    dblTaxRate1 = dblTaxRate;
        //                    dblTaxAmount1 = dblTaxAmount;
        //                }
        //                else if (row.Item("ApplyOn") == "Tax2")
        //                {
        //                    dblTaxRate2 = dblTaxRate;
        //                    dblTaxAmount2 = dblTaxAmount;
        //                }
        //                else if (row.Item("ApplyOn") == "Tax3")
        //                {
        //                    dblTaxRate3 = dblTaxRate;
        //                    dblTaxAmount3 = dblTaxAmount;
        //                }
        //            }
        //        }

        //        if (strTaxInfo != "")
        //            strTaxInfo = Strings.Mid(strTaxInfo, 1, Strings.Len(strTaxInfo) - 1);

        //        CalculateIncomeTax = dblTaxRate1 + "," + dblTaxAmount1 + "," + dblTaxRate2 + "," + dblTaxAmount2 + "," + dblTaxRate3 + "," + dblTaxAmount3 + "," + strTaxInfo;
        //    }
        //    else
        //        CalculateIncomeTax = "0,0,0,0,0,0,N";

        //    return CalculateIncomeTax;
        //}

        //    public static string getID()
        //    {
        //        clsComputerInfo info = new clsComputerInfo();
        //        string strIndentificationID;

        //        strIndentificationID = Strings.Replace(info.MotherBoardID, ".", "", 1, -1, CompareMethod.Binary) + info.ProcessorID + info.VolumeSerial;
        //        return strIndentificationID;
        //    }

        //    public static string GenerateIdentificationID(string pIdentificationID, string pIdentificationIDPassword)
        //    {
        //        object obj2;
        //        string UniqueString = EncryptDecryptString(pIdentificationIDPassword, "D");
        //        if ((UniqueString == "ks=+2014+"))
        //            obj2 = EncryptPassword(pIdentificationID);
        //        else
        //            obj2 = "Please Enter Valid Indentification ID";
        //        return Conversions.ToString(obj2);
        //    }



    }
    class SurroundingClass
    {
        //public void ValidateID()
        //{
        //    string IdentificationID = "";
        //    string LicenseKey = "";

        //    try
        //    {
        //        IdentificationID = ConfigurationManager.AppSettings["IdentificationID"].ToString();
        //        LicenseKey = ConfigurationManager.AppSettings["LicenseKey"].ToString();
        //    }
        //    catch (Exception ex)
        //    {
        //    }

        //    if (IdentificationID == "" | LicenseKey == "")
        //    {
        //        string tempPubKey = clsCore.getID;
        //        throw new Exception("Invalid Identification ID : " + tempPubKey);
        //    }
        //    else
        //    {
        //        string tempIdentificationID = clsCore.getID;
        //        if (IdentificationID != tempIdentificationID)
        //            throw new Exception("Invalid Identification ID : " + tempIdentificationID);
        //    }

        //    string tempLicKey = clsCore.GenerateIdentificationID(IdentificationID, "JJ+wVx15SvyG1bzHZ/E8HyXfX+Jkz13MJUraivnrgjo=");

        //    if (LicenseKey != tempLicKey)
        //        throw new Exception("Invalid License key");
        //}


        ///// <summary>
        ///// Compresses the string.
        ///// </summary>
        ///// <param name="text">The text.</param>
        ///// <returns></returns>
        //public static string CompressString(string text)
        //{
        //    byte[] buffer__1 = Encoding.UTF8.GetBytes(text);
        //    var memoryStream = new MemoryStream();
        //    using (var gZipStream = new GZipStream(memoryStream, CompressionMode.Compress, true))
        //    {
        //        gZipStream.Write(buffer__1, 0, buffer__1.Length);
        //    }

        //    memoryStream.Position = 0;

        //    var compressedData = new byte[memoryStream.Length - 1 + 1];
        //    memoryStream.Read(compressedData, 0, compressedData.Length);

        //    var gZipBuffer = new byte[compressedData.Length + 3 + 1];
        //    Buffer.BlockCopy(compressedData, 0, gZipBuffer, 4, compressedData.Length);
        //    Buffer.BlockCopy(BitConverter.GetBytes(buffer__1.Length), 0, gZipBuffer, 0, 4);
        //    return Convert.ToBase64String(gZipBuffer);
        //}

        ///// <summary>
        ///// Decompresses the string.
        ///// </summary>
        ///// <param name="compressedText">The compressed text.</param>
        ///// <returns></returns>
        //public static string DecompressString(string compressedText)
        //{
        //    string returnstring = "";

        //    if (compressedText.Length > 0)
        //    {
        //        byte[] gZipBuffer = Convert.FromBase64String(compressedText);
        //        using (var memoryStream = new MemoryStream())
        //        {
        //            int dataLength = BitConverter.ToInt32(gZipBuffer, 0);
        //            memoryStream.Write(gZipBuffer, 4, gZipBuffer.Length - 4);

        //            var buffer = new byte[dataLength - 1 + 1];

        //            memoryStream.Position = 0;
        //            using (var gZipStream = new GZipStream(memoryStream, CompressionMode.Decompress))
        //            {
        //                gZipStream.Read(buffer, 0, buffer.Length);
        //            }

        //            returnstring = Encoding.UTF8.GetString(buffer);
        //        }
        //    }
        //    return returnstring;
        //}
    }
}
