using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace _20233801_nguyenhangiang_lab10
{
    public partial class QuanLyMenuNhaHang : Form
    {
        private TreeView tvMenu;
        private ListView lvMonAn;
        private Label lblTieuDe;
        private Label lblNhom;
        private Button btnDong;

        private Dictionary<string, List<(string, int)>> menu;

        public QuanLyMenuNhaHang()
        {
            TaoGiaoDien();
            TaoDuLieu();
            DangKySuKien();
        }

        private void TaoGiaoDien()
        {
            Text = "Bài 9 - Quản lý Menu Nhà Hàng";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1000, 600);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            lblTieuDe = new Label();
            lblTieuDe.Text = "BÀI 9 - ỨNG DỤNG QUẢN LÝ MENU NHÀ HÀNG";
            lblTieuDe.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTieuDe.AutoSize = true;
            lblTieuDe.Location = new Point(25, 20);

            lblNhom = new Label();
            lblNhom.Text = "Chọn nhóm món ăn";
            lblNhom.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblNhom.AutoSize = true;
            lblNhom.Location = new Point(25, 60);

            tvMenu = new TreeView();
            tvMenu.Location = new Point(25, 90);
            tvMenu.Size = new Size(250, 420);
            tvMenu.Font = new Font("Segoe UI", 10);

            lvMonAn = new ListView();
            lvMonAn.Location = new Point(300, 90);
            lvMonAn.Size = new Size(650, 420);
            lvMonAn.View = View.Details;
            lvMonAn.FullRowSelect = true;
            lvMonAn.GridLines = true;
            lvMonAn.Font = new Font("Segoe UI", 10);

            lvMonAn.Columns.Add("Tên món", 350);
            lvMonAn.Columns.Add("Giá (VNĐ)", 180);

            btnDong = new Button();
            btnDong.Text = "Đóng";
            btnDong.Size = new Size(120, 40);
            btnDong.Location = new Point(830, 520);

            Controls.Add(lblTieuDe);
            Controls.Add(lblNhom);
            Controls.Add(tvMenu);
            Controls.Add(lvMonAn);
            Controls.Add(btnDong);
        }

        private void TaoDuLieu()
        {
            menu = new Dictionary<string, List<(string, int)>>();

            menu.Add("Món khai vị", new List<(string, int)>()
            {
                ("Salad rau",35000),
                ("Nem rán",45000),
                ("Súp cua",50000)
            });

            menu.Add("Món chính", new List<(string, int)>()
            {
                ("Cơm rang",60000),
                ("Bò lúc lắc",120000),
                ("Gà chiên",90000)
            });

            menu.Add("Đồ uống", new List<(string, int)>()
            {
                ("Nước cam",30000),
                ("Cà phê",25000),
                ("Trà đào",35000)
            });

            foreach (var item in menu.Keys)
            {
                tvMenu.Nodes.Add(item);
            }

            tvMenu.ExpandAll();
        }

        private void DangKySuKien()
        {
            tvMenu.AfterSelect += TvMenu_AfterSelect;
            btnDong.Click += (s, e) => Close();
        }

        private void TvMenu_AfterSelect(object sender, TreeViewEventArgs e)
        {
            lvMonAn.Items.Clear();

            if (!menu.ContainsKey(e.Node.Text))
                return;

            foreach (var mon in menu[e.Node.Text])
            {
                ListViewItem item = new ListViewItem(mon.Item1);
                item.SubItems.Add(mon.Item2.ToString("N0"));

                lvMonAn.Items.Add(item);
            }
        }
    }
}