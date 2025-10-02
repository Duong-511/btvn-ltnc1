namespace btvn_winform_bai3
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnCapNhat = new System.Windows.Forms.Button();
            this.lblNhapSo = new System.Windows.Forms.Label();
            this.lblDanhSachCacUocSo = new System.Windows.Forms.Label();
            this.txtCapNhat = new System.Windows.Forms.TextBox();
            this.cboCacSo = new System.Windows.Forms.ComboBox();
            this.lstUocSo = new System.Windows.Forms.ListBox();
            this.btnTong = new System.Windows.Forms.Button();
            this.btnSoChan = new System.Windows.Forms.Button();
            this.btnSoNguyenTo = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnCapNhat
            // 
            this.btnCapNhat.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCapNhat.Location = new System.Drawing.Point(220, 61);
            this.btnCapNhat.Name = "btnCapNhat";
            this.btnCapNhat.Size = new System.Drawing.Size(101, 39);
            this.btnCapNhat.TabIndex = 2;
            this.btnCapNhat.Text = "Cập nhật";
            this.btnCapNhat.UseVisualStyleBackColor = true;
            this.btnCapNhat.Click += new System.EventHandler(this.button1_Click);
            // 
            // lblNhapSo
            // 
            this.lblNhapSo.AutoSize = true;
            this.lblNhapSo.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNhapSo.Location = new System.Drawing.Point(91, 26);
            this.lblNhapSo.Name = "lblNhapSo";
            this.lblNhapSo.Size = new System.Drawing.Size(75, 22);
            this.lblNhapSo.TabIndex = 0;
            this.lblNhapSo.Text = "Nhập số";
            // 
            // lblDanhSachCacUocSo
            // 
            this.lblDanhSachCacUocSo.AutoSize = true;
            this.lblDanhSachCacUocSo.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDanhSachCacUocSo.Location = new System.Drawing.Point(345, 26);
            this.lblDanhSachCacUocSo.Name = "lblDanhSachCacUocSo";
            this.lblDanhSachCacUocSo.Size = new System.Drawing.Size(182, 22);
            this.lblDanhSachCacUocSo.TabIndex = 5;
            this.lblDanhSachCacUocSo.Text = "Danh sách các ước số";
            // 
            // txtCapNhat
            // 
            this.txtCapNhat.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCapNhat.Location = new System.Drawing.Point(95, 66);
            this.txtCapNhat.Name = "txtCapNhat";
            this.txtCapNhat.Size = new System.Drawing.Size(101, 30);
            this.txtCapNhat.TabIndex = 1;
            // 
            // cboCacSo
            // 
            this.cboCacSo.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboCacSo.FormattingEnabled = true;
            this.cboCacSo.Location = new System.Drawing.Point(95, 111);
            this.cboCacSo.Name = "cboCacSo";
            this.cboCacSo.Size = new System.Drawing.Size(226, 30);
            this.cboCacSo.TabIndex = 3;
            this.cboCacSo.SelectedIndexChanged += new System.EventHandler(this.cboCacSo_SelectedIndexChanged);
            // 
            // lstUocSo
            // 
            this.lstUocSo.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstUocSo.FormattingEnabled = true;
            this.lstUocSo.ItemHeight = 22;
            this.lstUocSo.Location = new System.Drawing.Point(349, 66);
            this.lstUocSo.Name = "lstUocSo";
            this.lstUocSo.Size = new System.Drawing.Size(268, 114);
            this.lstUocSo.TabIndex = 6;
            this.lstUocSo.SelectedIndexChanged += new System.EventHandler(this.lstUocSo_SelectedIndexChanged);
            // 
            // btnTong
            // 
            this.btnTong.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTong.Location = new System.Drawing.Point(349, 198);
            this.btnTong.Name = "btnTong";
            this.btnTong.Size = new System.Drawing.Size(268, 41);
            this.btnTong.TabIndex = 11;
            this.btnTong.Text = "Tổng các ước số";
            this.btnTong.UseVisualStyleBackColor = true;
            this.btnTong.Click += new System.EventHandler(this.btnTong_Click);
            // 
            // btnSoChan
            // 
            this.btnSoChan.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSoChan.Location = new System.Drawing.Point(349, 254);
            this.btnSoChan.Name = "btnSoChan";
            this.btnSoChan.Size = new System.Drawing.Size(268, 41);
            this.btnSoChan.TabIndex = 12;
            this.btnSoChan.Text = "Số lượng các ước số chẵn";
            this.btnSoChan.UseVisualStyleBackColor = true;
            this.btnSoChan.Click += new System.EventHandler(this.btnSoChan_Click);
            // 
            // btnSoNguyenTo
            // 
            this.btnSoNguyenTo.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSoNguyenTo.Location = new System.Drawing.Point(349, 311);
            this.btnSoNguyenTo.Name = "btnSoNguyenTo";
            this.btnSoNguyenTo.Size = new System.Drawing.Size(268, 41);
            this.btnSoNguyenTo.TabIndex = 13;
            this.btnSoNguyenTo.Text = "Số lượng các ước số nguyên tố";
            this.btnSoNguyenTo.UseVisualStyleBackColor = true;
            this.btnSoNguyenTo.Click += new System.EventHandler(this.btnSoNguyenTo_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThoat.Location = new System.Drawing.Point(164, 311);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(75, 41);
            this.btnThoat.TabIndex = 14;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.button5_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnSoNguyenTo);
            this.Controls.Add(this.btnSoChan);
            this.Controls.Add(this.btnTong);
            this.Controls.Add(this.lstUocSo);
            this.Controls.Add(this.cboCacSo);
            this.Controls.Add(this.txtCapNhat);
            this.Controls.Add(this.lblDanhSachCacUocSo);
            this.Controls.Add(this.lblNhapSo);
            this.Controls.Add(this.btnCapNhat);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnCapNhat;
        private System.Windows.Forms.Label lblNhapSo;
        private System.Windows.Forms.Label lblDanhSachCacUocSo;
        private System.Windows.Forms.TextBox txtCapNhat;
        private System.Windows.Forms.ComboBox cboCacSo;
        private System.Windows.Forms.ListBox lstUocSo;
        private System.Windows.Forms.Button btnTong;
        private System.Windows.Forms.Button btnSoChan;
        private System.Windows.Forms.Button btnSoNguyenTo;
        private System.Windows.Forms.Button btnThoat;
    }
}

