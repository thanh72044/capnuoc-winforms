using CapNuocApp.Models;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;

namespace CapNuocApp.Data;

public static class ExcelHelper
{
    public static void XuatDanhSachHoaDon(List<HoaDon> danhSach, string filePath)
    {
        // 1. Tạo file excel
        using var workbook = new XLWorkbook();

        // 2. Tạo sheet
        var worksheet = workbook.Worksheets.Add("Báo Cáo Hóa Đơn");

        // 3. Ghi dữ liệu vào ô A1 (Tiêu đề báo cáo)
        worksheet.Cell("A1").Value = "CÔNG TY CỔ PHẦN CẤP NƯỚC BẾN THÀNH";
        worksheet.Cell("A1").Style.Font.Bold = true;
        worksheet.Cell("A1").Style.Font.FontSize = 14;
        worksheet.Cell("A1").Style.Font.FontColor = XLColor.FromHtml("#1D6F42");

        string[] headers = new string[]
        {
            "STT",
            "Mã HĐ",
            "Mã KH",
            "Họ Tên",
            "Số ĐT",
            "Kỳ HĐ",
            "Tiêu Thụ (m³)",
            "Đơn Giá",
            "Thành Tiền",
            "Trạng Thái",
        };
        for (int i = 0; i < headers.Length; i++)
        {
            //điền từ dòng 4, từ cột 1A đến 10J
            worksheet.Cell(4, i + 1).Value = headers[i];
        }

        // Định dạng thanh tiêu đề
        var headerRange = worksheet.Range(4, 1, 4, headers.Length);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Font.FontColor = XLColor.White;
        headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#1D6F42");
        headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        //duyệt qua danh sách hóa đơn để đỗ dữ liệu(từ dòng 5 trở đi)
        int currentRow = 5;
        int stt = 1;
        foreach (var hd in danhSach)
        {
            worksheet.Cell(currentRow, 1).Value = stt++;
            worksheet.Cell(currentRow, 2).Value = hd.MaHoaDon;
            worksheet.Cell(currentRow, 3).Value = hd.MaKhachHang;
            worksheet.Cell(currentRow, 4).Value = hd.TenKhachHang;
            worksheet.Cell(currentRow, 5).Value = hd.SoDienThoai;
            worksheet.Cell(currentRow, 6).Value = $"Tháng {hd.Thang:00}/{hd.Nam}";
            worksheet.Cell(currentRow, 7).Value = hd.SoM3TieuThu;
            worksheet.Cell(currentRow, 8).Value = hd.DonGia;
            worksheet.Cell(currentRow, 9).Value = hd.ThanhTien;
            worksheet.Cell(currentRow, 10).Value = hd.TrangThaiText;

            // Định dạng tiền tệ phân cách hàng nghìn (ví dụ: 150,000)
            worksheet.Cell(currentRow, 8).Style.NumberFormat.Format = "#,##0";
            worksheet.Cell(currentRow, 9).Style.NumberFormat.Format = "#,##0";

            // Căn giữa cho STT, Kỳ HĐ, Trạng thái
            worksheet.Cell(currentRow, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            worksheet.Cell(currentRow, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            worksheet.Cell(currentRow, 10).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            currentRow++;
        }

        // Kẻ khung toàn bộ bảng nếu có dữ liệu
        if (currentRow > 5)
        {
            var dataTableRange = worksheet.Range(4, 1, currentRow - 1, headers.Length);
            dataTableRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            dataTableRange.Style.Border.OutsideBorder = XLBorderStyleValues.Medium;
        }

        // Tự động căn chỉnh độ rộng cột vừa vặn nội dung
        worksheet.Columns().AdjustToContents();

        // 4. Lưu file
        workbook.SaveAs(filePath);
    }
}
