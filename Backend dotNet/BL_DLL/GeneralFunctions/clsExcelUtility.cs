using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using ERP_BLL.Classes;
using Microsoft.Extensions.Configuration;
using Org.BouncyCastle.Utilities;
using static ERP_BLL.Classes.clsGeneralFunction;

namespace BL_DLL.General
{
    public class clsExcelUtility
    {
        private readonly string _connectionString;
       
        public clsExcelUtility(IConfiguration config)
        {
            _connectionString = GetConnectionString();
           
        }

        public byte[] ExportToExcel(object data, bool withdata, string sheetName = "Sheet1")
        {
            using var stream = new MemoryStream();
            using (var spreadsheet = SpreadsheetDocument.Create(stream, SpreadsheetDocumentType.Workbook))
            {
                var workbookPart = spreadsheet.AddWorkbookPart();
                workbookPart.Workbook = new Workbook();

                var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                var sheetData = new SheetData();
                worksheetPart.Worksheet = new Worksheet(sheetData);

                var sheets = spreadsheet.WorkbookPart.Workbook.AppendChild(new Sheets());
                sheets.Append(new Sheet
                {
                    Id = spreadsheet.WorkbookPart.GetIdOfPart(worksheetPart),
                    SheetId = 1,
                    Name = sheetName
                });

                if (data is DataTable dt)
                {
                    // Add header row
                    var headerRow = new Row();
                    foreach (DataColumn column in dt.Columns)
                    {
                        headerRow.Append(new Cell
                        {
                            DataType = CellValues.String,
                            CellValue = new CellValue(column.ColumnName)
                        });
                    }
                    sheetData.AppendChild(headerRow);

                    if (withdata)
                    {
                        foreach (DataRow row in dt.Rows)
                        {
                            var dataRow = new Row();
                            foreach (var item in row.ItemArray)
                            {
                                dataRow.Append(new Cell
                                {
                                    DataType = CellValues.String,
                                    CellValue = new CellValue(item?.ToString() ?? string.Empty)
                                });
                            }
                            sheetData.AppendChild(dataRow);
                        }
                    }
                }
                else if (data is IEnumerable<object> list)
                {
                    var first = list.FirstOrDefault();
                    if (first == null) return stream.ToArray();

                    var properties = first.GetType().GetProperties();

                    // Header row
                    var headerRow = new Row();
                    foreach (var prop in properties)
                    {
                        headerRow.Append(new Cell
                        {
                            DataType = CellValues.String,
                            CellValue = new CellValue(prop.Name)
                        });
                    }
                    sheetData.AppendChild(headerRow);

                    if (withdata)
                    {
                        foreach (var item in list)
                        {
                            var dataRow = new Row();
                            foreach (var prop in properties)
                            {
                                var value = prop.GetValue(item)?.ToString() ?? string.Empty;
                                dataRow.Append(new Cell
                                {
                                    DataType = CellValues.String,
                                    CellValue = new CellValue(value)
                                });
                            }
                            sheetData.AppendChild(dataRow);
                        }
                    }
                }
                else
                {
                    throw new ArgumentException("Unsupported data type. Must be DataTable or List<T>.");
                }
            }

            return stream.ToArray();
        }

    }
}
