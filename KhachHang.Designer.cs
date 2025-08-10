namespace WindowsFormsApp_QLKhachHang
{
    partial class KhachHang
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btn_InTTKH = new System.Windows.Forms.Button();
            this.btn_reset = new System.Windows.Forms.Button();
            this.In_DSTP = new System.Windows.Forms.Button();
            this.btn_InDSKH = new System.Windows.Forms.Button();
            this.btn_return = new System.Windows.Forms.Button();
            this.btn_timkiem = new System.Windows.Forms.Button();
            this.btn_xoa = new System.Windows.Forms.Button();
            this.btn_sua = new System.Windows.Forms.Button();
            this.btn_them = new System.Windows.Forms.Button();
            this.rb_nu = new System.Windows.Forms.RadioButton();
            this.rb_nam = new System.Windows.Forms.RadioButton();
            this.tb_diachi = new System.Windows.Forms.TextBox();
            this.tb_SDT = new System.Windows.Forms.TextBox();
            this.tb_tenKH = new System.Windows.Forms.TextBox();
            this.tb_maKH = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.dgv_dskh = new System.Windows.Forms.DataGridView();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_dskh)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btn_InTTKH);
            this.groupBox1.Controls.Add(this.btn_reset);
            this.groupBox1.Controls.Add(this.In_DSTP);
            this.groupBox1.Controls.Add(this.btn_InDSKH);
            this.groupBox1.Controls.Add(this.btn_return);
            this.groupBox1.Controls.Add(this.btn_timkiem);
            this.groupBox1.Controls.Add(this.btn_xoa);
            this.groupBox1.Controls.Add(this.btn_sua);
            this.groupBox1.Controls.Add(this.btn_them);
            this.groupBox1.Controls.Add(this.rb_nu);
            this.groupBox1.Controls.Add(this.rb_nam);
            this.groupBox1.Controls.Add(this.tb_diachi);
            this.groupBox1.Controls.Add(this.tb_SDT);
            this.groupBox1.Controls.Add(this.tb_tenKH);
            this.groupBox1.Controls.Add(this.tb_maKH);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(11, 10);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(809, 215);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin khách hàng";
            // 
            // btn_InTTKH
            // 
            this.btn_InTTKH.Location = new System.Drawing.Point(675, 89);
            this.btn_InTTKH.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_InTTKH.Name = "btn_InTTKH";
            this.btn_InTTKH.Size = new System.Drawing.Size(111, 46);
            this.btn_InTTKH.TabIndex = 19;
            this.btn_InTTKH.Text = "Thông tin khách hàng";
            this.btn_InTTKH.UseVisualStyleBackColor = true;
            this.btn_InTTKH.Click += new System.EventHandler(this.btn_InTTKH_Click);
            // 
            // btn_reset
            // 
            this.btn_reset.BackColor = System.Drawing.Color.Silver;
            this.btn_reset.Location = new System.Drawing.Point(561, 142);
            this.btn_reset.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_reset.Name = "btn_reset";
            this.btn_reset.Size = new System.Drawing.Size(84, 26);
            this.btn_reset.TabIndex = 18;
            this.btn_reset.Text = "Khởi tạo";
            this.btn_reset.UseVisualStyleBackColor = false;
            this.btn_reset.Click += new System.EventHandler(this.btn_reset_Click);
            // 
            // In_DSTP
            // 
            this.In_DSTP.Location = new System.Drawing.Point(675, 147);
            this.In_DSTP.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.In_DSTP.Name = "In_DSTP";
            this.In_DSTP.Size = new System.Drawing.Size(111, 46);
            this.In_DSTP.TabIndex = 17;
            this.In_DSTP.Text = "Lịch sử thuê phòng";
            this.In_DSTP.UseVisualStyleBackColor = true;
            this.In_DSTP.Click += new System.EventHandler(this.In_DSTP_Click);
            // 
            // btn_InDSKH
            // 
            this.btn_InDSKH.Location = new System.Drawing.Point(675, 26);
            this.btn_InDSKH.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_InDSKH.Name = "btn_InDSKH";
            this.btn_InDSKH.Size = new System.Drawing.Size(111, 46);
            this.btn_InDSKH.TabIndex = 16;
            this.btn_InDSKH.Text = "Danh sách khách hàng";
            this.btn_InDSKH.UseVisualStyleBackColor = true;
            this.btn_InDSKH.Click += new System.EventHandler(this.btn_InDSKH_Click);
            // 
            // btn_return
            // 
            this.btn_return.BackColor = System.Drawing.Color.Silver;
            this.btn_return.Location = new System.Drawing.Point(561, 175);
            this.btn_return.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_return.Name = "btn_return";
            this.btn_return.Size = new System.Drawing.Size(84, 26);
            this.btn_return.TabIndex = 15;
            this.btn_return.Text = "Quay lại";
            this.btn_return.UseVisualStyleBackColor = false;
            this.btn_return.Click += new System.EventHandler(this.btn_return_Click);
            // 
            // btn_timkiem
            // 
            this.btn_timkiem.BackColor = System.Drawing.Color.Silver;
            this.btn_timkiem.Location = new System.Drawing.Point(561, 110);
            this.btn_timkiem.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_timkiem.Name = "btn_timkiem";
            this.btn_timkiem.Size = new System.Drawing.Size(84, 26);
            this.btn_timkiem.TabIndex = 14;
            this.btn_timkiem.Text = "Tìm kiếm";
            this.btn_timkiem.UseVisualStyleBackColor = false;
            this.btn_timkiem.Click += new System.EventHandler(this.btn_timkiem_Click);
            // 
            // btn_xoa
            // 
            this.btn_xoa.BackColor = System.Drawing.Color.Silver;
            this.btn_xoa.Location = new System.Drawing.Point(561, 78);
            this.btn_xoa.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_xoa.Name = "btn_xoa";
            this.btn_xoa.Size = new System.Drawing.Size(84, 26);
            this.btn_xoa.TabIndex = 13;
            this.btn_xoa.Text = "Xóa";
            this.btn_xoa.UseVisualStyleBackColor = false;
            this.btn_xoa.Click += new System.EventHandler(this.btn_xoa_Click);
            // 
            // btn_sua
            // 
            this.btn_sua.BackColor = System.Drawing.Color.Silver;
            this.btn_sua.Location = new System.Drawing.Point(561, 47);
            this.btn_sua.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_sua.Name = "btn_sua";
            this.btn_sua.Size = new System.Drawing.Size(84, 26);
            this.btn_sua.TabIndex = 12;
            this.btn_sua.Text = "Sửa";
            this.btn_sua.UseVisualStyleBackColor = false;
            this.btn_sua.Click += new System.EventHandler(this.btn_sua_Click);
            // 
            // btn_them
            // 
            this.btn_them.BackColor = System.Drawing.Color.Silver;
            this.btn_them.Location = new System.Drawing.Point(561, 16);
            this.btn_them.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_them.Name = "btn_them";
            this.btn_them.Size = new System.Drawing.Size(84, 26);
            this.btn_them.TabIndex = 11;
            this.btn_them.Text = "Thêm";
            this.btn_them.UseVisualStyleBackColor = false;
            this.btn_them.Click += new System.EventHandler(this.btn_them_Click);
            // 
            // rb_nu
            // 
            this.rb_nu.AutoSize = true;
            this.rb_nu.Location = new System.Drawing.Point(356, 187);
            this.rb_nu.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rb_nu.Name = "rb_nu";
            this.rb_nu.Size = new System.Drawing.Size(45, 20);
            this.rb_nu.TabIndex = 10;
            this.rb_nu.TabStop = true;
            this.rb_nu.Text = "Nữ";
            this.rb_nu.UseVisualStyleBackColor = true;
            this.rb_nu.CheckedChanged += new System.EventHandler(this.rb_nu_CheckedChanged);
            // 
            // rb_nam
            // 
            this.rb_nam.AutoSize = true;
            this.rb_nam.Location = new System.Drawing.Point(205, 187);
            this.rb_nam.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rb_nam.Name = "rb_nam";
            this.rb_nam.Size = new System.Drawing.Size(57, 20);
            this.rb_nam.TabIndex = 9;
            this.rb_nam.TabStop = true;
            this.rb_nam.Text = "Nam";
            this.rb_nam.UseVisualStyleBackColor = true;
            this.rb_nam.CheckedChanged += new System.EventHandler(this.rb_nam_CheckedChanged);
            // 
            // tb_diachi
            // 
            this.tb_diachi.Location = new System.Drawing.Point(188, 107);
            this.tb_diachi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tb_diachi.Name = "tb_diachi";
            this.tb_diachi.Size = new System.Drawing.Size(247, 22);
            this.tb_diachi.TabIndex = 8;
            this.tb_diachi.TextChanged += new System.EventHandler(this.tb_diachi_TextChanged);
            this.tb_diachi.Validating += new System.ComponentModel.CancelEventHandler(this.tb_diachi_Validating);
            // 
            // tb_SDT
            // 
            this.tb_SDT.Location = new System.Drawing.Point(188, 147);
            this.tb_SDT.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tb_SDT.Name = "tb_SDT";
            this.tb_SDT.Size = new System.Drawing.Size(247, 22);
            this.tb_SDT.TabIndex = 7;
            this.tb_SDT.TextChanged += new System.EventHandler(this.tb_SDT_TextChanged);
            this.tb_SDT.Validating += new System.ComponentModel.CancelEventHandler(this.tb_SDT_Validating);
            // 
            // tb_tenKH
            // 
            this.tb_tenKH.Location = new System.Drawing.Point(188, 68);
            this.tb_tenKH.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tb_tenKH.Name = "tb_tenKH";
            this.tb_tenKH.Size = new System.Drawing.Size(247, 22);
            this.tb_tenKH.TabIndex = 6;
            this.tb_tenKH.TextChanged += new System.EventHandler(this.tb_tenKH_TextChanged);
            this.tb_tenKH.Validating += new System.ComponentModel.CancelEventHandler(this.tb_tenKH_Validating);
            // 
            // tb_maKH
            // 
            this.tb_maKH.Location = new System.Drawing.Point(188, 33);
            this.tb_maKH.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tb_maKH.Name = "tb_maKH";
            this.tb_maKH.Size = new System.Drawing.Size(247, 22);
            this.tb_maKH.TabIndex = 5;
            this.tb_maKH.TextChanged += new System.EventHandler(this.tb_maKH_TextChanged);
            this.tb_maKH.Validating += new System.ComponentModel.CancelEventHandler(this.tb_maKH_Validating);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(26, 187);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(54, 16);
            this.label5.TabIndex = 4;
            this.label5.Text = "Giới tính";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(26, 152);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(85, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Số điện thoại";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(26, 110);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Địa chỉ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(19, 73);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(103, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Tên khách hàng";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(19, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(98, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mã khách hàng";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Mongolian Baiti", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(293, 244);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(239, 18);
            this.label6.TabIndex = 1;
            this.label6.Text = "DANH SÁCH KHÁCH HÀNG";
            // 
            // dgv_dskh
            // 
            this.dgv_dskh.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dgv_dskh.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_dskh.Location = new System.Drawing.Point(11, 277);
            this.dgv_dskh.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgv_dskh.Name = "dgv_dskh";
            this.dgv_dskh.RowHeadersWidth = 62;
            this.dgv_dskh.RowTemplate.Height = 28;
            this.dgv_dskh.Size = new System.Drawing.Size(809, 175);
            this.dgv_dskh.TabIndex = 2;
            this.dgv_dskh.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_dskh_CellContentClick);
            // 
            // KhachHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(830, 470);
            this.Controls.Add(this.dgv_dskh);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "KhachHang";
            this.Text = "Khách hàng";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_dskh)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_return;
        private System.Windows.Forms.Button btn_timkiem;
        private System.Windows.Forms.Button btn_xoa;
        private System.Windows.Forms.Button btn_sua;
        private System.Windows.Forms.Button btn_them;
        private System.Windows.Forms.RadioButton rb_nu;
        private System.Windows.Forms.RadioButton rb_nam;
        private System.Windows.Forms.TextBox tb_diachi;
        private System.Windows.Forms.TextBox tb_SDT;
        private System.Windows.Forms.TextBox tb_tenKH;
        private System.Windows.Forms.TextBox tb_maKH;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridView dgv_dskh;
        private System.Windows.Forms.Button btn_InDSKH;
        private System.Windows.Forms.Button In_DSTP;
        private System.Windows.Forms.Button btn_reset;
        private System.Windows.Forms.Button btn_InTTKH;
    }
}

