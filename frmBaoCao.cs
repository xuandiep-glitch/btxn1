using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms; // Bắt buộc có thư viện này để dùng ReportViewer

namespace QLXetNghiem_TenBan
{
    public partial class frmBaoCao : Form
    {
        Model1 db = new Model1();
        public frmBaoCao()
        {
            InitializeComponent();
        }

        private void frmBaoCao_Load(object sender, EventArgs e)
        {

            try
            {
                // Lấy danh sách công ty từ CSDL
                cboCongTy.DataSource = db.CONGTY.ToList();
                cboCongTy.DisplayMember = "TenCty"; // Cái hiện lên (Tên)
                cboCongTy.ValueMember = "MaCty";    // Cái giá trị ẩn (Mã)

                // Refresh lại report (để trống ban đầu)
                this.reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
            }
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra xem đã chọn công ty chưa
                if (cboCongTy.SelectedValue == null) return;

                string maCty = cboCongTy.SelectedValue.ToString();
                string tenCty = cboCongTy.Text;

                // --- BƯỚC 1: LẤY DỮ LIỆU TỪ SQL ---
                var listNV = db.NHANVIEN.Where(x => x.MaCty == maCty).ToList();

                // Kiểm tra nếu không có nhân viên nào
                if (listNV.Count == 0)
                {
                    MessageBox.Show("Công ty này chưa có nhân viên nào xét nghiệm!");
                    reportViewer1.LocalReport.DataSources.Clear();
                    reportViewer1.RefreshReport();
                    return;
                }

                // --- BƯỚC 2: ĐỔ DỮ LIỆU VÀO DATASET ẢO ---
                // "dsBaoCao" là tên file .xsd bạn đã tạo (Add -> New Item -> Dataset)
                // Nếu bạn đặt tên khác (ví dụ DataSet1) thì sửa chữ dsBaoCao thành DataSet1
                dsBaoCao ds = new dsBaoCao();

                foreach (var item in listNV)
                {
                    // Tạo một dòng mới
                    var row = ds.dtKetQua.NewdtKetQuaRow();

                    // Gán dữ liệu
                    row.CCCD = item.ID;
                    row.HoTen = item.HoTen;

                    // Xử lý Logic: True là Âm tính, False là Dương tính
                    row.KetQua = (item.AmTinh == true) ? "Âm tính" : "Dương tính";

                    // Gán tên công ty (để hiện lên tiêu đề báo cáo)
                    row.TenCongTy = tenCty;

                    // Thêm dòng vào bảng
                    ds.dtKetQua.Rows.Add(row);
                }

                // --- BƯỚC 3: ĐẨY LÊN REPORT VIEWER ---
                // Chỉ định đường dẫn file báo cáo thiết kế
                // Đảm bảo file rptXetNghiem.rdlc đã được chọn "Copy always" ở Properties
                reportViewer1.LocalReport.ReportPath = "rptXetNghiem.rdlc";

                // Xóa nguồn dữ liệu cũ
                reportViewer1.LocalReport.DataSources.Clear();

                // Tạo nguồn mới
                // LƯU Ý QUAN TRỌNG: "DataSet1" là tên Dataset bạn đặt TRONG FILE THIẾT KẾ REPORT (.rdlc)
                // Bạn phải mở file .rdlc lên, nhìn cột bên trái (Report Data) xem nó tên gì.
                ReportDataSource rds = new ReportDataSource("DataSet1", ds.Tables["dtKetQua"]);

                reportViewer1.LocalReport.DataSources.Add(rds);

                // Hiển thị
                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất báo cáo: " + ex.Message);
            }
        }
    }
}
