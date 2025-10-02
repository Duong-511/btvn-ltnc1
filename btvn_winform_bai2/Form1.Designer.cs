namespace btvn_winform_bai2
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
            this.radChuThuong = new System.Windows.Forms.RadioButton();
            this.radChuIn = new System.Windows.Forms.RadioButton();
            this.lblNhapHoTen = new System.Windows.Forms.Label();
            this.lblKieuChu = new System.Windows.Forms.Label();
            this.txtNhapHoTen = new System.Windows.Forms.TextBox();
            this.txtKetQua = new System.Windows.Forms.TextBox();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnKetQua = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // radChuThuong
            // 
            this.radChuThuong.AutoSize = true;
            this.radChuThuong.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radChuThuong.Location = new System.Drawing.Point(121, 148);
            this.radChuThuong.Name = "radChuThuong";
            this.radChuThuong.Size = new System.Drawing.Size(119, 26);
            this.radChuThuong.TabIndex = 3;
            this.radChuThuong.TabStop = true;
            this.radChuThuong.Text = "chữ thường";
            this.radChuThuong.UseVisualStyleBackColor = true;
            // 
            // radChuIn
            // 
            this.radChuIn.AutoSize = true;
            this.radChuIn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radChuIn.Location = new System.Drawing.Point(121, 180);
            this.radChuIn.Name = "radChuIn";
            this.radChuIn.Size = new System.Drawing.Size(146, 26);
            this.radChuIn.TabIndex = 4;
            this.radChuIn.TabStop = true;
            this.radChuIn.Text = "CHỮ IN HOA";
            this.radChuIn.UseVisualStyleBackColor = true;
            // 
            // lblNhapHoTen
            // 
            this.lblNhapHoTen.AutoSize = true;
            this.lblNhapHoTen.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)(((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) 
                | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNhapHoTen.Location = new System.Drawing.Point(105, 56);
            this.lblNhapHoTen.Name = "lblNhapHoTen";
            this.lblNhapHoTen.Size = new System.Drawing.Size(135, 23);
            this.lblNhapHoTen.TabIndex = 0;
            this.lblNhapHoTen.Text = "Nhập họ và tên";
            // 
            // lblKieuChu
            // 
            this.lblKieuChu.AutoSize = true;
            this.lblKieuChu.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKieuChu.Location = new System.Drawing.Point(105, 104);
            this.lblKieuChu.Name = "lblKieuChu";
            this.lblKieuChu.Size = new System.Drawing.Size(123, 22);
            this.lblKieuChu.TabIndex = 2;
            this.lblKieuChu.Text = "Chọn kiểu chữ";
            // 
            // txtNhapHoTen
            // 
            this.txtNhapHoTen.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNhapHoTen.Location = new System.Drawing.Point(295, 53);
            this.txtNhapHoTen.Name = "txtNhapHoTen";
            this.txtNhapHoTen.Size = new System.Drawing.Size(295, 30);
            this.txtNhapHoTen.TabIndex = 1;
            // 
            // txtKetQua
            // 
            this.txtKetQua.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtKetQua.Location = new System.Drawing.Point(295, 233);
            this.txtKetQua.Name = "txtKetQua";
            this.txtKetQua.Size = new System.Drawing.Size(295, 30);
            this.txtKetQua.TabIndex = 6;
            // 
            // btnXoa
            // 
            this.btnXoa.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoa.Location = new System.Drawing.Point(515, 125);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(75, 92);
            this.btnXoa.TabIndex = 7;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnKetQua
            // 
            this.btnKetQua.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnKetQua.Location = new System.Drawing.Point(109, 233);
            this.btnKetQua.Name = "btnKetQua";
            this.btnKetQua.Size = new System.Drawing.Size(151, 36);
            this.btnKetQua.TabIndex = 5;
            this.btnKetQua.Text = "Kết Quả";
            this.btnKetQua.UseVisualStyleBackColor = true;
            this.btnKetQua.Click += new System.EventHandler(this.btnKetQua_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 421);
            this.Controls.Add(this.btnKetQua);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.txtKetQua);
            this.Controls.Add(this.txtNhapHoTen);
            this.Controls.Add(this.lblKieuChu);
            this.Controls.Add(this.lblNhapHoTen);
            this.Controls.Add(this.radChuIn);
            this.Controls.Add(this.radChuThuong);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton radChuThuong;
        private System.Windows.Forms.RadioButton radChuIn;
        private System.Windows.Forms.Label lblNhapHoTen;
        private System.Windows.Forms.Label lblKieuChu;
        private System.Windows.Forms.TextBox txtNhapHoTen;
        private System.Windows.Forms.TextBox txtKetQua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnKetQua;
    }
}

