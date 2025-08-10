using HoaDon;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTLQLKS
{

    public partial class Form_DangNhap : Form
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["QLTP"].ConnectionString;

        public Form_DangNhap()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection (connectionString))
            {
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "Check_TK";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@tentk", tb_tentk.Text);
                    conn.Open();
                    bool i = (cmd.ExecuteScalar() != null);
                    
                    if (i)
                    {
                        SqlDataReader reader = cmd.ExecuteReader();
                        while(reader.Read())
                        {
                            if (tb_tentk.Text == "admin" && tb_mk.Text == reader["MatKhau"].ToString())
                            {
                                Admin_Manage form = new Admin_Manage(tb_tentk.Text);
                                MessageBox.Show("Đăng nhập thành công!");

                                form.Show();
                                this.Hide();
                            }
                            else if (tb_mk.Text == reader["MatKhau"].ToString())
                            {
                                User_Manage form1 = new User_Manage();
                                MessageBox.Show("Đăng nhập thành công!");

                                form1.Show();

                                this.Hide();
                            }  
                            else
                            {
                                MessageBox.Show("Sai mật khẩu, mời nhập lại");
                                tb_mk.Clear();
                                tb_tentk.Clear();
                            }    
                        } 
                    }   
                    else
                    {
                        MessageBox.Show("Tài khoản không hợp lệ, mời nhập lại");
                        tb_tentk.Clear();
                        tb_mk.Clear ();
                    }
                    conn.Close();
                }    
            }    
            
            
        }

        private void Form_DangNhap_Load(object sender, EventArgs e)
        {

        }
    }
}
