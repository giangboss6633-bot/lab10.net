using System;
using System.Drawing;
using System.Windows.Forms;

namespace _20233801_nguyenhangiang_lab10
{
    public partial class MenuTongHop : Form
    {
        public MenuTongHop()
        {
            TaoGiaoDien();
        }

        private void TaoGiaoDien()
        {
            Text = "LAB 10 - MENU TỔNG HỢP";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(500, 650);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Label lbl = new Label();
            lbl.Text = "LAB 10 - ĐIỀU KHIỂN NÂNG CAO";
            lbl.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lbl.AutoSize = true;
            lbl.Location = new Point(70, 20);

            Controls.Add(lbl);

            string[] tenBai =
            {
                "Bài 1 - TreeView Khoa Lớp Sinh Viên",
                "Bài 2 - ListView Sản Phẩm",
                "Bài 3 - ImageList + ListView",
                "Bài 4 - DataGridView Sinh Viên",
                "Bài 5 - DataGridView -> TextBox",
                "Bài 6 - TreeView Danh Mục Hàng Hóa",
                "Bài 7 - ListView Quản Lý Lớp Học",
                "Bài 8 - DataGridView Quản Lý Điểm",
                "Bài 9 - Menu Nhà Hàng",
                "Bài 10 - Danh Bạ Nhân Viên"
            };

            for (int i = 0; i < tenBai.Length; i++)
            {
                Button btn = new Button();

                btn.Text = tenBai[i];
                btn.Size = new Size(360, 40);
                btn.Location = new Point(60, 70 + i * 48);
                btn.Tag = i + 1;

                btn.Click += Btn_Click;

                Controls.Add(btn);
            }
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            switch ((int)btn.Tag)
            {
                case 1:
                    new TreeViewKhoaLopSinhVien().ShowDialog();
                    break;

                case 2:
                    new ListViewSanPham().ShowDialog();
                    break;

                case 3:
                    new ImageListListView().ShowDialog();
                    break;

                case 4:
                    new DataGridViewSinhVien().ShowDialog();
                    break;

                case 5:
                    new DataGridViewLenTextBox().ShowDialog();
                    break;

                case 6:
                    new TreeViewDanhMucHangHoa().ShowDialog();
                    break;

                case 7:
                    new ListViewQuanLyLopHoc().ShowDialog();
                    break;

                case 8:
                    new DataGridViewQuanLyDiem().ShowDialog();
                    break;

                case 9:
                    new QuanLyMenuNhaHang().ShowDialog();
                    break;

                case 10:
                    new DanhBaNhanVien().ShowDialog();
                    break;
            }
        }
    }
}