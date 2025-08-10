namespace HoaDon
{
    partial class Admin_Manage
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
            this.bt_NV = new System.Windows.Forms.Button();
            this.bt_KH = new System.Windows.Forms.Button();
            this.bt_room = new System.Windows.Forms.Button();
            this.bt_HD = new System.Windows.Forms.Button();
            this.bt_exit = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_quanliTK = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // bt_NV
            // 
            this.bt_NV.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_NV.Location = new System.Drawing.Point(44, 80);
            this.bt_NV.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.bt_NV.Name = "bt_NV";
            this.bt_NV.Size = new System.Drawing.Size(222, 100);
            this.bt_NV.TabIndex = 0;
            this.bt_NV.Text = "Quản lí nhân viên";
            this.bt_NV.UseVisualStyleBackColor = true;
            this.bt_NV.Click += new System.EventHandler(this.bt_NV_Click);
            // 
            // bt_KH
            // 
            this.bt_KH.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_KH.Location = new System.Drawing.Point(311, 80);
            this.bt_KH.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.bt_KH.Name = "bt_KH";
            this.bt_KH.Size = new System.Drawing.Size(222, 100);
            this.bt_KH.TabIndex = 1;
            this.bt_KH.Text = "Quản lí khách hàng";
            this.bt_KH.UseVisualStyleBackColor = true;
            this.bt_KH.Click += new System.EventHandler(this.bt_KH_Click);
            // 
            // bt_room
            // 
            this.bt_room.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_room.Location = new System.Drawing.Point(44, 220);
            this.bt_room.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.bt_room.Name = "bt_room";
            this.bt_room.Size = new System.Drawing.Size(222, 100);
            this.bt_room.TabIndex = 2;
            this.bt_room.Text = "Quản lí phòng";
            this.bt_room.UseVisualStyleBackColor = true;
            this.bt_room.Click += new System.EventHandler(this.bt_room_Click);
            // 
            // bt_HD
            // 
            this.bt_HD.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_HD.Location = new System.Drawing.Point(311, 220);
            this.bt_HD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.bt_HD.Name = "bt_HD";
            this.bt_HD.Size = new System.Drawing.Size(222, 100);
            this.bt_HD.TabIndex = 3;
            this.bt_HD.Text = "Hóa đơn";
            this.bt_HD.UseVisualStyleBackColor = true;
            this.bt_HD.Click += new System.EventHandler(this.bt_HD_Click);
            // 
            // bt_exit
            // 
            this.bt_exit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_exit.Location = new System.Drawing.Point(311, 346);
            this.bt_exit.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.bt_exit.Name = "bt_exit";
            this.bt_exit.Size = new System.Drawing.Size(222, 100);
            this.bt_exit.TabIndex = 4;
            this.bt_exit.Text = "Đăng xuất";
            this.bt_exit.UseVisualStyleBackColor = true;
            this.bt_exit.Click += new System.EventHandler(this.bt_exit_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(184, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(197, 29);
            this.label1.TabIndex = 5;
            this.label1.Text = "Danh mục quản lí";
            // 
            // btn_quanliTK
            // 
            this.btn_quanliTK.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_quanliTK.Location = new System.Drawing.Point(44, 346);
            this.btn_quanliTK.Name = "btn_quanliTK";
            this.btn_quanliTK.Size = new System.Drawing.Size(222, 100);
            this.btn_quanliTK.TabIndex = 6;
            this.btn_quanliTK.Text = "Quản lí tài khoản";
            this.btn_quanliTK.UseVisualStyleBackColor = true;
            this.btn_quanliTK.Click += new System.EventHandler(this.btn_quanliTK_Click);
            // 
            // Admin_Manage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(588, 475);
            this.Controls.Add(this.btn_quanliTK);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.bt_exit);
            this.Controls.Add(this.bt_HD);
            this.Controls.Add(this.bt_room);
            this.Controls.Add(this.bt_KH);
            this.Controls.Add(this.bt_NV);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Admin_Manage";
            this.Text = "Quản lí chung";
            this.Load += new System.EventHandler(this.F_Manage_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button bt_NV;
        private System.Windows.Forms.Button bt_KH;
        private System.Windows.Forms.Button bt_room;
        private System.Windows.Forms.Button bt_HD;
        private System.Windows.Forms.Button bt_exit;
        private System.Windows.Forms.Label label1;
        #region Windows Form Designer generated code


        #endregion

        private System.Windows.Forms.Button btn_quanliTK;
    }
}