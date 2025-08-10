using BTLQLKS;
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

namespace BTL_HSK
{
    public partial class NhanVien : Form
    {
        private string tentk;
        private string connectionString = ConfigurationManager.ConnectionStrings["QLTP"].ConnectionString;
        private bool gioiTinh;
        private ErrorProvider errorProvider = new ErrorProvider();
        public NhanVien()
        {
            InitializeComponent();
        }
        public NhanVien(string tentk)
        {

            InitializeComponent();
            this.tentk = tentk;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            btn_sua.Enabled = false;
            btn_xoa.Enabled = false;
            btn_inttnv.Enabled = false;
            btn_them.Enabled = false;
            LoadDataGirdView();
        }

        private void LoadDataGirdView()
        {
            string query = "select sMaNV as [Mã nhân viên], sTenNV as [Tên nhân viên], bGioiTinh as [Giới tính], sDiaChi as [Địa chỉ], sSDT as [Số điện thoại], dNgaySinh as [Ngày sinh], sChucVu as [Chức vụ] from tblNhanVien";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dgv_ttnv.DataSource = table;
                }
                connection.Close();
            }
        }
        private void reset()
        {
            tb_manv.Clear();
            tb_tennv.Clear();
            rb_nam.Checked = false;
            rb_nu.Checked = false;
            tb_sdt.Clear();
            tb_diachi.Clear();
            tb_chucvu.Clear();
            tb_manv.Focus();
        }

        private static bool CheckKhoaChinh_NhanVien(string connection, string manv)
        {
            string checkID_proc = "CheckKhoaChinh_tblNhanVien";
            using (SqlConnection conn = new SqlConnection())
            {
                conn.ConnectionString = connection;
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = checkID_proc;
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@manv", manv);
                    conn.Open();
                    bool i = (cmd.ExecuteScalar() != null); //true -> ma đã tồn tại
                    conn.Close();
                    if (i)
                    {
                        
                        return false;
                    }
                    else { return true; }
                }
            }
        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            if (rb_nam.Checked == true)
            {
                gioiTinh = true;
            }
            else if (rb_nu.Checked == true)
            {
                gioiTinh = false;
            }
            string manv = tb_manv.Text;
            if (CheckKhoaChinh_NhanVien(connectionString, manv) == false)
            {
                MessageBox.Show("Mã nhân viên này đã tồn tại!");
            }
            else
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = conn.CreateCommand())
                    {

                        cmd.CommandText = "ThemNV";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@manv", SqlDbType.NVarChar).Value = tb_manv.Text;
                        cmd.Parameters.Add("@tennv", SqlDbType.NVarChar).Value = tb_tennv.Text;
                        cmd.Parameters.AddWithValue("@gioitinh", gioiTinh);
                        cmd.Parameters.AddWithValue("@diachi", tb_diachi.Text);
                        cmd.Parameters.AddWithValue("@sdt", tb_sdt.Text);
                        cmd.Parameters.AddWithValue("@ngaysinh", dt_ngaysinh.Value.ToString("yyyy/MM/dd"));
                        cmd.ExecuteNonQuery();

                    }
                    conn.Close();
                    MessageBox.Show("Thêm mới thành công!");
                    LoadDataGirdView();
                    reset();
                }
            }
        }
        
        private void btn_sua_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    conn.Open();
                    cmd.CommandText = "SuaNV";
                    cmd.CommandType = CommandType.StoredProcedure; ;

                    cmd.Parameters.Add("@manv", SqlDbType.NVarChar).Value = tb_manv.Text;
                    cmd.Parameters.Add("@tennv", SqlDbType.NVarChar).Value = tb_tennv.Text;
                    cmd.Parameters.AddWithValue("@gioitinh", gioiTinh);
                    cmd.Parameters.AddWithValue("@diachi", tb_diachi.Text);
                    cmd.Parameters.AddWithValue("@sdt", tb_sdt.Text);
                    cmd.Parameters.AddWithValue("@ngaysinh", dt_ngaysinh.Value.ToString("yyyy/MM/dd"));
                    cmd.Parameters.AddWithValue("@chucvu", tb_chucvu.Text);
                    cmd.ExecuteNonQuery();
                    
                    
                    conn.Close();
                    if (rb_nam.Checked == true)
                    {
                        gioiTinh = true;
                    }
                    else if (rb_nu.Checked == true)
                    {
                        gioiTinh = false;
                    }
                    MessageBox.Show("Đã sửa nhân viên thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDataGirdView();
                    reset();
                }
            }
        }
        private bool CheckRangBuoc_NV_HD(string manv)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "CheckRangBuoc_NV_HD";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@manv", manv);
                    conn.Open();
                    bool i = (cmd.ExecuteScalar() != null);
                    conn.Close();

                    if (i)
                    {
                        MessageBox.Show("Mã nhân viên này đã phát sinh việc lập hóa đơn!");
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
            }
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            string manv = tb_manv.Text;
            CheckRangBuoc_NV_HD(manv);
            DialogResult dia = MessageBox.Show("Có muốn xóa nhân viên mã " + manv + " không?",
                "Canh bao", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dia == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "xoaNV";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@manv", manv);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();

                        MessageBox.Show("Xóa nhân viên thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDataGirdView();
                        reset();
                    }
                }

            }
        }

        private void btn_thoat_Click(object sender, EventArgs e)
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

        private void dgv_ttnv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = new DataGridViewRow();
            row = dgv_ttnv.Rows[e.RowIndex];
            tb_manv.Text = Convert.ToString(row.Cells["Mã nhân viên"].Value);
            //tb_manv.ReadOnly = true; 
            tb_tennv.Text = Convert.ToString(row.Cells["Tên nhân viên"].Value);

            dt_ngaysinh.Text = Convert.ToString(row.Cells["Ngày sinh"].Value);
            tb_sdt.Text = Convert.ToString(row.Cells["Số điện thoại"].Value);
            tb_diachi.Text = Convert.ToString(row.Cells["Địa chỉ"].Value);

            if ((bool)((row.Cells["Giới tính"].Value)) == true)
            {
                rb_nam.Checked = true;
            }
            else
            {
                rb_nu.Checked = true;
            }
        }
        private void CheckDKbtn_them()
        {
            if(string.IsNullOrEmpty(tb_manv.Text) || string.IsNullOrEmpty(tb_tennv.Text)  || string.IsNullOrEmpty(dt_ngaysinh.Text) || string.IsNullOrEmpty(tb_sdt.Text) || string.IsNullOrEmpty(tb_diachi.Text ) || rb_nam.Checked == false && rb_nu.Checked == false)
            {
                btn_them.Enabled = false;
            }    
            else
            {
                btn_them.Enabled = true;
            }    
        }

        private void CheckDKbtn_ThongTinNV()
        {
            if(!string.IsNullOrEmpty(tb_manv.Text) || !string.IsNullOrEmpty(tb_tennv.Text))
            {
                btn_inttnv.Enabled = true; 
            }
            else
            {
                btn_inttnv.Enabled = false;
            }    
        }

        private void CheckDKbtn_Sua_Xoa()
        {
            if(string.IsNullOrEmpty(tb_manv.Text))
            {
                btn_sua.Enabled = false;
                btn_xoa.Enabled = false;
            }
            else
            {
                btn_sua.Enabled = true;
                btn_xoa.Enabled = true;
            }
        }

        private void tb_manv_TextChanged(object sender, EventArgs e)
        {
            CheckDKbtn_them();
            CheckDKbtn_ThongTinNV();
            CheckDKbtn_Sua_Xoa();
        }

        private void tb_tennv_TextChanged(object sender, EventArgs e)
        {
            CheckDKbtn_them();
            CheckDKbtn_ThongTinNV();
        }

        private void rb_nam_TextChanged(object sender, EventArgs e)
        {
            CheckDKbtn_them();
            CheckDKbtn_ThongTinNV();

        }

        private void rb_nu_CheckedChanged(object sender, EventArgs e)
        {
            CheckDKbtn_them();
            CheckDKbtn_ThongTinNV();

        }

        private void dt_ngaysinh_ValueChanged(object sender, EventArgs e)
        {
            CheckDKbtn_them();
            CheckDKbtn_ThongTinNV();

        }

        private void tb_sdt_TextChanged(object sender, EventArgs e)
        {
            
            
            CheckDKbtn_them();
            CheckDKbtn_ThongTinNV();


        }

        private void tb_diachi_TextChanged(object sender, EventArgs e)
        {
            CheckDKbtn_them();
            CheckDKbtn_ThongTinNV();

        }

        private bool IsNumber(string strValue)
        {
            foreach (Char ch in strValue)
            {
                if (!Char.IsDigit(ch))
                    return false;
            }
            return true;
        }

        private void btn_timkiem_Click(object sender, EventArgs e)
        {
            

            if (tb_manv.Text.Length > 0)
            {
                string query = "select sMaNV as [Mã nhân viên], sTenNV as [Tên nhân viên], bGioiTinh as [Giới tính], sDiaChi as [Địa chỉ], sSDT as [Số điện thoại], dNgaySinh as [Ngày sinh] from tblNhanVien where sMaNV like '%' +@ID + '%'";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand command = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        command.Parameters.AddWithValue("@ID", tb_manv.Text);
                        
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        dgv_ttnv.DataSource = table;
                        if(table.Rows.Count == 0)
                        {
                            MessageBox.Show("Không có bản ghi nào!");
                        }    
                    }
                    conn.Close();
                }
                reset();
            }    
            else if(tb_tennv.Text.Length > 0)
            {
                string query = "select sMaNV as [Mã nhân viên], sTenNV as [Tên nhân viên], bGioiTinh as [Giới tính], sDiaChi as [Địa chỉ], sSDT as [Số điện thoại], dNgaySinh as [Ngày sinh] from tblNhanVien where sTenNV like '%' + @tennv + '%'";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand command = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        command.Parameters.AddWithValue("@tennv", tb_tennv.Text);
                        
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        dgv_ttnv.DataSource = table;
                        if (table.Rows.Count == 0)
                        {
                            MessageBox.Show("Không có bản ghi nào!");
                        }
                    }
                    conn.Close();
                }
                reset();
            }
            else if(tb_diachi.Text.Length > 0)
            {
                string query = "select sMaNV as [Mã nhân viên], sTenNV as [Tên nhân viên], bGioiTinh as [Giới tính], sDiaChi as [Địa chỉ], sSDT as [Số điện thoại], dNgaySinh as [Ngày sinh] from tblNhanVien where sDiaChi like '%' + @dc + '%'";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand command = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        command.Parameters.AddWithValue("@dc", tb_diachi.Text);
                        
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        dgv_ttnv.DataSource = table;
                        if (table.Rows.Count == 0)
                        {
                            MessageBox.Show("Không có bản ghi nào!");
                        }
                    }
                    conn.Close();
                }
                reset();
            }    
            else if (rb_nam.Checked == true || rb_nu.Checked == true)
            {
                if (rb_nam.Checked == true)
                {
                    gioiTinh = true;
                }
                else if (rb_nu.Checked == true)
                {
                    gioiTinh = false;
                }
                string query = "select sMaNV as [Mã nhân viên], sTenNV as [Tên nhân viên], bGioiTinh as [Giới tính], sDiaChi as [Địa chỉ], sSDT as [Số điện thoại], dNgaySinh as [Ngày sinh] from tblNhanVien where bGioiTinh = @gt";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand command = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        command.Parameters.AddWithValue("@gt", gioiTinh);

                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        dgv_ttnv.DataSource = table;
                        if (table.Rows.Count == 0)
                        {
                            MessageBox.Show("Không có bản ghi nào!");
                        }
                    }
                    conn.Close();
                }
                reset();
            }    
            else
            {
                dgv_ttnv.Columns.Clear();
                MessageBox.Show("Không có bản ghi nào!");
            }    
        }

        private void btn_inds_Click(object sender, EventArgs e)
        {
            FormInDSNV form = new FormInDSNV();
            form.Show();
            form.ShowReport2("DSNV.rpt", "SELECT_tblNhanVien", "");
        }

        private void btn_inttnv_Click(object sender, EventArgs e)
        {
            string reportFilter = "NOT(ISNULL({SELECT_tblNhanVien.sMaNV}))";
            if(!string.IsNullOrEmpty(tb_manv.Text))
            {
                reportFilter += string.Format(" AND {0} LIKE '*{1}*'", "{SELECT_tblNhanVien.sMaNV}", tb_manv.Text);
            }
            if (!string.IsNullOrEmpty(tb_tennv.Text))
            {
                reportFilter += string.Format(" AND {0} LIKE '*{1}*'", "{SELECT_tblNhanVien.sTenNV}", tb_tennv.Text);
            }
            FormInDSNV form = new FormInDSNV();
            form.Show();
            form.ShowReport2("ThongTinNV.rpt", "SELECT_tblNhanVien", reportFilter);
        }

        private void btn_khoitao_Click(object sender, EventArgs e)
        {
            reset();
            LoadDataGirdView();
        }

        private void btn_thongke_Click(object sender, EventArgs e)
        {
            FormInDSNV form = new FormInDSNV();
            form.Show();
            form.ShowReport2("DSHD_NV.rpt", "SELECT_tblNhanVien_tblHoaDon", "");
        }

        private void tb_sdt_Validating(object sender, CancelEventArgs e)
        {
            if (!IsNumber(tb_sdt.Text) )
            {
                e.Cancel = true;
                //btn_them.Enabled = false;
                errorProvider.SetError(tb_sdt, "Số điện thoại phải là số!");
            }
            else if (tb_sdt.Text.Length != 10)
            {
                e.Cancel= true;
                errorProvider.SetError(tb_sdt, "Số điện thoại phải gồm 10 số!");
            }    
            else
            {
                e.Cancel= false;
                //btn_them.Enabled = true;
                errorProvider.SetError(tb_sdt, null);
            }
            CheckDKbtn_them();
            CheckDKbtn_ThongTinNV();

        }

        private void btn_dem_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd= conn.CreateCommand())
                {
                    cmd.CommandText = "Dem_HD";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@manv", tb_manv.Text);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);

                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dgv_ttnv.DataSource = table;
                    int dem = table.Rows.Count;
                    MessageBox.Show("Có " + dem + " hóa đơn?",
                                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                conn.Close();
            }
        }

        
        private void btn_thi_Click(object sender, EventArgs e)
        {
            Form_Thi form = new Form_Thi();
            form.Show();
            this.Hide();
        }
    } 
}
