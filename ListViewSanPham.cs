using System;
using System.Drawing;
using System.Windows.Forms;

namespace _20233801_nguyenhangiang_lab10
{
    public partial class ListViewSanPham : Form
    {
        private Label lblTieuDe;
        private Label lblMaHang;
        private Label lblTenHang;
        private Label lblDonGia;
        private Label lblSoLuong;

        private TextBox txtMaHang;
        private TextBox txtTenHang;
        private TextBox txtDonGia;
        private TextBox txtSoLuong;

        private Button btnThem;
        private Button btnXoa;
        private Button btnLamMoi;
        private Button btnDong;

        private ListView lvSanPham;

        public ListViewSanPham()
        {
            TaoGiaoDien();
            CauHinhListView();
            DangKySuKien();
        }

        private void TaoGiaoDien()
        {
            this.Text = "Bài 2 - ListView danh sách sản phẩm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(900, 560);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            lblTieuDe = new Label();
            lblTieuDe.Text = "BÀI 2 - LISTVIEW DANH SÁCH SẢN PHẨM";
            lblTieuDe.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTieuDe.AutoSize = true;
            lblTieuDe.Location = new Point(30, 25);

            lblMaHang = TaoLabel("Mã hàng:", 30, 80);
            txtMaHang = TaoTextBox(130, 76);

            lblTenHang = TaoLabel("Tên hàng:", 30, 125);
            txtTenHang = TaoTextBox(130, 121);

            lblDonGia = TaoLabel("Đơn giá:", 30, 170);
            txtDonGia = TaoTextBox(130, 166);

            lblSoLuong = TaoLabel("Số lượng:", 30, 215);
            txtSoLuong = TaoTextBox(130, 211);

            btnThem = TaoButton("Thêm sản phẩm", 30, 270, 150);
            btnXoa = TaoButton("Xóa dòng chọn", 190, 270, 140);
            btnLamMoi = TaoButton("Làm mới", 30, 320, 150);
            btnDong = TaoButton("Đóng", 190, 320, 140);

            lvSanPham = new ListView();
            lvSanPham.Location = new Point(380, 80);
            lvSanPham.Size = new Size(470, 360);
            lvSanPham.Font = new Font("Segoe UI", 10);

            this.Controls.Add(lblTieuDe);

            this.Controls.Add(lblMaHang);
            this.Controls.Add(txtMaHang);
            this.Controls.Add(lblTenHang);
            this.Controls.Add(txtTenHang);
            this.Controls.Add(lblDonGia);
            this.Controls.Add(txtDonGia);
            this.Controls.Add(lblSoLuong);
            this.Controls.Add(txtSoLuong);

            this.Controls.Add(btnThem);
            this.Controls.Add(btnXoa);
            this.Controls.Add(btnLamMoi);
            this.Controls.Add(btnDong);

            this.Controls.Add(lvSanPham);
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
            txt.Size = new Size(200, 28);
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
            lvSanPham.View = View.Details;
            lvSanPham.FullRowSelect = true;
            lvSanPham.GridLines = true;

            lvSanPham.Columns.Add("Mã hàng", 90);
            lvSanPham.Columns.Add("Tên hàng", 170);
            lvSanPham.Columns.Add("Đơn giá", 100);
            lvSanPham.Columns.Add("Số lượng", 90);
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
            if (txtMaHang.Text.Trim() == "" ||
                txtTenHang.Text.Trim() == "" ||
                txtDonGia.Text.Trim() == "" ||
                txtSoLuong.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin sản phẩm.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtDonGia.Text, out double donGia) || donGia <= 0)
            {
                MessageBox.Show("Đơn giá phải là số lớn hơn 0.",
                    "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDonGia.Focus();
                return;
            }

            if (!int.TryParse(txtSoLuong.Text, out int soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên lớn hơn 0.",
                    "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSoLuong.Focus();
                return;
            }

            string[] dong =
            {
                txtMaHang.Text.Trim(),
                txtTenHang.Text.Trim(),
                donGia.ToString("N0"),
                soLuong.ToString()
            };

            ListViewItem item = new ListViewItem(dong);
            lvSanPham.Items.Add(item);

            XoaDuLieuNhap();
            txtMaHang.Focus();
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (lvSanPham.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa sản phẩm đang chọn không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                lvSanPham.Items.Remove(lvSanPham.SelectedItems[0]);
            }
        }

        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            XoaDuLieuNhap();
        }

        private void BtnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void XoaDuLieuNhap()
        {
            txtMaHang.Clear();
            txtTenHang.Clear();
            txtDonGia.Clear();
            txtSoLuong.Clear();
        }
    }
}