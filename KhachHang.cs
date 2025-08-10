using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;
using HoaDon;
using static System.Net.Mime.MediaTypeNames;

namespace WindowsFormsApp_QLKhachHang
{
    public partial class KhachHang : Form
    {
        private string tentk;
        private ErrorProvider errorProvider = new ErrorProvider();
        private bool gioiTinh;
        private string connectionString = ConfigurationManager.ConnectionStrings["QLTP"].ConnectionString;

        private DataTable dtKhachHang = new DataTable();
        private DataView dvKhachHang = new DataView();
        public KhachHang()
        {
            InitializeComponent();
        }
        public KhachHang(string tentk)
        {
            InitializeComponent();
            this.tentk = tentk;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadDataToGridView();
            btn_them.Enabled = false;
            btn_sua.Enabled = false;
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

            string MaKH = tb_maKH.Text;
            if (KiemTra_KhoaChinh(MaKH))
            {
                MessageBox.Show(" Mã khách hàng này đã tồn tại!");
            }
            else
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "INSERT INTO tblKhachHang (sMaKH, sTenKH, bGioiTinh, sDiaChi, sSDT) VALUES (@MaKH, @TenKH, @GioiTinh, @DiaChi, @SDT);";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaKH", tb_maKH.Text);
                        cmd.Parameters.AddWithValue("@TenKH", tb_tenKH.Text);
                        cmd.Parameters.AddWithValue("@GioiTinh", gioiTinh);
                        cmd.Parameters.AddWithValue("@DiaChi", tb_diachi.Text);
                        cmd.Parameters.AddWithValue("@SDT", tb_SDT.Text);
                        cmd.ExecuteNonQuery();

                    }
                    conn.Close();
                }

               

                MessageBox.Show("Thêm mới thành công!");
                LoadDataToGridView();
            }
        }

        private void dgv_dskh_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgv_dskh.CurrentRow != null && e.RowIndex >= 0)
            {
                int index = dgv_dskh.CurrentRow.Index;
                tb_maKH.Text = dgv_dskh.Rows[index].Cells["sMaKH"].Value.ToString();
                tb_tenKH.Text = dgv_dskh.Rows[index].Cells["sTenKH"].Value.ToString();
                tb_diachi.Text = dgv_dskh.Rows[index].Cells["sDiaChi"].Value.ToString();
                tb_SDT.Text = dgv_dskh.Rows[index].Cells["sSDT"].Value.ToString();
                if ((bool)(dgv_dskh.Rows[index].Cells["bGioiTinh"].Value) == true)
                {
                    rb_nam.Checked = true;
                }
                else
                {
                    rb_nu.Checked = true;
                }
            }
        }
        private void LoadDataToGridView(string filter = "")
        {

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string queryStr = "Select *from tblKhachHang";

                using (SqlCommand cmd = new SqlCommand(queryStr, conn))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter())
                    {
                        DataTable dtKhachHang = new DataTable();
                        adapter.SelectCommand = cmd;
                        adapter.Fill(dtKhachHang);
                        dgv_dskh.DataSource = dtKhachHang;
                    }
                }
                conn.Close();
            }
        }
        private void reset()
        {
            tb_maKH.Clear();
            tb_tenKH.Clear();
            rb_nam.Checked = false;
            rb_nu.Checked = false;
            tb_diachi.Clear();
            tb_SDT.Clear();
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            if (rb_nam.Checked == true)
            {
                gioiTinh = true;
            }
            else
            {
                gioiTinh = false;
            }
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "Select_tblKhachHang";
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        using (DataTable dtKhachHang = new DataTable("tblKhachHang"))
                        {
                            adapter.Fill(dtKhachHang);
                            using (DataSet dataSet = new DataSet())
                            {
                                dataSet.Tables.Add(dtKhachHang);
                                //chinh sua du lieu trong dataTable
                                dtKhachHang.PrimaryKey = new DataColumn[] { dtKhachHang.Columns["sMaKH"] };
                                DataRow row = dtKhachHang.Rows.Find(tb_maKH.Text);
                                row["sTenKH"] = tb_tenKH.Text;
                                row["bGioiTinh"] = gioiTinh;
                                row["sDiaChi"] = tb_diachi.Text;
                                row["sSDT"] = tb_SDT.Text;
                                //cac truong du lieu khac

                                //thuc hien updateCommand
                                cmd.CommandText = "Update_tblKhachHang";
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.Clear();
                                cmd.Parameters.AddWithValue("@MaKH", tb_maKH.Text);
                                cmd.Parameters.AddWithValue("@TenKH", tb_tenKH.Text);
                                cmd.Parameters.AddWithValue("@GioiTinh", gioiTinh);
                                cmd.Parameters.AddWithValue("@DiaChi", tb_diachi.Text);
                                cmd.Parameters.AddWithValue("@SDT", tb_SDT.Text);

                                adapter.UpdateCommand = cmd;
                                adapter.Update(dataSet, "tblKhachHang");

                                MessageBox.Show("Chinh sua thanh cong");
                                //thuc hien phuong thuc load lai du lieu
                                LoadDataToGridView();
                            }
                        }
                    }
                }

            }
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            string MaKH = dgv_dskh.SelectedCells[0].OwningRow.Cells["sMaKH"].Value.ToString();

            try
            {
                //Kiem tra rang buoc giua cac bang du lieu
                KiemTraRangBuoc_tblHoaDon(MaKH);

                //neu khong co rang buoc thi moi cho xoa
                DialogResult dialogResult = MessageBox.Show("Co muon xoa ma khach hang " + MaKH + " khong?",
                    "Canh bao", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dialogResult == DialogResult.Yes)
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter())
                        {
                            //lay danh sach sv vao Datatable
                            adapter.SelectCommand = new SqlCommand("SELECT * FROM tblKhachHang", conn);
                            DataTable dtKhachHang = new DataTable("tblKhachHang");
                            adapter.Fill(dtKhachHang);

                            //add cac datatable vao dataset
                            DataSet ds = new DataSet();
                            ds.Tables.Add(dtKhachHang);

                            //tim masv can xoa
                            dtKhachHang.PrimaryKey = new DataColumn[] { dtKhachHang.Columns["sMaKH"] };
                            DataRow dataRow = dtKhachHang.Rows.Find(MaKH);
                            dataRow.Delete();

                            //xoa du lieu trong DB
                            using (SqlCommand cmd = conn.CreateCommand())
                            {
                                cmd.CommandText = "Delete_tblKhachHang";
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@MaKH", MaKH);

                                adapter.DeleteCommand = cmd;
                                adapter.Update(ds, "tblKhachHang");
                            }
                        }
                    }
                }
                else
                {
                    return;
                }


            }
            catch (Exception ex)
            {
                string error = ex.Message;
                if (error.Contains(MaKH))
                {
                    MessageBox.Show("Ma khachhang " + MaKH + " da phat sinh hoa don");
                }
                else if (error.Contains("40"))
                {
                    MessageBox.Show("Loi ket noi SQL");
                }
                else
                {
                    MessageBox.Show("Da co loi xay ra");
                }
            }
            LoadDataToGridView();
        }
        private void KiemTraRangBuoc_tblHoaDon(string MaKH)
        {
            //kiem tra maKH co ton tai tai bang Hoa Don
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "KiemTraMaKH_HoaDon";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaKH", MaKH);
                    conn.Open();
                    bool i = cmd.ExecuteScalar() != null;
                    conn.Close();

                    if (i)
                    {
                        throw new Exception("Ma khach hang " + MaKH + " da co phat sinh hoa don");
                    }
                }
            }
        }
        private bool KiemTra_KhoaChinh(string MaKH)
        {
            //kiem tra ton tai khoa chinh
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "KiemTra_PrimaryKey";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MaKH", MaKH);
                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();
                        return reader.HasRows;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    return false;
                }
            }
        }

        private void btn_timkiem_Click(object sender, EventArgs e)
        {
            if (rb_nam.Checked == true)
            {
                gioiTinh = true;
            }
            else if (rb_nu.Checked == true)
            {
                gioiTinh = false;
            }

            if (tb_maKH.Text.Length > 0)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string queryStr = "Select * from tblKhachHang where sMaKH like '%'+ @MaKH + '%'";
                    using (SqlCommand cmd = new SqlCommand(queryStr, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaKH", tb_maKH.Text);
                        //   cmd.Parameters.AddWithValue("@TenKH", tb_tenKH.Text);
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dtKhachHang = new DataTable();
                            adapter.Fill(dtKhachHang);
                            dgv_dskh.DataSource = dtKhachHang;
                        }
                    }
                    conn.Close();
                }
            }
            else if (tb_diachi.Text.Length > 0)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string queryStr = "Select * from tblKhachHang where sDiaChi like '%'+ @diaChi + '%'";
                    using (SqlCommand cmd = new SqlCommand(queryStr, conn))
                    {
                        cmd.Parameters.AddWithValue("@diaChi", tb_diachi.Text);
                        //   cmd.Parameters.AddWithValue("@TenKH", tb_tenKH.Text);
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dtKhachHang = new DataTable();
                            adapter.Fill(dtKhachHang);
                            dgv_dskh.DataSource = dtKhachHang;
                        }
                    }
                    conn.Close();
                }
            }
            else if (tb_tenKH.Text.Length > 0)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string queryStr = "Select * from tblKhachHang where sTenKH like '%'+ @TenKH + '%'";
                    using (SqlCommand cmd = new SqlCommand(queryStr, conn))
                    {
                        // cmd.Parameters.AddWithValue("@MaKH", tb_maKH.Text);
                        cmd.Parameters.AddWithValue("@TenKH", tb_tenKH.Text);
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dtKhachHang = new DataTable();
                            adapter.Fill(dtKhachHang);
                            dgv_dskh.DataSource = dtKhachHang;
                        }
                    }
                    conn.Close();
                }
            }
            else if (rb_nam.Checked == true || rb_nu.Checked == true)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string queryStr = "Select * from tblKhachHang where bGioiTinh = @gt";
                    using (SqlCommand cmd = new SqlCommand(queryStr, conn))
                    {
                        // cmd.Parameters.AddWithValue("@MaKH", tb_maKH.Text);
                        cmd.Parameters.AddWithValue("@gt", gioiTinh);
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dtKhachHang = new DataTable();
                            adapter.Fill(dtKhachHang);
                            dgv_dskh.DataSource = dtKhachHang;
                        }
                    }
                    conn.Close();
                }
            }
            else
            {
                dgv_dskh.Columns.Clear();
                MessageBox.Show("Không có bản ghi nào!");
            }

        }
        private void btn_InDSKH_Click(object sender, EventArgs e)
        {
            Form_InBaoCao formIn_DSKH = new Form_InBaoCao();
            formIn_DSKH.Show();
            formIn_DSKH.ShowReport();
        }

        private void In_DSTP_Click(object sender, EventArgs e)
        {
            Form_InBaoCao form = new Form_InBaoCao();
            form.Show();
            form.ShowReport_2();
        }

        private void btn_reset_Click(object sender, EventArgs e)
        {
            tb_maKH.Clear();
            tb_tenKH.Clear();
            tb_diachi.Clear();
            tb_SDT.Clear();
            rb_nam.Checked = false;
            rb_nu.Checked = false;
            LoadDataToGridView();
        }
        private void textBox_TextChanged(object sender, EventArgs e)
        {
            // Check if all textboxes are filled.
            if (string.IsNullOrEmpty(tb_maKH.Text) || string.IsNullOrEmpty(tb_tenKH.Text) || string.IsNullOrEmpty(tb_diachi.Text) || string.IsNullOrEmpty(tb_SDT.Text) || rb_nam.Checked == false && rb_nu.Checked == false)
            {
                btn_them.Enabled = false;
                btn_sua.Enabled = false;
            }
            else
            {
                btn_them.Enabled = true;
                btn_sua.Enabled = true;
            }
        }
        private void tb_maKH_TextChanged(object sender, EventArgs e)
        {
            textBox_TextChanged(sender, e);
        }

        private void tb_tenKH_TextChanged(object sender, EventArgs e)
        {
            textBox_TextChanged(sender, e);
        }

        private void tb_diachi_TextChanged(object sender, EventArgs e)
        {
            textBox_TextChanged(sender, e);
        }

        private void tb_SDT_TextChanged(object sender, EventArgs e)
        {
            textBox_TextChanged(sender, e);
        }

        private void rb_nam_CheckedChanged(object sender, EventArgs e)
        {
            textBox_TextChanged(sender, e);
        }

        private void rb_nu_CheckedChanged(object sender, EventArgs e)
        {
            textBox_TextChanged(sender, e);
        }

        private void btn_InTTKH_Click(object sender, EventArgs e)
        {
            string MaKH = tb_maKH.Text;
            Form_InBaoCao form_InBaoCao = new Form_InBaoCao();
            form_InBaoCao.MaKH = MaKH;
            form_InBaoCao.Show();
            form_InBaoCao.ShowReport_3();
        }

        private void tb_maKH_Validating(object sender, CancelEventArgs e)
        {
            
        }

        private void tb_tenKH_Validating(object sender, CancelEventArgs e)
        {
            
        }

        private void tb_diachi_Validating(object sender, CancelEventArgs e)
        {
           
        }
        // kiem tra ki tu trong 1 chuoi
        private bool IsNumber(string strValue)
        {
            foreach (Char ch in strValue)
            {
                if (!Char.IsDigit(ch))
                    return false;
            }
            return true;
        }
        private void tb_SDT_Validating(object sender, CancelEventArgs e)
        {
            if (!IsNumber(tb_SDT.Text))
            {
                errorProvider.SetError(tb_SDT, "Số điện thoại phải là số");
            }
            else
            {
                errorProvider.SetError(tb_SDT, null);
            }
        }

        private void btn_return_Click(object sender, EventArgs e)
        {
            if (tentk == "admin")
            {
                Admin_Manage manage = new Admin_Manage(tentk);
                manage.Show();
                this.Hide();
            }
            else
            {
                User_Manage userManage = new User_Manage();
                userManage.Show();
                this.Hide();
            }
        }
    }

}
