using BaiTapLonHSK;
using BTL_HSK;
using BTLQLKS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp_QLKhachHang;

namespace HoaDon
{
    public partial class Admin_Manage : Form
    {
        private string tentk;
        public Admin_Manage()
        {
            InitializeComponent();
        }
        public Admin_Manage(string tentk)
        {
            InitializeComponent();
            this.tentk = tentk;
        }

        private void F_Manage_Load(object sender, EventArgs e)
        {

        }
        private void bt_HD_Click(object sender, EventArgs e)
        {
            HoaDon hoaDon = new HoaDon(tentk);
            hoaDon.Show();
            this.Hide();
        }

        private void bt_exit_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }

        private void bt_NV_Click(object sender, EventArgs e)
        {
            NhanVien form1 = new NhanVien(tentk);
            form1.Show();
            this.Hide();
        }

        private void bt_KH_Click(object sender, EventArgs e)
        {
            KhachHang khachHang = new KhachHang(tentk);
            khachHang.Show();
            this.Hide();
        }

        private void bt_room_Click(object sender, EventArgs e)
        {
            Phong phong = new Phong(tentk);
            phong.Show();
            this.Hide();
        }

        private void btn_quanliTK_Click(object sender, EventArgs e)
        {
            FormTaiKhoan form = new FormTaiKhoan(tentk);
            form.Show();
            this.Hide();
        }
    }
}
