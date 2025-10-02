using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace btvn_winform_bai2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnKetQua_Click(object sender, EventArgs e)
        {
            if (radChuThuong.Checked)
            {
                txtKetQua.Text = txtNhapHoTen.Text.ToLower();
            }
            else 
            {
                txtKetQua.Text = txtNhapHoTen.Text.ToUpper();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            txtNhapHoTen.Clear();
            txtKetQua.Clear();
            radChuThuong.Focus();
            txtNhapHoTen.Focus();
        }
    }
}
