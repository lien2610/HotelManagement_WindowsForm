
namespace BaiTapLonHSK
{
    partial class Phong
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
            this.components = new System.ComponentModel.Container();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cb_TrangThai = new System.Windows.Forms.ComboBox();
            this.btn_QuayLai = new System.Windows.Forms.Button();
            this.btn_LamMoi = new System.Windows.Forms.Button();
            this.btn_InDanhSachPhong = new System.Windows.Forms.Button();
            this.btn_Xoa = new System.Windows.Forms.Button();
            this.btn_Sua = new System.Windows.Forms.Button();
            this.btn_Them = new System.Windows.Forms.Button();
            this.btn_TimKiem = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tb_DonViTinh = new System.Windows.Forms.TextBox();
            this.tb_TenLoaiPhong = new System.Windows.Forms.TextBox();
            this.cb_MaLoaiPhong = new System.Windows.Forms.ComboBox();
            this.tb_TenPhong = new System.Windows.Forms.TextBox();
            this.cb_MaPhong = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.dgv_ThongTinPhong = new System.Windows.Forms.DataGridView();
            this.tblChiTietHoaDonBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_ThongTinPhong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblChiTietHoaDonBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cb_TrangThai);
            this.groupBox1.Controls.Add(this.btn_QuayLai);
            this.groupBox1.Controls.Add(this.btn_LamMoi);
            this.groupBox1.Controls.Add(this.btn_InDanhSachPhong);
            this.groupBox1.Controls.Add(this.btn_Xoa);
            this.groupBox1.Controls.Add(this.btn_Sua);
            this.groupBox1.Controls.Add(this.btn_Them);
            this.groupBox1.Controls.Add(this.btn_TimKiem);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.tb_DonViTinh);
            this.groupBox1.Controls.Add(this.tb_TenLoaiPhong);
            this.groupBox1.Controls.Add(this.cb_MaLoaiPhong);
            this.groupBox1.Controls.Add(this.tb_TenPhong);
            this.groupBox1.Controls.Add(this.cb_MaPhong);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.groupBox1.ForeColor = System.Drawing.Color.Red;
            this.groupBox1.Location = new System.Drawing.Point(12, 10);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(1085, 281);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin phòng";
            // 
            // cb_TrangThai
            // 
            this.cb_TrangThai.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cb_TrangThai.FormattingEnabled = true;
            this.cb_TrangThai.Items.AddRange(new object[] {
            "Trống",
            "Đã được thuê"});
            this.cb_TrangThai.Location = new System.Drawing.Point(166, 232);
            this.cb_TrangThai.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cb_TrangThai.Name = "cb_TrangThai";
            this.cb_TrangThai.Size = new System.Drawing.Size(222, 26);
            this.cb_TrangThai.TabIndex = 19;
            this.cb_TrangThai.SelectedIndexChanged += new System.EventHandler(this.cb_TrangThai_SelectedIndexChanged);
            this.cb_TrangThai.TextChanged += new System.EventHandler(this.cb_TrangThai_TextChanged);
            // 
            // btn_QuayLai
            // 
            this.btn_QuayLai.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btn_QuayLai.ForeColor = System.Drawing.Color.Black;
            this.btn_QuayLai.Location = new System.Drawing.Point(616, 170);
            this.btn_QuayLai.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_QuayLai.Name = "btn_QuayLai";
            this.btn_QuayLai.Size = new System.Drawing.Size(167, 49);
            this.btn_QuayLai.TabIndex = 18;
            this.btn_QuayLai.Text = "Quay lại";
            this.btn_QuayLai.UseVisualStyleBackColor = true;
            this.btn_QuayLai.Click += new System.EventHandler(this.btn_QuayLai_Click);
            // 
            // btn_LamMoi
            // 
            this.btn_LamMoi.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btn_LamMoi.ForeColor = System.Drawing.Color.Black;
            this.btn_LamMoi.Location = new System.Drawing.Point(797, 103);
            this.btn_LamMoi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_LamMoi.Name = "btn_LamMoi";
            this.btn_LamMoi.Size = new System.Drawing.Size(141, 36);
            this.btn_LamMoi.TabIndex = 17;
            this.btn_LamMoi.Text = "Khởi tạo";
            this.btn_LamMoi.UseVisualStyleBackColor = true;
            this.btn_LamMoi.Click += new System.EventHandler(this.btn_LamMoi_Click);
            // 
            // btn_InDanhSachPhong
            // 
            this.btn_InDanhSachPhong.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btn_InDanhSachPhong.ForeColor = System.Drawing.Color.Black;
            this.btn_InDanhSachPhong.Location = new System.Drawing.Point(632, 103);
            this.btn_InDanhSachPhong.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_InDanhSachPhong.Name = "btn_InDanhSachPhong";
            this.btn_InDanhSachPhong.Size = new System.Drawing.Size(141, 36);
            this.btn_InDanhSachPhong.TabIndex = 16;
            this.btn_InDanhSachPhong.Text = "In danh sách";
            this.btn_InDanhSachPhong.UseVisualStyleBackColor = true;
            this.btn_InDanhSachPhong.Click += new System.EventHandler(this.btn_InDanhSachPhong_Click);
            // 
            // btn_Xoa
            // 
            this.btn_Xoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btn_Xoa.ForeColor = System.Drawing.Color.Black;
            this.btn_Xoa.Location = new System.Drawing.Point(463, 103);
            this.btn_Xoa.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_Xoa.Name = "btn_Xoa";
            this.btn_Xoa.Size = new System.Drawing.Size(141, 36);
            this.btn_Xoa.TabIndex = 15;
            this.btn_Xoa.Text = "Xóa phòng";
            this.btn_Xoa.UseVisualStyleBackColor = true;
            this.btn_Xoa.Click += new System.EventHandler(this.btn_Xoa_Click);
            // 
            // btn_Sua
            // 
            this.btn_Sua.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btn_Sua.ForeColor = System.Drawing.Color.Black;
            this.btn_Sua.Location = new System.Drawing.Point(797, 42);
            this.btn_Sua.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_Sua.Name = "btn_Sua";
            this.btn_Sua.Size = new System.Drawing.Size(141, 36);
            this.btn_Sua.TabIndex = 14;
            this.btn_Sua.Text = "Sửa";
            this.btn_Sua.UseVisualStyleBackColor = true;
            this.btn_Sua.Click += new System.EventHandler(this.btn_Sua_Click);
            // 
            // btn_Them
            // 
            this.btn_Them.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btn_Them.ForeColor = System.Drawing.Color.Black;
            this.btn_Them.Location = new System.Drawing.Point(632, 42);
            this.btn_Them.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_Them.Name = "btn_Them";
            this.btn_Them.Size = new System.Drawing.Size(141, 36);
            this.btn_Them.TabIndex = 13;
            this.btn_Them.Text = "Thêm";
            this.btn_Them.UseVisualStyleBackColor = true;
            this.btn_Them.Click += new System.EventHandler(this.btn_Them_Click);
            // 
            // btn_TimKiem
            // 
            this.btn_TimKiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btn_TimKiem.ForeColor = System.Drawing.Color.Black;
            this.btn_TimKiem.Location = new System.Drawing.Point(463, 42);
            this.btn_TimKiem.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_TimKiem.Name = "btn_TimKiem";
            this.btn_TimKiem.Size = new System.Drawing.Size(141, 36);
            this.btn_TimKiem.TabIndex = 12;
            this.btn_TimKiem.Text = "Tìm kiếm";
            this.btn_TimKiem.UseVisualStyleBackColor = true;
            this.btn_TimKiem.Click += new System.EventHandler(this.btn_TimKiem_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(29, 234);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(73, 18);
            this.label6.TabIndex = 11;
            this.label6.Text = "Trạng thái";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(29, 198);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(77, 18);
            this.label5.TabIndex = 9;
            this.label5.Text = "Đơn vị tính";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(29, 161);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(105, 18);
            this.label4.TabIndex = 8;
            this.label4.Text = "Tên loại phòng";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(29, 122);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(101, 18);
            this.label3.TabIndex = 7;
            this.label3.Text = "Mã loại phòng";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(29, 85);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 18);
            this.label2.TabIndex = 6;
            this.label2.Text = "Tên phòng";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(29, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(74, 18);
            this.label1.TabIndex = 5;
            this.label1.Text = "Mã phòng";
            // 
            // tb_DonViTinh
            // 
            this.tb_DonViTinh.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.tb_DonViTinh.Location = new System.Drawing.Point(166, 195);
            this.tb_DonViTinh.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tb_DonViTinh.Name = "tb_DonViTinh";
            this.tb_DonViTinh.Size = new System.Drawing.Size(222, 24);
            this.tb_DonViTinh.TabIndex = 4;
            this.tb_DonViTinh.TextChanged += new System.EventHandler(this.tb_DonViTinh_TextChanged);
            // 
            // tb_TenLoaiPhong
            // 
            this.tb_TenLoaiPhong.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.tb_TenLoaiPhong.Location = new System.Drawing.Point(166, 158);
            this.tb_TenLoaiPhong.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tb_TenLoaiPhong.Name = "tb_TenLoaiPhong";
            this.tb_TenLoaiPhong.Size = new System.Drawing.Size(222, 24);
            this.tb_TenLoaiPhong.TabIndex = 3;
            this.tb_TenLoaiPhong.TextChanged += new System.EventHandler(this.tb_TenLoaiPhong_TextChanged);
            // 
            // cb_MaLoaiPhong
            // 
            this.cb_MaLoaiPhong.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cb_MaLoaiPhong.FormattingEnabled = true;
            this.cb_MaLoaiPhong.Items.AddRange(new object[] {
            "01",
            "02",
            "03"});
            this.cb_MaLoaiPhong.Location = new System.Drawing.Point(166, 119);
            this.cb_MaLoaiPhong.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cb_MaLoaiPhong.Name = "cb_MaLoaiPhong";
            this.cb_MaLoaiPhong.Size = new System.Drawing.Size(222, 26);
            this.cb_MaLoaiPhong.TabIndex = 2;
            this.cb_MaLoaiPhong.SelectedIndexChanged += new System.EventHandler(this.cb_MaLoaiPhong_SelectedIndexChanged);
            this.cb_MaLoaiPhong.TextChanged += new System.EventHandler(this.cb_MaLoaiPhong_TextChanged);
            // 
            // tb_TenPhong
            // 
            this.tb_TenPhong.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.tb_TenPhong.Location = new System.Drawing.Point(166, 82);
            this.tb_TenPhong.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tb_TenPhong.Name = "tb_TenPhong";
            this.tb_TenPhong.Size = new System.Drawing.Size(222, 24);
            this.tb_TenPhong.TabIndex = 1;
            this.tb_TenPhong.TextChanged += new System.EventHandler(this.tb_TenPhong_TextChanged);
            // 
            // cb_MaPhong
            // 
            this.cb_MaPhong.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cb_MaPhong.FormattingEnabled = true;
            this.cb_MaPhong.Location = new System.Drawing.Point(166, 42);
            this.cb_MaPhong.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cb_MaPhong.Name = "cb_MaPhong";
            this.cb_MaPhong.Size = new System.Drawing.Size(222, 26);
            this.cb_MaPhong.TabIndex = 0;
            this.cb_MaPhong.SelectedIndexChanged += new System.EventHandler(this.cb_MaPhong_SelectedIndexChanged);
            this.cb_MaPhong.TextChanged += new System.EventHandler(this.cb_MaPhong_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.label7.ForeColor = System.Drawing.Color.Red;
            this.label7.Location = new System.Drawing.Point(499, 311);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(143, 20);
            this.label7.TabIndex = 2;
            this.label7.Text = "Thông tin phòng";
            // 
            // dgv_ThongTinPhong
            // 
            this.dgv_ThongTinPhong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_ThongTinPhong.Location = new System.Drawing.Point(12, 350);
            this.dgv_ThongTinPhong.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgv_ThongTinPhong.Name = "dgv_ThongTinPhong";
            this.dgv_ThongTinPhong.RowHeadersWidth = 62;
            this.dgv_ThongTinPhong.RowTemplate.Height = 28;
            this.dgv_ThongTinPhong.Size = new System.Drawing.Size(1085, 173);
            this.dgv_ThongTinPhong.TabIndex = 3;
            this.dgv_ThongTinPhong.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_ThongTinPhong_CellContentClick_1);
            // 
            // Phong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1108, 524);
            this.Controls.Add(this.dgv_ThongTinPhong);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Phong";
            this.Text = "Quản lí phòng";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_ThongTinPhong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblChiTietHoaDonBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox tb_TenPhong;
        private System.Windows.Forms.ComboBox cb_MaPhong;
        private System.Windows.Forms.TextBox tb_DonViTinh;
        private System.Windows.Forms.TextBox tb_TenLoaiPhong;
        private System.Windows.Forms.ComboBox cb_MaLoaiPhong;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_QuayLai;
        private System.Windows.Forms.Button btn_LamMoi;
        private System.Windows.Forms.Button btn_InDanhSachPhong;
        private System.Windows.Forms.Button btn_Xoa;
        private System.Windows.Forms.Button btn_Sua;
        private System.Windows.Forms.Button btn_Them;
        private System.Windows.Forms.Button btn_TimKiem;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cb_TrangThai;
        private System.Windows.Forms.DataGridView dgv_ThongTinPhong;
        private System.Windows.Forms.BindingSource tblChiTietHoaDonBindingSource;
        
    }
}

