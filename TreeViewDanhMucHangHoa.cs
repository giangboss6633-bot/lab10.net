using System;
using System.Drawing;
using System.Windows.Forms;

namespace _20233801_nguyenhangiang_lab10
{
    public partial class TreeViewDanhMucHangHoa : Form
    {
        private Label lblTieuDe;
        private Label lblTenNode;
        private TextBox txtTenNode;

        private TreeView tvHangHoa;
        private Button btnThem;
        private Button btnXoa;
        private Button btnDong;

        public TreeViewDanhMucHangHoa()
        {
            TaoGiaoDien();
            TaoDuLieuMau();
            DangKySuKien();
        }

        private void TaoGiaoDien()
        {
            this.Text = "Bài 6 - Quản lý danh mục hàng hóa bằng TreeView";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(850, 520);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            lblTieuDe = new Label();
            lblTieuDe.Text = "BÀI 6 - QUẢN LÝ DANH MỤC HÀNG HÓA BẰNG TREEVIEW";
            lblTieuDe.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblTieuDe.AutoSize = true;
            lblTieuDe.Location = new Point(30, 25);

            tvHangHoa = new TreeView();
            tvHangHoa.Location = new Point(30, 80);
            tvHangHoa.Size = new Size(360, 350);
            tvHangHoa.Font = new Font("Segoe UI", 10);

            lblTenNode = new Label();
            lblTenNode.Text = "Tên nhóm / sản phẩm:";
            lblTenNode.Font = new Font("Segoe UI", 10);
            lblTenNode.AutoSize = true;
            lblTenNode.Location = new Point(430, 95);

            txtTenNode = new TextBox();
            txtTenNode.Font = new Font("Segoe UI", 10);
            txtTenNode.Location = new Point(430, 125);
            txtTenNode.Size = new Size(330, 28);

            btnThem = TaoButton("Thêm node", 430, 180, 150);
            btnXoa = TaoButton("Xóa node chọn", 610, 180, 150);
            btnDong = TaoButton("Đóng", 520, 240, 150);

            this.Controls.Add(lblTieuDe);
            this.Controls.Add(tvHangHoa);
            this.Controls.Add(lblTenNode);
            this.Controls.Add(txtTenNode);
            this.Controls.Add(btnThem);
            this.Controls.Add(btnXoa);
            this.Controls.Add(btnDong);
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

        private void TaoDuLieuMau()
        {
            TreeNode doGiaDung = new TreeNode("Đồ gia dụng");
            doGiaDung.Nodes.Add("Nồi cơm điện");
            doGiaDung.Nodes.Add("Máy xay sinh tố");
            doGiaDung.Nodes.Add("Quạt điện");

            TreeNode dienTu = new TreeNode("Điện tử");
            dienTu.Nodes.Add("Laptop");
            dienTu.Nodes.Add("Điện thoại");
            dienTu.Nodes.Add("Tai nghe");

            TreeNode vanPhongPham = new TreeNode("Văn phòng phẩm");
            vanPhongPham.Nodes.Add("Bút bi");
            vanPhongPham.Nodes.Add("Sổ tay");
            vanPhongPham.Nodes.Add("Giấy A4");

            tvHangHoa.Nodes.Add(doGiaDung);
            tvHangHoa.Nodes.Add(dienTu);
            tvHangHoa.Nodes.Add(vanPhongPham);

            tvHangHoa.ExpandAll();
        }

        private void DangKySuKien()
        {
            btnThem.Click += BtnThem_Click;
            btnXoa.Click += BtnXoa_Click;
            btnDong.Click += BtnDong_Click;
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            string tenNode = txtTenNode.Text.Trim();

            if (tenNode == "")
            {
                MessageBox.Show("Vui lòng nhập tên nhóm hoặc sản phẩm.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenNode.Focus();
                return;
            }

            if (tvHangHoa.SelectedNode == null)
            {
                tvHangHoa.Nodes.Add(tenNode);
            }
            else
            {
                tvHangHoa.SelectedNode.Nodes.Add(tenNode);
                tvHangHoa.SelectedNode.Expand();
            }

            txtTenNode.Clear();
            txtTenNode.Focus();
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (tvHangHoa.SelectedNode == null)
            {
                MessageBox.Show("Vui lòng chọn node cần xóa.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa node đang chọn không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                tvHangHoa.SelectedNode.Remove();
            }
        }

        private void BtnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}