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

        // Dùng duy nhất 1 bảng này cho cả Load và Lọc
        QLBHDataSet.DoanhThuDataTable doanhThuDataTable = new QLBHDataSet.DoanhThuDataTable();

        string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net8.0-windows", "Reports");

        public frmThongKeDoanhThu()
        {
            InitializeComponent();
        }
        private void frmThongKeDoanhThu_Load(object sender, EventArgs e)
        {
            var danhSachDoanhThu = context.HoaDon
                .Select(r => new
                {
                    MaHD = (int)r.ID,
                    NgayLap = r.NgayLap,
                    TenKhachHang = r.KhachHang.HoVaTen ?? "",
                    TongTien = (int)r.HoaDon_ChiTiet.Sum(ct => (int)(ct.SoLuongBan * ct.DonGiaBan))
                })
                .ToList();

            doanhThuDataTable.Clear();

            foreach (var row in danhSachDoanhThu)
            {
                doanhThuDataTable.AddDoanhThuRow(
                    Convert.ToInt32(row.MaHD),
                    row.NgayLap,
                    row.TenKhachHang ?? "",
                    Convert.ToInt32(row.TongTien)
                );
            }

            ReportDataSource reportDataSource = new ReportDataSource();
            reportDataSource.Name = "DoanhThu"; // Tên dataset trong file .rdlc
            reportDataSource.Value = doanhThuDataTable;

            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.DataSources.Add(reportDataSource);

            reportViewer.LocalReport.ReportPath = Path.Combine(reportsFolder, "rptThongKeDoanhThu.rdlc");

            ReportParameter reportParameter = new ReportParameter("MoTaKetQuaHienThi", "(Tất cả thời gian)");
            reportViewer.LocalReport.SetParameters(reportParameter);

            reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer.ZoomMode = ZoomMode.Percent;
            reportViewer.ZoomPercent = 100;

            reportViewer.RefreshReport();
        }
        private void btnLocKetQua_Click(object sender, EventArgs e)
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1).AddSeconds(-1);

            // Bê nguyên xi logic lấy dữ liệu bên trên xuống, chỉ chèn thêm lệnh .Where lọc ngày
            var danhSachDoanhThu = context.HoaDon
                .Where(r => r.NgayLap >= tuNgay && r.NgayLap <= denNgay)
                .Select(r => new
                {
                    MaHD = (int)r.ID,
                    NgayLap = r.NgayLap,
                    TenKhachHang = r.KhachHang.HoVaTen ?? "",
                    TongTien = (int)r.HoaDon_ChiTiet.Sum(ct => (int)(ct.SoLuongBan * ct.DonGiaBan))
                }).ToList();

            doanhThuDataTable.Clear();
            foreach (var row in danhSachDoanhThu)
            {
                doanhThuDataTable.AddDoanhThuRow(
                    Convert.ToInt32(row.MaHD),
                    row.NgayLap,
                    row.TenKhachHang ?? "",
                    Convert.ToInt32(row.TongTien)
                );
            }

            ReportDataSource reportDataSource = new ReportDataSource();
            reportDataSource.Name = "DoanhThu";
            reportDataSource.Value = doanhThuDataTable;

            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.DataSources.Add(reportDataSource);
            reportViewer.LocalReport.ReportPath = Path.Combine(reportsFolder, "rptThongKeDoanhThu.rdlc");

            ReportParameter reportParameter = new ReportParameter("MoTaKetQuaHienThi", "Từ ngày " + dtpTuNgay.Text + " - Đến ngày: " + dtpDenNgay.Text);
            reportViewer.LocalReport.SetParameters(reportParameter);

            reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer.ZoomMode = ZoomMode.Percent;
            reportViewer.ZoomPercent = 100;

            reportViewer.RefreshReport();
        }

        private void btnHienTatCa_Click(object sender, EventArgs e)
        {
            frmThongKeDoanhThu_Load(sender, e);
        }
    }
}