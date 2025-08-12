using CsvHelper;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using NPOI.XSSF.UserModel;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using XperienceCommunity.SqlBrowser.Services;

namespace Hyatt.Helpers
{
    public class BrowserDownloadSqlExporter : ISqlBrowserExporter
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ISqlBrowserResultProvider resultProvider;

        public BrowserDownloadSqlExporter(
            IHttpContextAccessor httpContextAccessor,
            ISqlBrowserResultProvider resultProvider)
        {
            _httpContextAccessor = httpContextAccessor;
            this.resultProvider = resultProvider;
        }

        public async Task<string> ExportToCsv()
        {
            var context = _httpContextAccessor.HttpContext;
            var data = await resultProvider.GetRowsAsDynamic();

            using var memoryStream = new MemoryStream();
            using var writer = new StreamWriter(memoryStream, Encoding.UTF8, leaveOpen: true);
            using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
            await csv.WriteRecordsAsync(data);
            await writer.FlushAsync();
            memoryStream.Position = 0;

            return await StreamToBrowser(context, memoryStream, "export.csv", "text/csv");
        }

        public async Task<string> ExportToJson()
        {
            var context = _httpContextAccessor.HttpContext;
            var data = await resultProvider.GetRowsAsDynamic();
            var json = JsonConvert.SerializeObject(data);
            var bytes = Encoding.UTF8.GetBytes(json);
            var stream = new MemoryStream(bytes);

            return await StreamToBrowser(context, stream, "export.json", "application/json");
        }

        public async Task<string> ExportToXls()
        {
            var context = _httpContextAccessor.HttpContext;
            var columns = resultProvider.GetColumnNames();
            var data = await resultProvider.GetRowsAsDynamic();

            var workbook = new XSSFWorkbook();
            var sheet = workbook.CreateSheet("Sheet1");

            var header = sheet.CreateRow(0);
            int colIndex = 0;
            foreach (var col in columns)
            {
                header.CreateCell(colIndex++).SetCellValue(col);
            }

            int rowIndex = 1;
            foreach (var row in data)
            {
                var dict = row as IDictionary<string, object>;
                var excelRow = sheet.CreateRow(rowIndex++);
                colIndex = 0;
                foreach (var col in columns)
                {
                    excelRow.CreateCell(colIndex++).SetCellValue(dict?[col]?.ToString() ?? "");
                }
            }

            var stream = new MemoryStream();
            workbook.Write(stream, true);
            stream.Position = 0;

            return await StreamToBrowser(context, stream, "export.xlsx",
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        }

        private async Task<string> StreamToBrowser(HttpContext context, MemoryStream stream, string fileName, string contentType)
        {
            context.Response.Clear();
            context.Response.ContentType = contentType;
            context.Response.Headers["Content-Disposition"] = $"attachment; filename=\"{fileName}\"";

            await stream.CopyToAsync(context.Response.Body);
            await context.Response.CompleteAsync();
            return null;
        }
    }
}
