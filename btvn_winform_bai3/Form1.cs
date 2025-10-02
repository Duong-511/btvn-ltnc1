using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace btvn_winform_bai3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string input = txtCapNhat.Text;
            int number;
            if(int.TryParse(input, out number))
            {

                cboCacSo.Items.Add(input);
            }
            else 
            {
                MessageBox.Show("Dữ liệu bạn nhập không phải số nguyên", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            txtCapNhat.Clear();
            txtCapNhat.Focus();
        }

        private void lstUocSo_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            
        }

        private void cboCacSo_SelectedIndexChanged(object sender, EventArgs e)
        {
            lstUocSo.Items.Clear();
            int so = int.Parse(cboCacSo.SelectedItem.ToString());
            for (int i = 1; i <= so; i++)
            {
                if (so % i == 0)
                {
                    lstUocSo.Items.Add(i);
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnTong_Click(object sender, EventArgs e)
        {
            int tong = 0;
            for (int i = 0; i < lstUocSo.Items.Count; i++) 
            {
                tong = tong + (int)lstUocSo.Items[i];
            }
            MessageBox.Show("Tổng các ước số là: " + tong, "Hiển thị");
        }

        private void btnSoChan_Click(object sender, EventArgs e)
        {
            int demsochan = 0;
            for (int i = 0; i < lstUocSo.Items.Count; i++) 
            {
                if ((int)lstUocSo.Items[i] % 2 == 0)
                {
                    demsochan++;
                }
            }
            MessageBox.Show("Số lượng các số chẵn là: " + demsochan, "Hiển thị");
        }

        private void btnSoNguyenTo_Click(object sender, EventArgs e)
        {
            int count = 0;
            foreach (var item in lstUocSo.Items)
            {
                int so = Convert.ToInt32(item);
                if (IsPrime(so))
                {
                    count++;
                }
            }
            MessageBox.Show("Số lượng ước số nguyên tố: " + count, "Hiển thị");

        }
        private bool IsPrime(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i <= Math.Sqrt(n); i++)
            {
                if (n % i == 0) return false;
            }
            return true;
        }

    }
}
