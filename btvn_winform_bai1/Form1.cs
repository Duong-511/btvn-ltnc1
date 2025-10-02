using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace btvn_winform_bai1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            txtTenDangNhap.Text = "";
            txtMatKhau.Text = "";
            txtTenDangNhap.Focus();
            
        }

        private void btnDung_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (chkGhiNho.Checked)
            {
                MessageBox.Show("Tên đăng nhập: " + txtTenDangNhap.Text + "\nMật khẩu: " + txtMatKhau.Text + "\nBạn có ghi nhớ", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            }
            else 
            {
                MessageBox.Show("Tên đăng nhập: " + txtTenDangNhap.Text + "\nMật khẩu: " + txtMatKhau.Text, "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

            }
        }
    }
}
