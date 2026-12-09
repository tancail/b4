using System;
using System.Windows.Forms;

namespace bt4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            lvNhanVien.FullRowSelect = true;
            lvNhanVien.MultiSelect = false;

            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnDong.Click += btnDong_Click;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            using (FrmNhanVien form = new FrmNhanVien())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    ListViewItem dong = new ListViewItem(form.MaNV);
                    dong.SubItems.Add(form.TenNV);
                    dong.SubItems.Add(form.LuongCB.ToString());
                    lvNhanVien.Items.Add(dong);
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (lvNhanVien.SelectedItems.Count == 0)
            {
                MessageBox.Show("Chọn một nhân viên cần sửa.");
                return;
            }

            ListViewItem dong = lvNhanVien.SelectedItems[0];
            string maNV = dong.Text;
            string tenNV = dong.SubItems[1].Text;
            long luongCB = long.Parse(dong.SubItems[2].Text);

            using (FrmNhanVien form = new FrmNhanVien(maNV, tenNV, luongCB))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    dong.Text = form.MaNV;
                    dong.SubItems[1].Text = form.TenNV;
                    dong.SubItems[2].Text = form.LuongCB.ToString();
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (lvNhanVien.SelectedItems.Count == 0)
            {
                MessageBox.Show("Chọn một nhân viên cần xóa.");
                return;
            }

            ListViewItem dong = lvNhanVien.SelectedItems[0];

            DialogResult traLoi = MessageBox.Show(
                "Bạn có muốn xóa nhân viên " + dong.Text + "?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo);

            if (traLoi == DialogResult.Yes)
            {
                lvNhanVien.Items.Remove(dong);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
