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
    public partial class FormTaiKhoan : Form
    {
        private string tentk;
        private string connectionString = ConfigurationManager.ConnectionStrings["QLTP"].ConnectionString;

        public FormTaiKhoan()
        {
            InitializeComponent();
        }

        public FormTaiKhoan(string tentk)
        {
            InitializeComponent();
            this.tentk = tentk;
        }

        private void FormTaiKhoan_Load(object sender, EventArgs e)
        {
            LoadDataGirdView();
        }

        
        private void LoadDataGirdView()
        {
            string query = "select TenTaiKhoan as[Tên tài Khoản], MatKhau as [Mật Khẩu] from TaiKhoan where TenTaiKhoan != 'admin'";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dgv_dstk.DataSource = table;
                }
                connection.Close();
            }
        }

        private void dgv_dstk_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = new DataGridViewRow();
            row = dgv_dstk.Rows[e.RowIndex];
            tb_tk.Text = Convert.ToString(row.Cells["Tên tài khoản"].Value);
            tb_mk.Text = Convert.ToString(row.Cells["Mật khẩu"].Value);
        }

        private void btn_quaylai_Click(object sender, EventArgs e)
        {
            if (tentk == "admin")
            {
                Admin_Manage manage = new Admin_Manage(tentk);
                manage.Show();
                this.Hide();
            }
            else
            {
                User_Manage user = new User_Manage();
                user.Show();
                this.Hide();
            }
        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = conn.CreateCommand())
                {

                    cmd.CommandText = "ThemTK";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@tentk", tb_tk.Text);
                    cmd.Parameters.AddWithValue("@mk", tb_mk.Text);
                    cmd.ExecuteNonQuery();
                }
                conn.Close();
                MessageBox.Show("Thêm mới thành công!");
                LoadDataGirdView();
            }
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    conn.Open();
                    cmd.CommandText = "SuaTK";
                    cmd.CommandType = CommandType.StoredProcedure; ;
                    cmd.Parameters.AddWithValue("@tentk", tb_tk.Text);
                    cmd.Parameters.AddWithValue("@mk", tb_mk.Text);
                    cmd.ExecuteNonQuery();
                    conn.Close();
                    MessageBox.Show("Đã sửa tài khoản thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDataGirdView();
                }
            }
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            string tentk = tb_tk.Text;
            DialogResult dia = MessageBox.Show("Có muốn xóa tài khoản " + tentk + " không?",
                "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dia == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "XoaTK";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@tentk", tentk);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();

                        MessageBox.Show("Xóa tài khoản thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDataGirdView();
                    }
                }

            }
        }

        private void btn_khoitao_Click(object sender, EventArgs e)
        {
            tb_mk.Clear();
            tb_tk.Clear();
            LoadDataGirdView();
        }
    }
}
