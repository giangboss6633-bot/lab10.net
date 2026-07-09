using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace _20233801_nguyenhangiang_lab10
{
    public partial class DataGridViewSinhVien : Form
    {
        private Label lblTieuDe;
        private DataGridView dgvSinhVien;
        private Button btnTaiDuLieu;
        private Button btnDong;

        public DataGridViewSinhVien()
        {
            TaoGiaoDien();
            DangKySuKien();
            HienThiDuLieu();
        }

        private void TaoGiaoDien()
        {
            this.Text = "Bài 4 - DataGridView danh sách sinh viên";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(850, 520);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            lblTieuDe = new Label();
            lblTieuDe.Text = "BÀI 4 - HIỂN THỊ DANH SÁCH SINH VIÊN TRÊN DATAGRIDVIEW";
            lblTieuDe.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblTieuDe.AutoSize = true;
            lblTieuDe.Location = new Point(30, 25);

            dgvSinhVien = new DataGridView();
            dgvSinhVien.Location = new Point(30, 80);
            dgvSinhVien.Size = new Size(780, 330);
            dgvSinhVien.Font = new Font("Segoe UI", 10);
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.AllowUserToAddRows = false;

            btnTaiDuLieu = new Button();
            btnTaiDuLieu.Text = "Tải lại dữ liệu";
            btnTaiDuLieu.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnTaiDuLieu.Size = new Size(140, 38);
            btnTaiDuLieu.Location = new Point(530, 425);

            btnDong = new Button();
            btnDong.Text = "Đóng";
            btnDong.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnDong.Size = new Size(120, 38);
            btnDong.Location = new Point(690, 425);

            this.Controls.Add(lblTieuDe);
            this.Controls.Add(dgvSinhVien);
            this.Controls.Add(btnTaiDuLieu);
            this.Controls.Add(btnDong);
        }

        private void DangKySuKien()
        {
            btnTaiDuLieu.Click += BtnTaiDuLieu_Click;
            btnDong.Click += BtnDong_Click;
        }

        private DataTable TaoBangSinhVien()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("MaSV");
            dt.Columns.Add("HoTen");
            dt.Columns.Add("Lop");
            dt.Columns.Add("DiemTB", typeof(double));

            dt.Rows.Add("SV01", "Nguyễn Văn A", "K11.CNTT", 8.2);
            dt.Rows.Add("SV02", "Trần Thị B", "K11.CNTT", 7.5);
            dt.Rows.Add("SV03", "Lê Văn C", "K12.CNTT", 6.8);
            dt.Rows.Add("SV04", "Phạm Thị D", "K12.CNTT", 8.9);
            dt.Rows.Add("SV05", "Hoàng Văn E", "K13.CNTT", 7.2);

            return dt;
        }

        private void HienThiDuLieu()
        {
            dgvSinhVien.DataSource = TaoBangSinhVien();

            dgvSinhVien.Columns["MaSV"].HeaderText = "Mã sinh viên";
            dgvSinhVien.Columns["HoTen"].HeaderText = "Họ tên";
            dgvSinhVien.Columns["Lop"].HeaderText = "Lớp";
            dgvSinhVien.Columns["DiemTB"].HeaderText = "Điểm TB";
        }

        private void BtnTaiDuLieu_Click(object sender, EventArgs e)
        {
            HienThiDuLieu();
        }

        private void BtnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}