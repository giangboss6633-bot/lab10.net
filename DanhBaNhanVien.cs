using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace _20233801_nguyenhangiang_lab10
{
    public partial class DanhBaNhanVien : Form
    {
        private Label lblTieuDe, lblPhongBan;
        private ComboBox cboPhongBan;
        private DataGridView dgvNhanVien;
        private Button btnDong;

        private DataTable bangNhanVien;

        public DanhBaNhanVien()
        {
            TaoGiaoDien();
            TaoBangNhanVien();
            DoDuLieuPhongBan();
            DangKySuKien();
        }

        private void TaoGiaoDien()
        {
            this.Text = "Bài 10 - Danh bạ nhân viên bằng DataGridView";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1000, 600);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            lblTieuDe = new Label();
            lblTieuDe.Text = "BÀI 10 - DANH BẠ NHÂN VIÊN BẰNG DATAGRIDVIEW";
            lblTieuDe.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTieuDe.AutoSize = true;
            lblTieuDe.Location = new Point(30, 25);

            lblPhongBan = new Label();
            lblPhongBan.Text = "Lọc theo phòng ban:";
            lblPhongBan.Font = new Font("Segoe UI", 10);
            lblPhongBan.AutoSize = true;
            lblPhongBan.Location = new Point(30, 85);

            cboPhongBan = new ComboBox();
            cboPhongBan.Font = new Font("Segoe UI", 10);
            cboPhongBan.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPhongBan.Location = new Point(180, 81);
            cboPhongBan.Size = new Size(220, 28);

            dgvNhanVien = new DataGridView();
            dgvNhanVien.Location = new Point(30, 130);
            dgvNhanVien.Size = new Size(920, 360);
            dgvNhanVien.Font = new Font("Segoe UI", 10);
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhanVien.MultiSelect = false;
            dgvNhanVien.ReadOnly = true;
            dgvNhanVien.AllowUserToAddRows = false;

            btnDong = new Button();
            btnDong.Text = "Đóng";
            btnDong.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnDong.Size = new Size(120, 38);
            btnDong.Location = new Point(830, 510);

            this.Controls.Add(lblTieuDe);
            this.Controls.Add(lblPhongBan);
            this.Controls.Add(cboPhongBan);
            this.Controls.Add(dgvNhanVien);
            this.Controls.Add(btnDong);
        }

        private void TaoBangNhanVien()
        {
            bangNhanVien = new DataTable();

            bangNhanVien.Columns.Add("MaNV");
            bangNhanVien.Columns.Add("HoTen");
            bangNhanVien.Columns.Add("PhongBan");
            bangNhanVien.Columns.Add("ChucVu");
            bangNhanVien.Columns.Add("Email");
            bangNhanVien.Columns.Add("SoDienThoai");

            bangNhanVien.Rows.Add("NV01", "Nguyễn Văn An", "Kế toán", "Nhân viên", "an@congty.com", "0987654321");
            bangNhanVien.Rows.Add("NV02", "Trần Thị Bình", "Nhân sự", "Trưởng phòng", "binh@congty.com", "0977123456");
            bangNhanVien.Rows.Add("NV03", "Lê Văn Cường", "IT", "Lập trình viên", "cuong@congty.com", "0966123456");
            bangNhanVien.Rows.Add("NV04", "Phạm Thị Dung", "Kinh doanh", "Nhân viên", "dung@congty.com", "0955123456");
            bangNhanVien.Rows.Add("NV05", "Hoàng Văn Em", "IT", "Quản trị hệ thống", "em@congty.com", "0944123456");
            bangNhanVien.Rows.Add("NV06", "Đỗ Thị Giang", "Kế toán", "Kế toán trưởng", "giang@congty.com", "0933123456");
            bangNhanVien.Rows.Add("NV07", "Bùi Văn Hải", "Nhân sự", "Nhân viên", "hai@congty.com", "0922123456");
            bangNhanVien.Rows.Add("NV08", "Vũ Thị Hạnh", "Kinh doanh", "Trưởng nhóm", "hanh@congty.com", "0911123456");
            bangNhanVien.Rows.Add("NV09", "Ngô Văn Khánh", "IT", "Tester", "khanh@congty.com", "0900123456");
            bangNhanVien.Rows.Add("NV10", "Mai Thị Lan", "Marketing", "Nhân viên", "lan@congty.com", "0899123456");

            dgvNhanVien.DataSource = bangNhanVien;

            dgvNhanVien.Columns["MaNV"].HeaderText = "Mã NV";
            dgvNhanVien.Columns["HoTen"].HeaderText = "Họ tên";
            dgvNhanVien.Columns["PhongBan"].HeaderText = "Phòng ban";
            dgvNhanVien.Columns["ChucVu"].HeaderText = "Chức vụ";
            dgvNhanVien.Columns["Email"].HeaderText = "Email";
            dgvNhanVien.Columns["SoDienThoai"].HeaderText = "Số điện thoại";
        }

        private void DoDuLieuPhongBan()
        {
            cboPhongBan.Items.Add("Tất cả");
            cboPhongBan.Items.Add("Kế toán");
            cboPhongBan.Items.Add("Nhân sự");
            cboPhongBan.Items.Add("IT");
            cboPhongBan.Items.Add("Kinh doanh");
            cboPhongBan.Items.Add("Marketing");

            cboPhongBan.SelectedIndex = 0;
        }

        private void DangKySuKien()
        {
            cboPhongBan.SelectedIndexChanged += CboPhongBan_SelectedIndexChanged;
            btnDong.Click += BtnDong_Click;
        }

        private void CboPhongBan_SelectedIndexChanged(object sender, EventArgs e)
        {
            string phongBan = cboPhongBan.Text;

            if (phongBan == "Tất cả")
            {
                bangNhanVien.DefaultView.RowFilter = "";
            }
            else
            {
                bangNhanVien.DefaultView.RowFilter = $"PhongBan = '{phongBan}'";
            }
        }

        private void BtnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}