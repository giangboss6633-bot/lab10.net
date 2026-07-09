using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace _20233801_nguyenhangiang_lab10
{
    public partial class DataGridViewQuanLyDiem : Form
    {
        private Label lblTieuDe, lblMaSV, lblHoTen, lblCC, lblGK, lblCK;
        private TextBox txtMaSV, txtHoTen, txtCC, txtGK, txtCK;
        private Button btnThem, btnXoa, btnLamMoi, btnDong;
        private DataGridView dgvDiem;
        private DataTable bangDiem;

        public DataGridViewQuanLyDiem()
        {
            TaoGiaoDien();
            TaoBangDiem();
            DangKySuKien();
        }

        private void TaoGiaoDien()
        {
            this.Text = "Bài 8 - DataGridView quản lý điểm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1100, 620);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            lblTieuDe = new Label();
            lblTieuDe.Text = "BÀI 8 - DATAGRIDVIEW QUẢN LÝ ĐIỂM SINH VIÊN";
            lblTieuDe.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTieuDe.AutoSize = true;
            lblTieuDe.Location = new Point(30, 25);

            lblMaSV = TaoLabel("Mã SV:", 30, 90);
            txtMaSV = TaoTextBox(150, 86);

            lblHoTen = TaoLabel("Họ tên:", 30, 135);
            txtHoTen = TaoTextBox(150, 131);

            lblCC = TaoLabel("Chuyên cần:", 30, 180);
            txtCC = TaoTextBox(150, 176);

            lblGK = TaoLabel("Giữa kỳ:", 30, 225);
            txtGK = TaoTextBox(150, 221);

            lblCK = TaoLabel("Cuối kỳ:", 30, 270);
            txtCK = TaoTextBox(150, 266);

            btnThem = TaoButton("Thêm điểm", 30, 330, 125);
            btnXoa = TaoButton("Xóa dòng", 170, 330, 125);
            btnLamMoi = TaoButton("Làm mới", 30, 385, 125);
            btnDong = TaoButton("Đóng", 170, 385, 125);

            dgvDiem = new DataGridView();
            dgvDiem.Location = new Point(330, 90);
            dgvDiem.Size = new Size(720, 420);
            dgvDiem.Font = new Font("Segoe UI", 10);
            dgvDiem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDiem.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDiem.MultiSelect = false;
            dgvDiem.ReadOnly = true;
            dgvDiem.AllowUserToAddRows = false;

            this.Controls.Add(lblTieuDe);
            this.Controls.Add(lblMaSV);
            this.Controls.Add(txtMaSV);
            this.Controls.Add(lblHoTen);
            this.Controls.Add(txtHoTen);
            this.Controls.Add(lblCC);
            this.Controls.Add(txtCC);
            this.Controls.Add(lblGK);
            this.Controls.Add(txtGK);
            this.Controls.Add(lblCK);
            this.Controls.Add(txtCK);
            this.Controls.Add(btnThem);
            this.Controls.Add(btnXoa);
            this.Controls.Add(btnLamMoi);
            this.Controls.Add(btnDong);
            this.Controls.Add(dgvDiem);
        }

        private Label TaoLabel(string text, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Font = new Font("Segoe UI", 10);
            lbl.AutoSize = true;
            lbl.Location = new Point(x, y);
            return lbl;
        }

        private TextBox TaoTextBox(int x, int y)
        {
            TextBox txt = new TextBox();
            txt.Font = new Font("Segoe UI", 10);
            txt.Size = new Size(150, 28);
            txt.Location = new Point(x, y);
            return txt;
        }

        private Button TaoButton(string text, int x, int y, int width)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn.Size = new Size(width, 38);
            btn.Location = new Point(x, y);
            return btn;
        }

        private void TaoBangDiem()
        {
            bangDiem = new DataTable();

            bangDiem.Columns.Add("MaSV");
            bangDiem.Columns.Add("HoTen");
            bangDiem.Columns.Add("DiemCC", typeof(double));
            bangDiem.Columns.Add("DiemGK", typeof(double));
            bangDiem.Columns.Add("DiemCK", typeof(double));
            bangDiem.Columns.Add("DiemTongKet", typeof(double));
            bangDiem.Columns.Add("XepLoai");

            dgvDiem.DataSource = bangDiem;

            dgvDiem.Columns["MaSV"].HeaderText = "Mã SV";
            dgvDiem.Columns["HoTen"].HeaderText = "Họ tên";
            dgvDiem.Columns["DiemCC"].HeaderText = "Chuyên cần";
            dgvDiem.Columns["DiemGK"].HeaderText = "Giữa kỳ";
            dgvDiem.Columns["DiemCK"].HeaderText = "Cuối kỳ";
            dgvDiem.Columns["DiemTongKet"].HeaderText = "Tổng kết";
            dgvDiem.Columns["XepLoai"].HeaderText = "Phân loại";

            ThemDuLieuMau();
        }

        private void ThemDuLieuMau()
        {
            ThemDong("SV01", "Nguyễn Văn A", 8, 7, 8);
            ThemDong("SV02", "Trần Thị B", 6, 5, 4);
            ThemDong("SV03", "Lê Văn C", 9, 8, 9);
        }

        private void DangKySuKien()
        {
            btnThem.Click += BtnThem_Click;
            btnXoa.Click += BtnXoa_Click;
            btnLamMoi.Click += BtnLamMoi_Click;
            btnDong.Click += BtnDong_Click;
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (txtMaSV.Text.Trim() == "" ||
                txtHoTen.Text.Trim() == "" ||
                txtCC.Text.Trim() == "" ||
                txtGK.Text.Trim() == "" ||
                txtCK.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!KiemTraDiem(txtCC.Text, out double diemCC) ||
                !KiemTraDiem(txtGK.Text, out double diemGK) ||
                !KiemTraDiem(txtCK.Text, out double diemCK))
            {
                MessageBox.Show("Điểm phải là số từ 0 đến 10.",
                    "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ThemDong(
                txtMaSV.Text.Trim(),
                txtHoTen.Text.Trim(),
                diemCC,
                diemGK,
                diemCK
            );

            LamMoiNhap();
        }

        private bool KiemTraDiem(string text, out double diem)
        {
            return double.TryParse(text, out diem) && diem >= 0 && diem <= 10;
        }

        private void ThemDong(string maSV, string hoTen, double diemCC, double diemGK, double diemCK)
        {
            double diemTongKet = diemCC * 0.1 + diemGK * 0.3 + diemCK * 0.6;
            diemTongKet = Math.Round(diemTongKet, 2);

            string xepLoai = diemTongKet >= 5 ? "Đạt" : "Không đạt";

            bangDiem.Rows.Add(maSV, hoTen, diemCC, diemGK, diemCK, diemTongKet, xepLoai);
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (dgvDiem.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            dgvDiem.Rows.RemoveAt(dgvDiem.CurrentRow.Index);
        }

        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiNhap();
        }

        private void BtnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LamMoiNhap()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtCC.Clear();
            txtGK.Clear();
            txtCK.Clear();
            txtMaSV.Focus();
        }
    }
}