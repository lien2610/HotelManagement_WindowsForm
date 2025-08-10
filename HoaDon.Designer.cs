namespace HoaDon
{
    partial class HoaDon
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
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.cbb_LP = new System.Windows.Forms.ComboBox();
            this.mtb_numday = new System.Windows.Forms.MaskedTextBox();
            this.mtb_sale = new System.Windows.Forms.MaskedTextBox();
            this.mtb_Gia = new System.Windows.Forms.MaskedTextBox();
            this.cbb_MaP = new System.Windows.Forms.ComboBox();
            this.bt_back = new System.Windows.Forms.Button();
            this.bt_cancelHD = new System.Windows.Forms.Button();
            this.bt_print = new System.Windows.Forms.Button();
            this.bt_Add = new System.Windows.Forms.Button();
            this.bt_edit = new System.Windows.Forms.Button();
            this.dtgv_CTHD = new System.Windows.Forms.DataGridView();
            this.Ma_HD = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MaP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SoNgay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GiaThue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GiamGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.bt_search = new System.Windows.Forms.Button();
            this.tb_MaHD = new System.Windows.Forms.TextBox();
            this.cbb_MaNV = new System.Windows.Forms.ComboBox();
            this.mtb_Ngaylap = new System.Windows.Forms.MaskedTextBox();
            this.cbb_MaKH = new System.Windows.Forms.ComboBox();
            this.dtgv_HD = new System.Windows.Forms.DataGridView();
            this.MaHD = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MaNV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MaKH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NgayLap = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bt_AddR = new System.Windows.Forms.Button();
            this.bt_editR = new System.Windows.Forms.Button();
            this.bt_delR = new System.Windows.Forms.Button();
            this.bt_delHD = new System.Windows.Forms.Button();
            this.bt_cancelCTHD = new System.Windows.Forms.Button();
            this.bt_print_DSHD = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_CTHD)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_HD)).BeginInit();
            this.SuspendLayout();
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(44, 280);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(67, 16);
            this.label6.TabIndex = 5;
            this.label6.Text = "Mã phòng";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(44, 240);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(74, 16);
            this.label7.TabIndex = 6;
            this.label7.Text = "Loại phòng";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(44, 360);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(57, 16);
            this.label9.TabIndex = 8;
            this.label9.Text = "Số ngày";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(44, 320);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(56, 16);
            this.label10.TabIndex = 9;
            this.label10.Text = "Giá thuê";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(44, 400);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(61, 16);
            this.label11.TabIndex = 10;
            this.label11.Text = "Giảm giá";
            // 
            // cbb_LP
            // 
            this.cbb_LP.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbb_LP.FormattingEnabled = true;
            this.cbb_LP.Location = new System.Drawing.Point(160, 240);
            this.cbb_LP.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbb_LP.Name = "cbb_LP";
            this.cbb_LP.Size = new System.Drawing.Size(160, 24);
            this.cbb_LP.TabIndex = 22;
            this.cbb_LP.SelectedIndexChanged += new System.EventHandler(this.cbb_LP_SelectedIndexChanged);
            // 
            // mtb_numday
            // 
            this.mtb_numday.Location = new System.Drawing.Point(160, 360);
            this.mtb_numday.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.mtb_numday.Mask = "000";
            this.mtb_numday.Name = "mtb_numday";
            this.mtb_numday.Size = new System.Drawing.Size(72, 22);
            this.mtb_numday.TabIndex = 24;
            this.mtb_numday.ValidatingType = typeof(int);
            this.mtb_numday.TextChanged += new System.EventHandler(this.mtb_numday_TextChanged);
            this.mtb_numday.Validating += new System.ComponentModel.CancelEventHandler(this.mtb_numday_Validating);
            // 
            // mtb_sale
            // 
            this.mtb_sale.Location = new System.Drawing.Point(160, 400);
            this.mtb_sale.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.mtb_sale.Mask = "000";
            this.mtb_sale.Name = "mtb_sale";
            this.mtb_sale.Size = new System.Drawing.Size(72, 22);
            this.mtb_sale.TabIndex = 25;
            this.mtb_sale.ValidatingType = typeof(int);
            this.mtb_sale.TextChanged += new System.EventHandler(this.mtb_sale_TextChanged);
            this.mtb_sale.Validating += new System.ComponentModel.CancelEventHandler(this.mtb_sale_Validating);
            // 
            // mtb_Gia
            // 
            this.mtb_Gia.Location = new System.Drawing.Point(160, 320);
            this.mtb_Gia.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.mtb_Gia.Mask = "000000000";
            this.mtb_Gia.Name = "mtb_Gia";
            this.mtb_Gia.Size = new System.Drawing.Size(160, 22);
            this.mtb_Gia.TabIndex = 26;
            this.mtb_Gia.ValidatingType = typeof(int);
            this.mtb_Gia.TextChanged += new System.EventHandler(this.mtb_Gia_TextChanged);
            this.mtb_Gia.Validating += new System.ComponentModel.CancelEventHandler(this.mtb_Gia_Validating);
            // 
            // cbb_MaP
            // 
            this.cbb_MaP.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbb_MaP.FormattingEnabled = true;
            this.cbb_MaP.Location = new System.Drawing.Point(160, 280);
            this.cbb_MaP.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbb_MaP.Name = "cbb_MaP";
            this.cbb_MaP.Size = new System.Drawing.Size(160, 24);
            this.cbb_MaP.TabIndex = 28;
            this.cbb_MaP.SelectedIndexChanged += new System.EventHandler(this.cbb_MaP_SelectedIndexChanged);
            // 
            // bt_back
            // 
            this.bt_back.Location = new System.Drawing.Point(956, 440);
            this.bt_back.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.bt_back.Name = "bt_back";
            this.bt_back.Size = new System.Drawing.Size(133, 32);
            this.bt_back.TabIndex = 11;
            this.bt_back.Text = "Quay lại";
            this.bt_back.UseVisualStyleBackColor = true;
            this.bt_back.Click += new System.EventHandler(this.bt_back_Click);
            // 
            // bt_cancelHD
            // 
            this.bt_cancelHD.Location = new System.Drawing.Point(351, 184);
            this.bt_cancelHD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.bt_cancelHD.Name = "bt_cancelHD";
            this.bt_cancelHD.Size = new System.Drawing.Size(116, 32);
            this.bt_cancelHD.TabIndex = 12;
            this.bt_cancelHD.Text = "Khởi tạo";
            this.bt_cancelHD.UseVisualStyleBackColor = true;
            this.bt_cancelHD.Click += new System.EventHandler(this.bt_cancelHD_Click);
            // 
            // bt_print
            // 
            this.bt_print.Location = new System.Drawing.Point(773, 440);
            this.bt_print.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.bt_print.Name = "bt_print";
            this.bt_print.Size = new System.Drawing.Size(133, 32);
            this.bt_print.TabIndex = 13;
            this.bt_print.Text = "In hóa đơn";
            this.bt_print.UseVisualStyleBackColor = true;
            this.bt_print.Click += new System.EventHandler(this.bt_print_Click);
            // 
            // bt_Add
            // 
            this.bt_Add.Location = new System.Drawing.Point(351, 104);
            this.bt_Add.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.bt_Add.Name = "bt_Add";
            this.bt_Add.Size = new System.Drawing.Size(116, 32);
            this.bt_Add.TabIndex = 14;
            this.bt_Add.Text = "Thêm hóa đơn";
            this.bt_Add.UseVisualStyleBackColor = true;
            this.bt_Add.Click += new System.EventHandler(this.bt_Add_Click);
            // 
            // bt_edit
            // 
            this.bt_edit.Location = new System.Drawing.Point(351, 64);
            this.bt_edit.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.bt_edit.Name = "bt_edit";
            this.bt_edit.Size = new System.Drawing.Size(116, 32);
            this.bt_edit.TabIndex = 16;
            this.bt_edit.Text = "Chỉnh sửa";
            this.bt_edit.UseVisualStyleBackColor = true;
            this.bt_edit.Click += new System.EventHandler(this.bt_edit_Click);
            // 
            // dtgv_CTHD
            // 
            this.dtgv_CTHD.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_CTHD.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Ma_HD,
            this.MaP,
            this.SoNgay,
            this.GiaThue,
            this.GiamGia});
            this.dtgv_CTHD.Location = new System.Drawing.Point(366, 240);
            this.dtgv_CTHD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtgv_CTHD.Name = "dtgv_CTHD";
            this.dtgv_CTHD.RowHeadersWidth = 62;
            this.dtgv_CTHD.RowTemplate.Height = 28;
            this.dtgv_CTHD.Size = new System.Drawing.Size(723, 176);
            this.dtgv_CTHD.TabIndex = 31;
            this.dtgv_CTHD.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgv_CTHD_CellClick);
            // 
            // Ma_HD
            // 
            this.Ma_HD.HeaderText = "MaHD";
            this.Ma_HD.MinimumWidth = 8;
            this.Ma_HD.Name = "Ma_HD";
            this.Ma_HD.ReadOnly = true;
            this.Ma_HD.Width = 150;
            // 
            // MaP
            // 
            this.MaP.HeaderText = "MaP";
            this.MaP.MinimumWidth = 8;
            this.MaP.Name = "MaP";
            this.MaP.ReadOnly = true;
            this.MaP.Width = 150;
            // 
            // SoNgay
            // 
            this.SoNgay.HeaderText = "SoNgay";
            this.SoNgay.MinimumWidth = 8;
            this.SoNgay.Name = "SoNgay";
            this.SoNgay.ReadOnly = true;
            this.SoNgay.Width = 150;
            // 
            // GiaThue
            // 
            this.GiaThue.HeaderText = "GiaThue";
            this.GiaThue.MinimumWidth = 8;
            this.GiaThue.Name = "GiaThue";
            this.GiaThue.ReadOnly = true;
            this.GiaThue.Width = 150;
            // 
            // GiamGia
            // 
            this.GiamGia.HeaderText = "GiamGia";
            this.GiamGia.MinimumWidth = 8;
            this.GiamGia.Name = "GiamGia";
            this.GiamGia.Width = 150;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(44, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mã hóa đơn";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(44, 104);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(86, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Mã nhân viên";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(44, 144);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Ngày lập";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(44, 64);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(98, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Mã khách hàng";
            // 
            // bt_search
            // 
            this.bt_search.Location = new System.Drawing.Point(351, 24);
            this.bt_search.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.bt_search.Name = "bt_search";
            this.bt_search.Size = new System.Drawing.Size(116, 32);
            this.bt_search.TabIndex = 15;
            this.bt_search.Text = "Tìm kiếm";
            this.bt_search.UseVisualStyleBackColor = true;
            this.bt_search.Click += new System.EventHandler(this.bt_search_Click);
            // 
            // tb_MaHD
            // 
            this.tb_MaHD.Location = new System.Drawing.Point(160, 24);
            this.tb_MaHD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tb_MaHD.Name = "tb_MaHD";
            this.tb_MaHD.Size = new System.Drawing.Size(160, 22);
            this.tb_MaHD.TabIndex = 17;
            this.tb_MaHD.TextChanged += new System.EventHandler(this.tb_MaHD_TextChanged);
            // 
            // cbb_MaNV
            // 
            this.cbb_MaNV.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbb_MaNV.FormattingEnabled = true;
            this.cbb_MaNV.Location = new System.Drawing.Point(160, 110);
            this.cbb_MaNV.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbb_MaNV.Name = "cbb_MaNV";
            this.cbb_MaNV.Size = new System.Drawing.Size(160, 24);
            this.cbb_MaNV.TabIndex = 20;
            this.cbb_MaNV.TextChanged += new System.EventHandler(this.cbb_MaNV_TextChanged);
            // 
            // mtb_Ngaylap
            // 
            this.mtb_Ngaylap.Location = new System.Drawing.Point(160, 144);
            this.mtb_Ngaylap.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.mtb_Ngaylap.Mask = "00/00/0000";
            this.mtb_Ngaylap.Name = "mtb_Ngaylap";
            this.mtb_Ngaylap.Size = new System.Drawing.Size(107, 22);
            this.mtb_Ngaylap.TabIndex = 23;
            this.mtb_Ngaylap.ValidatingType = typeof(System.DateTime);
            this.mtb_Ngaylap.TextChanged += new System.EventHandler(this.mtb_Ngaylap_TextChanged);
            this.mtb_Ngaylap.Validating += new System.ComponentModel.CancelEventHandler(this.mtb_Ngaylap_Validating);
            // 
            // cbb_MaKH
            // 
            this.cbb_MaKH.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbb_MaKH.FormattingEnabled = true;
            this.cbb_MaKH.Location = new System.Drawing.Point(160, 64);
            this.cbb_MaKH.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbb_MaKH.Name = "cbb_MaKH";
            this.cbb_MaKH.Size = new System.Drawing.Size(160, 24);
            this.cbb_MaKH.TabIndex = 27;
            this.cbb_MaKH.TextChanged += new System.EventHandler(this.cbb_MaKH_TextChanged);
            // 
            // dtgv_HD
            // 
            this.dtgv_HD.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_HD.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MaHD,
            this.MaNV,
            this.MaKH,
            this.NgayLap});
            this.dtgv_HD.Location = new System.Drawing.Point(498, 24);
            this.dtgv_HD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtgv_HD.Name = "dtgv_HD";
            this.dtgv_HD.RowHeadersWidth = 62;
            this.dtgv_HD.RowTemplate.Height = 28;
            this.dtgv_HD.Size = new System.Drawing.Size(591, 192);
            this.dtgv_HD.TabIndex = 30;
            this.dtgv_HD.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgv_HD_CellClick);
            // 
            // MaHD
            // 
            this.MaHD.HeaderText = "MaHD";
            this.MaHD.MinimumWidth = 8;
            this.MaHD.Name = "MaHD";
            this.MaHD.ReadOnly = true;
            this.MaHD.Width = 150;
            // 
            // MaNV
            // 
            this.MaNV.HeaderText = "MaNV";
            this.MaNV.MinimumWidth = 8;
            this.MaNV.Name = "MaNV";
            this.MaNV.ReadOnly = true;
            this.MaNV.Width = 150;
            // 
            // MaKH
            // 
            this.MaKH.HeaderText = "MaKH";
            this.MaKH.MinimumWidth = 8;
            this.MaKH.Name = "MaKH";
            this.MaKH.ReadOnly = true;
            this.MaKH.Width = 150;
            // 
            // NgayLap
            // 
            this.NgayLap.HeaderText = "NgayLap";
            this.NgayLap.MinimumWidth = 8;
            this.NgayLap.Name = "NgayLap";
            this.NgayLap.ReadOnly = true;
            this.NgayLap.Width = 150;
            // 
            // bt_AddR
            // 
            this.bt_AddR.Location = new System.Drawing.Point(44, 440);
            this.bt_AddR.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.bt_AddR.Name = "bt_AddR";
            this.bt_AddR.Size = new System.Drawing.Size(133, 32);
            this.bt_AddR.TabIndex = 33;
            this.bt_AddR.Text = "Thêm phòng";
            this.bt_AddR.UseVisualStyleBackColor = true;
            this.bt_AddR.Click += new System.EventHandler(this.bt_AddR_Click);
            // 
            // bt_editR
            // 
            this.bt_editR.Location = new System.Drawing.Point(227, 440);
            this.bt_editR.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.bt_editR.Name = "bt_editR";
            this.bt_editR.Size = new System.Drawing.Size(133, 32);
            this.bt_editR.TabIndex = 34;
            this.bt_editR.Text = "Sửa Phòng";
            this.bt_editR.UseVisualStyleBackColor = true;
            this.bt_editR.Click += new System.EventHandler(this.bt_editR_Click);
            // 
            // bt_delR
            // 
            this.bt_delR.Location = new System.Drawing.Point(409, 440);
            this.bt_delR.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.bt_delR.Name = "bt_delR";
            this.bt_delR.Size = new System.Drawing.Size(133, 32);
            this.bt_delR.TabIndex = 35;
            this.bt_delR.Text = "Xóa phòng";
            this.bt_delR.UseVisualStyleBackColor = true;
            this.bt_delR.Click += new System.EventHandler(this.bt_delR_Click);
            // 
            // bt_delHD
            // 
            this.bt_delHD.Location = new System.Drawing.Point(351, 144);
            this.bt_delHD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.bt_delHD.Name = "bt_delHD";
            this.bt_delHD.Size = new System.Drawing.Size(116, 32);
            this.bt_delHD.TabIndex = 36;
            this.bt_delHD.Text = "Xóa hóa đơn";
            this.bt_delHD.UseVisualStyleBackColor = true;
            this.bt_delHD.Click += new System.EventHandler(this.bt_delHD_Click);
            // 
            // bt_cancelCTHD
            // 
            this.bt_cancelCTHD.Location = new System.Drawing.Point(591, 440);
            this.bt_cancelCTHD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.bt_cancelCTHD.Name = "bt_cancelCTHD";
            this.bt_cancelCTHD.Size = new System.Drawing.Size(133, 32);
            this.bt_cancelCTHD.TabIndex = 37;
            this.bt_cancelCTHD.Text = "Hủy phòng";
            this.bt_cancelCTHD.UseVisualStyleBackColor = true;
            this.bt_cancelCTHD.Click += new System.EventHandler(this.bt_cancelCTHD_Click);
            // 
            // bt_print_DSHD
            // 
            this.bt_print_DSHD.Location = new System.Drawing.Point(160, 184);
            this.bt_print_DSHD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.bt_print_DSHD.Name = "bt_print_DSHD";
            this.bt_print_DSHD.Size = new System.Drawing.Size(116, 32);
            this.bt_print_DSHD.TabIndex = 38;
            this.bt_print_DSHD.Text = "DS Hóa đơn";
            this.bt_print_DSHD.UseVisualStyleBackColor = true;
            this.bt_print_DSHD.Click += new System.EventHandler(this.bt_print_DSHD_Click);
            // 
            // HoaDon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1114, 491);
            this.Controls.Add(this.bt_print_DSHD);
            this.Controls.Add(this.bt_cancelCTHD);
            this.Controls.Add(this.bt_delHD);
            this.Controls.Add(this.bt_delR);
            this.Controls.Add(this.bt_editR);
            this.Controls.Add(this.bt_AddR);
            this.Controls.Add(this.mtb_Ngaylap);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cbb_MaKH);
            this.Controls.Add(this.cbb_MaNV);
            this.Controls.Add(this.dtgv_HD);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tb_MaHD);
            this.Controls.Add(this.dtgv_CTHD);
            this.Controls.Add(this.bt_search);
            this.Controls.Add(this.cbb_MaP);
            this.Controls.Add(this.mtb_Gia);
            this.Controls.Add(this.mtb_sale);
            this.Controls.Add(this.mtb_numday);
            this.Controls.Add(this.cbb_LP);
            this.Controls.Add(this.bt_edit);
            this.Controls.Add(this.bt_Add);
            this.Controls.Add(this.bt_print);
            this.Controls.Add(this.bt_cancelHD);
            this.Controls.Add(this.bt_back);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "HoaDon";
            this.Text = " ";
            this.Load += new System.EventHandler(this.HoaDon_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_CTHD)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_HD)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cbb_LP;
        private System.Windows.Forms.MaskedTextBox mtb_numday;
        private System.Windows.Forms.MaskedTextBox mtb_sale;
        private System.Windows.Forms.MaskedTextBox mtb_Gia;
        private System.Windows.Forms.ComboBox cbb_MaP;
        private System.Windows.Forms.Button bt_back;
        private System.Windows.Forms.Button bt_cancelHD;
        private System.Windows.Forms.Button bt_print;
        private System.Windows.Forms.Button bt_Add;
        private System.Windows.Forms.Button bt_edit;
        private System.Windows.Forms.DataGridView dtgv_CTHD;
        private System.Windows.Forms.DataGridViewTextBoxColumn Ma_HD;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaP;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoNgay;
        private System.Windows.Forms.DataGridViewTextBoxColumn GiaThue;
        private System.Windows.Forms.DataGridViewTextBoxColumn GiamGia;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button bt_search;
        private System.Windows.Forms.TextBox tb_MaHD;
        private System.Windows.Forms.ComboBox cbb_MaNV;
        private System.Windows.Forms.MaskedTextBox mtb_Ngaylap;
        private System.Windows.Forms.ComboBox cbb_MaKH;
        private System.Windows.Forms.DataGridView dtgv_HD;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaHD;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaNV;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaKH;
        private System.Windows.Forms.DataGridViewTextBoxColumn NgayLap;
        private System.Windows.Forms.Button bt_AddR;
        private System.Windows.Forms.Button bt_editR;
        private System.Windows.Forms.Button bt_delR;
        private System.Windows.Forms.Button bt_delHD;
        private System.Windows.Forms.Button bt_cancelCTHD;
        private System.Windows.Forms.Button bt_print_DSHD;
    }
}

