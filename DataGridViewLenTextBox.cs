using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace _20233801_nguyenhangiang_lab10
{
    public partial class DataGridViewLenTextBox : Form
    {
        private Label lblTieuDe;
        private Label lblMaSV;
        private Label lblHoTen;
        private Label lblLop;
        private Label lblDiemTB;

        private TextBox txtMaSV;
        private TextBox txtHoTen;
        private TextBox txtLop;
        private TextBox txtDiemTB;

        private DataGridView dgvSinhVien;
        private Button btnDong;

        public DataGridViewLenTextBox()
        {
            TaoGiaoDien();
            DangKySuKien();
            HienThiDuLieu();
        }

        private void TaoGiaoDien()
        {
            this.Text = "Bài 5 - Chọn dòng DataGridView đưa lên TextBox";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(920, 560);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            lblTieuDe = new Label();
            lblTieuDe.Text = "BÀI 5 - CHỌN DÒNG DATAGRIDVIEW VÀ ĐƯA DỮ LIỆU LÊN TEXTBOX";
            lblTieuDe.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblTieuDe.AutoSize = true;
            lblTieuDe.Location = new Point(30, 25);

            dgvSinhVien = new DataGridView();
            dgvSinhVien.Location = new Point(30, 80);
            dgvSinhVien.Size = new Size(530, 350);
            dgvSinhVien.Font = new Font("Segoe UI", 10);
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.AllowUserToAddRows = false;

            lblMaSV = TaoLabel("Mã sinh viên:", 600, 90);
            txtMaSV = TaoTextBox(710, 86);

            lblHoTen = TaoLabel("Họ tên:", 600, 140);
            txtHoTen = TaoTextBox(710, 136);

            lblLop = TaoLabel("Lớp:", 600, 190);
            txtLop = TaoTextBox(710, 186);

            lblDiemTB = TaoLabel("Điểm TB:", 600, 240);
            txtDiemTB = TaoTextBox(710, 236);

            btnDong = new Button();
            btnDong.Text = "Đóng";
            btnDong.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnDong.Size = new Size(130, 38);
            btnDong.Location = new Point(710, 310);

            this.Controls.Add(lblTieuDe);
            this.Controls.Add(dgvSinhVien);

            this.Controls.Add(lblMaSV);
            this.Controls.Add(txtMaSV);
            this.Controls.Add(lblHoTen);
            this.Controls.Add(txtHoTen);
            this.Controls.Add(lblLop);
            this.Controls.Add(txtLop);
            this.Controls.Add(lblDiemTB);
            this.Controls.Add(txtDiemTB);

            this.Controls.Add(btnDong);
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
            txt.Size = new Size(160, 28);
            txt.Location = new Point(x, y);
            txt.ReadOnly = true;
            return txt;
        }

        private void DangKySuKien()
        {
            dgvSinhVien.CellClick += DgvSinhVien_CellClick;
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

            dgvSinhVien.Columns["MaSV"].HeaderText = "Mã SV";
            dgvSinhVien.Columns["HoTen"].HeaderText = "Họ tên";
            dgvSinhVien.Columns["Lop"].HeaderText = "Lớp";
            dgvSinhVien.Columns["DiemTB"].HeaderText = "Điểm TB";
        }

        private void DgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvSinhVien.Rows[e.RowIndex];

            txtMaSV.Text = row.Cells["MaSV"].Value.ToString();
            txtHoTen.Text = row.Cells["HoTen"].Value.ToString();
            txtLop.Text = row.Cells["Lop"].Value.ToString();
            txtDiemTB.Text = row.Cells["DiemTB"].Value.ToString();
        }

        private void BtnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}       