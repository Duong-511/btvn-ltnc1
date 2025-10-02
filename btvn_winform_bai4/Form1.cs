using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace btvn_winform_bai4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void txtSo1_TextChanged(object sender, EventArgs e)
        {
            
            string input = txtSo1.Text;
            float number;
            if(float.TryParse(input, out number)== false)
            {
                errorProvider1.SetError(txtSo1, "Dữ liệu bạn nhập vào số 1 không phải là số");
            }
            else
            {
                errorProvider1.SetError(txtSo1, "");
            }
        }

        private void txtSo2_TextChanged(object sender, EventArgs e)
        {
            
            string input = txtSo2.Text;
            float number;
            if (float.TryParse(input, out number) == false) 
            {
                errorProvider2.SetError(txtSo2, "Dữ liệu bạn nhập vào số 2 không phải là số");
            }
            else
            {
                errorProvider1.SetError(txtSo2, "");
            }
        }

        private void radCong_CheckedChanged(object sender, EventArgs e)
        {
            int So1= int.Parse(txtSo1.Text);
            int So2 = int.Parse(txtSo2.Text);
            int KetQua;
            if(radCong.Checked == true) 
            {
                KetQua = So1 + So2;
                lblXuatKetQua.Text = KetQua.ToString();
            }
            
        }

        private void lblXuatKetQua_Click(object sender, EventArgs e)
        {

        }

        private void radTru_CheckedChanged(object sender, EventArgs e)
        {
            float So1 = float.Parse(txtSo1.Text);
            float So2 = float.Parse(txtSo2.Text);
            float KetQua;
            if (radTru.Checked == true)
            {
                KetQua = So1 - So2;
                lblXuatKetQua.Text = KetQua.ToString();
            }
        }

        private void radNhan_CheckedChanged(object sender, EventArgs e)
        {
            float So1 = float.Parse(txtSo1.Text);
            float So2 = float.Parse(txtSo2.Text);
            float KetQua;
            if (radNhan.Checked == true)
            {
                KetQua = So1 * So2;
                lblXuatKetQua.Text = KetQua.ToString();
            }
        }

        private void radChia_CheckedChanged(object sender, EventArgs e)
        {
            float So1 = float.Parse(txtSo1.Text);
            float So2 = float.Parse(txtSo2.Text);
            float KetQua;
            if (radChia.Checked == true)
            {
                KetQua = So1 / So2;
                lblXuatKetQua.Text = KetQua.ToString();
            }
        }
    }
}
