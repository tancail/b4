using System;
using System.Windows.Forms;

namespace bt4
{
    public partial class FrmNhanVien : Form
    {
        public string MaNV { get; private set; } = "";
        public string TenNV { get; private set; } = "";
        public long LuongCB { get; private set; }

        public FrmNhanVien()
        {
            InitializeComponent();

            Text = "Thêm nhân viên";
            StartPosition = FormStartPosition.CenterParent;

            btnDongY.Click += btnDongY_Click;
            btnBoQua.DialogResult = DialogResult.Cancel;
            CancelButton = btnBoQua;
        }

        public FrmNhanVien(string maNV, string tenNV, long luongCB) : this()
        {
            Text = "Sửa nhân viên";
            txtMaNV.Text = maNV;
            txtTenNV.Text = tenNV;
            txtLuongCB.Text = luongCB.ToString();
        }

        private void btnDongY_Click(object sender, EventArgs e)
        {
            string maNV = txtMaNV.Text.Trim();
            string tenNV = txtTenNV.Text.Trim();

            if (maNV == "" || tenNV == "")
            {
                MessageBox.Show("Vui lòng nhập mã và tên nhân viên.");
                return;
            }

            long luongCB;
            if (!long.TryParse(txtLuongCB.Text.Trim(), out luongCB) || luongCB < 0)
            {
                MessageBox.Show("Nhập lương bằng số nguyên từ 0 trở lên, ví dụ 8500000.");
                txtLuongCB.Focus();
                return;
            }

            MaNV = maNV;
            TenNV = tenNV;
            LuongCB = luongCB;
            DialogResult = DialogResult.OK;
        }
    }
}