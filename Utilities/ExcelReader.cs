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
            FileStream file = new FileStream(filepath, FileMode.Open, FileAccess.Read);
            XSSFWorkbook workbook = new XSSFWorkbook(file);
            sheet = workbook.GetSheet(sheetname);
        }

        public string GetCellData(int row, int col)
        {
            IRow Currentrow = sheet.GetRow(row);
            return Currentrow.GetCell(col).ToString();
        }

        public int GetRowCount()
        {
            return sheet.LastRowNum;
        }
    }
}
