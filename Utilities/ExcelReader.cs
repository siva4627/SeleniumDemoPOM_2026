using Microsoft.Testing.Platform.Extensions.Messages;
using NPOI.OpenXmlFormats.Dml;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Selenium_POM_2026.Utilities
{
    public class ExcelReader
    {
        private readonly ISheet sheet;

        public ExcelReader(string filepath, string sheetname)
        {
           using FileStream file = new FileStream(filepath, FileMode.Open, FileAccess.Read);
            XSSFWorkbook workbook = new XSSFWorkbook(file);
            sheet = workbook.GetSheet(sheetname);
        }

        //Implement HeaderBased Approch
        public string GetHeaderBasedCellData(int rowNumber, string colName)
        {
            IRow headerRow = sheet.GetRow(0);

            for (int i = 0; i < headerRow.LastCellNum; i++)
            {
                string headerText =
            headerRow.GetCell(i)?.ToString() ?? string.Empty;

                if (headerText.Equals(
                        colName,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return sheet.GetRow(rowNumber)?
                                .GetCell(i)?
                                .ToString() ?? string.Empty;
                }
            }
            throw new Exception($"Column '{colName}' not found.");
        }

        public string GetCellData(int row, int col)
        {
            //IRow Currentrow = sheet.GetRow(row);
            //return Currentrow.GetCell(col).ToString();
            return sheet?
            .GetRow(row)?
            .GetCell(col)?
            .ToString() ?? string.Empty;  //Prevernt NullReferenceException
        }

        public int GetRowCount()
        {
           // return sheet.LastRowNum;        //returns the last row index, not total count.
            return sheet.LastRowNum + 1;
        }
    }
}
