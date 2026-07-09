using System;
using System.Drawing;
using System.Windows.Forms;

namespace _20233801_nguyenhangiang_lab10
{
    public partial class ListViewQuanLyLopHoc : Form
    {
        private Label lblTieuDe;
        private Label lblMaSV;
        private Label lblHoTen;
        private Label lblLop;
        private Label lblEmail;
        private Label lblSoDienThoai;

        private TextBox txtMaSV;
        private TextBox txtHoTen;
        private TextBox txtLop;
        private TextBox txtEmail;
        private TextBox txtSoDienThoai;

        private Button btnThem;
        private Button btnXoa;
        private Button btnChiTiet;
        private Button btnLamMoi;
        private Button btnDong;

        private ListView lvSinhVien;

        public ListViewQuanLyLopHoc()
        {
            TaoGiaoDien();
            CauHinhListView();
            DangKySuKien();
            TaoDuLieuMau();
        }

        private void TaoGiaoDien()
        {
            this.Text = "Bài 7 - Quản lý lớp học bằng ListView";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1050, 600);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            lblTieuDe = new Label();
            lblTieuDe.Text = "BÀI 7 - QUẢN LÝ LỚP HỌC BẰNG LISTVIEW";
            lblTieuDe.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTieuDe.AutoSize = true;
            lblTieuDe.Location = new Point(30, 25);

            lblMaSV = TaoLabel("Mã SV:", 30, 85);
            txtMaSV = TaoTextBox(150, 81);

            lblHoTen = TaoLabel("Họ tên:", 30, 130);
            txtHoTen = TaoTextBox(150, 126);

            lblLop = TaoLabel("Lớp:", 30, 175);
            txtLop = TaoTextBox(150, 171);

            lblEmail = TaoLabel("Email:", 30, 220);
            txtEmail = TaoTextBox(150, 216);

            lblSoDienThoai = TaoLabel("Số điện thoại:", 30, 265);
            txtSoDienThoai = TaoTextBox(150, 261);

            btnThem = TaoButton("Thêm", 30, 325, 120);
            btnXoa = TaoButton("Xóa", 165, 325, 120);
            btnChiTiet = TaoButton("Xem chi tiết", 30, 375, 255);
            btnLamMoi = TaoButton("Làm mới", 30, 425, 120);
            btnDong = TaoButton("Đóng", 165, 425, 120);

            lvSinhVien = new ListView();
            lvSinhVien.Location = new Point(330, 85);
            lvSinhVien.Size = new Size(680, 390);
            lvSinhVien.Font = new Font("Segoe UI", 10);

            this.Controls.Add(lblTieuDe);

            this.Controls.Add(lblMaSV);
            this.Controls.Add(txtMaSV);
            this.Controls.Add(lblHoTen);
            this.Controls.Add(txtHoTen);
            this.Controls.Add(lblLop);
            this.Controls.Add(txtLop);
            this.Controls.Add(lblEmail);
            this.Controls.Add(txtEmail);
            this.Controls.Add(lblSoDienThoai);
            this.Controls.Add(txtSoDienThoai);

            this.Controls.Add(btnThem);
            this.Controls.Add(btnXoa);
            this.Controls.Add(btnChiTiet);
            this.Controls.Add(btnLamMoi);
            this.Controls.Add(btnDong);

            this.Controls.Add(lvSinhVien);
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

        private void CauHinhListView()
        {
            lvSinhVien.View = View.Details;
            lvSinhVien.FullRowSelect = true;
            lvSinhVien.GridLines = true;

            lvSinhVien.Columns.Add("Mã SV", 90);
            lvSinhVien.Columns.Add("Họ tên", 160);
            lvSinhVien.Columns.Add("Lớp", 100);
            lvSinhVien.Columns.Add("Email", 190);
            lvSinhVien.Columns.Add("Số điện thoại", 130);
        }

        private void TaoDuLieuMau()
        {
            ThemDong("SV01", "Nguyễn Văn A", "K11.CNTT", "vana@gmail.com", "0987654321");
            ThemDong("SV02", "Trần Thị B", "K11.CNTT", "thib@gmail.com", "0977123456");
            ThemDong("SV03", "Lê Văn C", "K12.CNTT", "vanc@gmail.com", "0966123456");
        }

        private void DangKySuKien()
        {
            btnThem.Click += BtnThem_Click;
            btnXoa.Click += BtnXoa_Click;
            btnChiTiet.Click += BtnChiTiet_Click;
            btnLamMoi.Click += BtnLamMoi_Click;
            btnDong.Click += BtnDong_Click;
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (txtMaSV.Text.Trim() == "" ||
                txtHoTen.Text.Trim() == "" ||
                txtLop.Text.Trim() == "" ||
                txtEmail.Text.Trim() == "" ||
                txtSoDienThoai.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin sinh viên.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ThemDong(
                txtMaSV.Text.Trim(),
                txtHoTen.Text.Trim(),
                txtLop.Text.Trim(),
                txtEmail.Text.Trim(),
                txtSoDienThoai.Text.Trim()
            );

            LamMoiNhap();
        }

        private void ThemDong(string maSV, string hoTen, string lop, string email, string soDienThoai)
        {
            string[] dong = { maSV, hoTen, lop, email, soDienThoai };
            ListViewItem item = new ListViewItem(dong);
            lvSinhVien.Items.Add(item);
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (lvSinhVien.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            lvSinhVien.Items.Remove(lvSinhVien.SelectedItems[0]);
        }

        private void BtnChiTiet_Click(object sender, EventArgs e)
        {
            if (lvSinhVien.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xem chi tiết.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ListViewItem item = lvSinhVien.SelectedItems[0];

            string thongTin =
                "Mã sinh viên: " + item.SubItems[0].Text + "\n" +
                "Họ tên: " + item.SubItems[1].Text + "\n" +
                "Lớp: " + item.SubItems[2].Text + "\n" +
                "Email: " + item.SubItems[3].Text + "\n" +
                "Số điện thoại: " + item.SubItems[4].Text;

            MessageBox.Show(thongTin, "Chi tiết sinh viên",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            txtLop.Clear();
            txtEmail.Clear();
            txtSoDienThoai.Clear();
            txtMaSV.Focus();
        }
    }
}