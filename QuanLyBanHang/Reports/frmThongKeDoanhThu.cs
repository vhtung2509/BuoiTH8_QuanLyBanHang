using Microsoft.Reporting.WinForms;
using QuanLyBanHang.Data;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBanHang.Reports
{
    public partial class frmThongKeDoanhThu : Form
    {
        QLBHDbContext context = new QLBHDbContext();
        QLBHDataSet.DoanhThuDataTable doanhThuDataTable = new QLBHDataSet.DoanhThuDataTable();

        string reportsFolder = Application.StartupPath
            .Replace("bin\\Debug\\net8.0-windows", "Reports");

        public frmThongKeDoanhThu()
        {
            InitializeComponent();
        }

        private void frmThongKeDoanhThu_Load(object sender, EventArgs e)
        {
            // 1. Lấy dữ liệu (FIX INT16 TẠI ĐÂY)
            var danhSachDoanhThu = context.HoaDon
                .Select(r => new
                {
                    MaHD = (int)r.ID, // 🔥 ép về Int32

                    NgayLap = r.NgayLap,

                    TenKhachHang = r.KhachHang.HoVaTen ?? "",

                    // 🔥 FIX CHÍNH: ép kiểu trong SUM
                    TongTien = (int)r.HoaDon_ChiTiet
                        .Sum(ct => (int)(ct.SoLuongBan * ct.DonGiaBan))
                })
                .ToList();

            // 2. Đổ vào DataTable
            doanhThuDataTable.Clear();

            foreach (var row in danhSachDoanhThu)
            {
                doanhThuDataTable.AddDoanhThuRow(
                    Convert.ToInt32(row.MaHD),          //ép lại lần nữa cho chắc
                    row.NgayLap,
                    row.TenKhachHang ?? "",
                    Convert.ToInt32(row.TongTien)       //ép lại lần nữa
                );
            }

            // 3. Đổ lên Report
            ReportDataSource reportDataSource = new ReportDataSource();
            reportDataSource.Name = "DoanhThu";
            reportDataSource.Value = doanhThuDataTable;

            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.DataSources.Add(reportDataSource);

            reportViewer.LocalReport.ReportPath =
                Path.Combine(reportsFolder, "rptThongKeDoanhThu.rdlc");

            // 4. Hiển thị
            reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer.ZoomMode = ZoomMode.Percent;
            reportViewer.ZoomPercent = 100;

            reportViewer.RefreshReport();
        }
    }
}