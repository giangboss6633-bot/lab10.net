using System;
using System.Drawing;
using System.Windows.Forms;

namespace _20233801_nguyenhangiang_lab10
{
    public partial class TreeViewKhoaLopSinhVien : Form
    {
        private TreeView treeViewKhoa;
        private Label lblTieuDe;
        private Label lblDangChon;
        private Button btnDong;

        public TreeViewKhoaLopSinhVien()
        {

            TaoGiaoDien();
            TaoDuLieuTreeView();
            DangKySuKien();
        }

        private void TaoGiaoDien()
        {
            this.Text = "Bài 1 - TreeView Khoa - Lớp - Sinh viên";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(800, 500);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            lblTieuDe = new Label();
            lblTieuDe.Text = "BÀI 1 - TREEVIEW QUẢN LÝ KHOA - LỚP - SINH VIÊN";
            lblTieuDe.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTieuDe.AutoSize = true;
            lblTieuDe.Location = new Point(30, 25);

            treeViewKhoa = new TreeView();
            treeViewKhoa.Location = new Point(30, 80);
            treeViewKhoa.Size = new Size(330, 310);
            treeViewKhoa.Font = new Font("Segoe UI", 10);

            lblDangChon = new Label();
            lblDangChon.Text = "Đang chọn: Chưa chọn node nào";
            lblDangChon.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            lblDangChon.AutoSize = true;
            lblDangChon.Location = new Point(400, 90);

            btnDong = new Button();
            btnDong.Text = "Đóng";
            btnDong.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnDong.Size = new Size(120, 38);
            btnDong.Location = new Point(620, 390);

            this.Controls.Add(lblTieuDe);
            this.Controls.Add(treeViewKhoa);
            this.Controls.Add(lblDangChon);
            this.Controls.Add(btnDong);
        }

        private void TaoDuLieuTreeView()
        {
            TreeNode truong = new TreeNode("Đại học Công nghệ Đông Á");

            TreeNode khoaCNTT = new TreeNode("Khoa CNTT");
            khoaCNTT.Nodes.Add("K11.CNTT");
            khoaCNTT.Nodes.Add("K12.CNTT");
            khoaCNTT.Nodes.Add("K13.CNTT");

            TreeNode khoaKinhTe = new TreeNode("Khoa Kinh tế");
            khoaKinhTe.Nodes.Add("K11.KT");
            khoaKinhTe.Nodes.Add("K12.KT");
            khoaKinhTe.Nodes.Add("K13.KT");

            truong.Nodes.Add(khoaCNTT);
            truong.Nodes.Add(khoaKinhTe);

            treeViewKhoa.Nodes.Add(truong);
            treeViewKhoa.ExpandAll();
        }

        private void DangKySuKien()
        {
            treeViewKhoa.AfterSelect += TreeViewKhoa_AfterSelect;
            btnDong.Click += BtnDong_Click;
        }

        private void TreeViewKhoa_AfterSelect(object sender, TreeViewEventArgs e)
        {
            lblDangChon.Text = "Đang chọn: " + e.Node.Text;
        }

        private void BtnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}