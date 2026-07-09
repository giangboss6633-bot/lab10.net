using System;
using System.Drawing;
using System.Windows.Forms;

namespace _20233801_nguyenhangiang_lab10
{
    public partial class ImageListListView : Form
    {
        private Label lblTieuDe;
        private Label lblTenSanPham;
        private Label lblLoaiSanPham;

        private TextBox txtTenSanPham;
        private ComboBox cboLoaiSanPham;

        private Button btnThem;
        private Button btnXoa;
        private Button btnDong;

        private ListView lvSanPham;
        private ImageList imageListSanPham;

        public ImageListListView()
        {
            TaoGiaoDien();
            TaoImageList();
            CauHinhListView();
            DangKySuKien();
        }

        private void TaoGiaoDien()
        {
            this.Text = "Bài 3 - Kết hợp ImageList với ListView";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(900, 560);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            lblTieuDe = new Label();
            lblTieuDe.Text = "BÀI 3 - KẾT HỢP IMAGELIST VỚI LISTVIEW";
            lblTieuDe.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTieuDe.AutoSize = true;
            lblTieuDe.Location = new Point(30, 25);

            lblTenSanPham = TaoLabel("Tên sản phẩm:", 30, 90);
            txtTenSanPham = TaoTextBox(160, 86);

            lblLoaiSanPham = TaoLabel("Loại icon:", 30, 140);
            cboLoaiSanPham = new ComboBox();
            cboLoaiSanPham.Font = new Font("Segoe UI", 10);
            cboLoaiSanPham.Location = new Point(160, 136);
            cboLoaiSanPham.Size = new Size(220, 28);
            cboLoaiSanPham.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiSanPham.Items.Add("Sách");
            cboLoaiSanPham.Items.Add("Bút");
            cboLoaiSanPham.Items.Add("Máy tính");
            cboLoaiSanPham.SelectedIndex = 0;

            btnThem = TaoButton("Thêm sản phẩm", 30, 200, 160);
            btnXoa = TaoButton("Xóa dòng chọn", 210, 200, 160);
            btnDong = TaoButton("Đóng", 120, 255, 160);

            lvSanPham = new ListView();
            lvSanPham.Location = new Point(430, 90);
            lvSanPham.Size = new Size(400, 360);
            lvSanPham.Font = new Font("Segoe UI", 10);

            this.Controls.Add(lblTieuDe);
            this.Controls.Add(lblTenSanPham);
            this.Controls.Add(txtTenSanPham);
            this.Controls.Add(lblLoaiSanPham);
            this.Controls.Add(cboLoaiSanPham);
            this.Controls.Add(btnThem);
            this.Controls.Add(btnXoa);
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
            txt.Size = new Size(220, 28);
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

        private void TaoImageList()
        {
            imageListSanPham = new ImageList();
            imageListSanPham.ImageSize = new Size(32, 32);
            imageListSanPham.ColorDepth = ColorDepth.Depth32Bit;

            imageListSanPham.Images.Add(TaoIcon(Color.SteelBlue, "S"));
            imageListSanPham.Images.Add(TaoIcon(Color.SeaGreen, "B"));
            imageListSanPham.Images.Add(TaoIcon(Color.OrangeRed, "M"));
        }

        private Bitmap TaoIcon(Color mauNen, string chu)
        {
            Bitmap bmp = new Bitmap(32, 32);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);

                using (SolidBrush brush = new SolidBrush(mauNen))
                {
                    g.FillEllipse(brush, 2, 2, 28, 28);
                }

                using (Font font = new Font("Segoe UI", 12, FontStyle.Bold))
                using (SolidBrush brushText = new SolidBrush(Color.White))
                {
                    StringFormat sf = new StringFormat();
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;

                    g.DrawString(chu, font, brushText, new RectangleF(0, 0, 32, 32), sf);
                }
            }

            return bmp;
        }

        private void CauHinhListView()
        {
            lvSanPham.View = View.Details;
            lvSanPham.FullRowSelect = true;
            lvSanPham.GridLines = true;
            lvSanPham.SmallImageList = imageListSanPham;

            lvSanPham.Columns.Add("Tên sản phẩm", 220);
            lvSanPham.Columns.Add("Loại icon", 140);
        }

        private void DangKySuKien()
        {
            btnThem.Click += BtnThem_Click;
            btnXoa.Click += BtnXoa_Click;
            btnDong.Click += BtnDong_Click;
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (txtTenSanPham.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenSanPham.Focus();
                return;
            }

            ListViewItem item = new ListViewItem(txtTenSanPham.Text.Trim());
            item.ImageIndex = cboLoaiSanPham.SelectedIndex;
            item.SubItems.Add(cboLoaiSanPham.Text);

            lvSanPham.Items.Add(item);

            txtTenSanPham.Clear();
            txtTenSanPham.Focus();
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (lvSanPham.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            lvSanPham.Items.Remove(lvSanPham.SelectedItems[0]);
        }

        private void BtnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}