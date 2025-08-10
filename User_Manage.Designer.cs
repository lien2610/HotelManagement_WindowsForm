namespace HoaDon
{
    partial class User_Manage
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
            this.button1 = new System.Windows.Forms.Button();
            this.btn_qlhd = new System.Windows.Forms.Button();
            this.btn_thoat = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(66, 68);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(160, 110);
            this.button1.TabIndex = 0;
            this.button1.Text = "Quản lý khách hàng";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btn_qlhd
            // 
            this.btn_qlhd.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_qlhd.Location = new System.Drawing.Point(340, 68);
            this.btn_qlhd.Name = "btn_qlhd";
            this.btn_qlhd.Size = new System.Drawing.Size(160, 110);
            this.btn_qlhd.TabIndex = 1;
            this.btn_qlhd.Text = "Quản lý hóa đơn";
            this.btn_qlhd.UseVisualStyleBackColor = true;
            this.btn_qlhd.Click += new System.EventHandler(this.btn_qlhd_Click);
            // 
            // btn_thoat
            // 
            this.btn_thoat.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_thoat.Location = new System.Drawing.Point(229, 232);
            this.btn_thoat.Name = "btn_thoat";
            this.btn_thoat.Size = new System.Drawing.Size(120, 50);
            this.btn_thoat.TabIndex = 2;
            this.btn_thoat.Text = "Đăng xuất";
            this.btn_thoat.UseVisualStyleBackColor = true;
            this.btn_thoat.Click += new System.EventHandler(this.btn_thoat_Click);
            // 
            // User_Manage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(585, 332);
            this.Controls.Add(this.btn_thoat);
            this.Controls.Add(this.btn_qlhd);
            this.Controls.Add(this.button1);
            this.Name = "User_Manage";
            this.Text = "User_Manage";
            this.Load += new System.EventHandler(this.User_Manage_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btn_qlhd;
        private System.Windows.Forms.Button btn_thoat;
    }
}