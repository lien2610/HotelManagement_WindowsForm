using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Runtime.InteropServices;
using System.Web;
using BTLQLKS;
using BTL_HSK;

namespace HoaDon
{
    public partial class HoaDon : Form
    {
        private string tentk;
        private string connectionString = ConfigurationManager.ConnectionStrings["QLTP"].ConnectionString;
        ErrorProvider errorProvider = new ErrorProvider();
        public HoaDon()
        {
            InitializeComponent();
        }
        public HoaDon( string tentk)
        {
            InitializeComponent();
            this.tentk= tentk;
        }
        private bool Them_HD_Disconnect(string mahd, string manv,string makh,string ngaylap)
        {
            string insert_proc = "Them_HD";
            DateTime dt=DateTime.Parse(ngaylap);
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = new SqlCommand("SELECT * FROM tblHoaDon", conn);
                    DataTable dtHD = new DataTable("tblHoaDon");
                    adapter.Fill(dtHD);
                    DataSet dataSet = new DataSet();
                    dataSet.Tables.Add(dtHD);
                    DataRow row = dtHD.NewRow();
                    row["sMaHD"] = mahd;
                    row["sMaNV"] = manv;
                    row["sMaKH"] = makh;
                    row["dNgayLap"]= dt;
                    dtHD.Rows.Add(row);
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = insert_proc;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@mahd", mahd);
                        cmd.Parameters.AddWithValue("@manv", manv);
                        cmd.Parameters.AddWithValue("@makh",makh);
                        cmd.Parameters.AddWithValue("@ngaylap", dt);     
                        adapter.InsertCommand = cmd;
                        int i = adapter.Update(dataSet, "tblHoaDon");
                        return i > 0;
                    }
                }
            }
        }

        private bool Them_CTHD_Disconnect(string mahd, string maP,string songay,string giathue,string giamgia)
        {
            string insert_proc = "Them_CTHD";
            int sn = int.Parse(songay);
            float gia = float.Parse(giathue);
            float sale = float.Parse(giamgia);
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = new SqlCommand("SELECT * FROM tblChiTietHoaDon", conn);
                    DataTable dtCTHD = new DataTable("tblChiTietHoaDon");
                    adapter.Fill(dtCTHD);
                    DataSet dataSet = new DataSet();
                    dataSet.Tables.Add(dtCTHD);
                    DataRow row = dtCTHD.NewRow();
                    row["sMaHD"] = mahd;
                    row["sMaP"] = maP;
                    row["iSoNgay"] = sn;
                    row["fGiaThue"] = gia;
                    row["fMucgiamgia"]= sale;
                    dtCTHD.Rows.Add(row);
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = insert_proc;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@mahd", mahd);
                        cmd.Parameters.AddWithValue("@map", maP);
                        cmd.Parameters.AddWithValue("@songay", songay);
                        cmd.Parameters.AddWithValue("@giathue", giathue);
                        cmd.Parameters.AddWithValue("@giamgia",giamgia);
                        adapter.InsertCommand = cmd;
                        int i = adapter.Update(dataSet, "tblChiTietHoaDon");
                        return i > 0;
                    }
                }
            }
        }

        private bool Sua_HD_Disconnect(string mahd, string manv, string makh, string ngaylap)
        {
            string edit_proc = "Sua_HD";
            string search_proc = "Tim_HD";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = search_proc;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@mahd", mahd);
                    using (SqlDataAdapter adapter = new SqlDataAdapter())
                    {
                        adapter.SelectCommand = cmd;
                        using (DataTable dtHD = new DataTable("tblHoaDon"))
                        {
                            adapter.Fill(dtHD);
                            using (DataSet dataSet = new DataSet())
                            {
                                dataSet.Tables.Add(dtHD);
                                foreach (DataRow dr in dataSet.Tables[0].Rows)
                                {
                                    dr["sMaNV"] = manv;
                                    dr["sMaKH"] = makh;
                                    dr["dNgayLap"] = DateTime.Parse(ngaylap);
                                }
                                cmd.Parameters.Clear();
                                cmd.CommandText = edit_proc;
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@mahd", mahd);
                                cmd.Parameters.AddWithValue("@manv", manv);
                                cmd.Parameters.AddWithValue("@makh", makh);
                                cmd.Parameters.AddWithValue("@ngaylap", DateTime.Parse(ngaylap));
                                adapter.UpdateCommand = cmd;
                                int i = adapter.Update(dataSet, "tblHoadon");
                                return i > 0;
                            }
                        }
                    }
                }
            }
        }

        private bool Sua_CTHD_Disconnect(string mahd, string maP, string songay, string giathue, string giamgia)
        {
            string edit_proc = "Sua_CTHD";
            string search_proc = "Tim_CTHD";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = search_proc;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@mahd", mahd);
                    cmd.Parameters.AddWithValue("@map", maP);
                    using (SqlDataAdapter adapter = new SqlDataAdapter())
                    {
                        adapter.SelectCommand = cmd;
                        using (DataTable dtCTHD = new DataTable("tblChiTietHoaDon"))
                        {
                            adapter.Fill(dtCTHD);
                            using (DataSet dataSet = new DataSet())
                            {
                                dataSet.Tables.Add(dtCTHD);
                                foreach (DataRow dr in dataSet.Tables[0].Rows)
                                {
                                    dr["iSoNgay"] = int.Parse(songay);
                                    dr["fGiaThue"] = float.Parse(giathue);
                                    dr["fMucgiamgia"] = float.Parse(giamgia);
                                }
                                cmd.Parameters.Clear();
                                cmd.CommandText = edit_proc;
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@mahd", mahd);
                                cmd.Parameters.AddWithValue("@map", maP);
                                cmd.Parameters.AddWithValue("@songay", int.Parse(songay));
                                cmd.Parameters.AddWithValue("@gia", float.Parse(giathue));
                                cmd.Parameters.AddWithValue("@giamgia", float.Parse(giamgia));
                                adapter.UpdateCommand = cmd;
                                int i = adapter.Update(dataSet, "tblChiTietHoadon");
                                return i > 0;
                            }
                        }
                    }
                }
            }
        }

        private void Hien_DSHD()
        {
            string select_query = "SELECT * FROM tblHoaDon";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = select_query;
                    cmd.CommandType = CommandType.Text;
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataSet dataSet = new DataSet();
                        adapter.Fill(dataSet);
                        dtgv_HD.Rows.Clear();
                        foreach (DataRow i in dataSet.Tables[0].Rows)
                        {
                            dtgv_HD.Rows.Add(i.ItemArray);
                        }
                    }
                }
            }
        }

        private void Hien_DSLP()
        {
            string query_hienLP = "SELECT sMaLP from tblLoaiPhong";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = query_hienLP;
                    cmd.CommandType = CommandType.Text;
                    conn.Open();
                    SqlDataReader rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        cbb_LP.Items.Add(rdr["sMaLP"].ToString());
                    }
                    conn.Close();
                }
            }
        }

        private void Hien_DSMP()
        {
            string query_hienMP = "SELECT sMaP from tblPhong";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = query_hienMP;
                    cmd.CommandType = CommandType.Text;
                    conn.Open();
                    SqlDataReader rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        cbb_MaP.Items.Add(rdr["sMaP"].ToString());
                    }
                    conn.Close();
                }
            }
        }

        private void Hien_DSKH()
        {
            string query_hienLP = "SELECT sMaKH from tblKhachHang";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = query_hienLP;
                    cmd.CommandType = CommandType.Text;
                    conn.Open();
                    SqlDataReader rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        cbb_MaKH.Items.Add(rdr["sMaKH"].ToString());
                    }
                    conn.Close();
                }
            }
        }

        private void Hien_DSNV()
        {
            string query_hienLP = "SELECT sMaNV from tblNhanVien";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = query_hienLP;
                    cmd.CommandType = CommandType.Text;
                    conn.Open();
                    SqlDataReader rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        cbb_MaNV.Items.Add(rdr["sMaNV"].ToString());
                    }
                    conn.Close();
                }
            }
        }

        private void Hien_DSCTHD(string mahd)
        {
            string select_proc = "Hien_DSCTHD";
            using(SqlConnection conn = new SqlConnection(connectionString))
            {
                using(SqlCommand cmd= conn.CreateCommand())
                {
                    cmd.CommandText= select_proc;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@mahd",SqlDbType.NVarChar,10).Value= mahd;
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataSet dataSet = new DataSet();
                        adapter.Fill(dataSet);
                        dtgv_CTHD.Rows.Clear();
                        foreach (DataRow i in dataSet.Tables[0].Rows)
                        {
                            dtgv_CTHD.Rows.Add(i.ItemArray);
                        }
                    }
                }    
            }    
        }

        private bool Xoa_DSCTHD(string mahd)
        {
            string select_proc = "Hien_DSCTHD";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = select_proc;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@mahd", SqlDbType.NVarChar, 10).Value = mahd;
                    conn.Open();
                    SqlDataReader rdr= cmd.ExecuteReader();
                    bool i = true;
                    while(rdr.Read() &&  i)
                    {
                        i = Xoa_CTHD(mahd, rdr["sMaP"].ToString());
                    }
                    conn.Close();
                    return i;
                }
            }
        }
        private bool Xoa_HD(string mahd)
        {
            string delete_proc = "Xoa_HD";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "Select * from tblHoaDon where sMaHD = @mahd";
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@mahd", mahd);
                    using (SqlDataAdapter adapter = new SqlDataAdapter())
                    {
                        adapter.SelectCommand = cmd;
                        using (DataTable dtHD = new DataTable("tblHoaDon"))
                        {
                            adapter.Fill(dtHD);
                            using (DataSet dataSet = new DataSet())
                            {
                                dataSet.Tables.Add(dtHD);
                                foreach (DataRow row in dataSet.Tables[0].Rows)
                                {
                                    row.Delete();
                                }
                                cmd.Parameters.Clear();
                                cmd.CommandText = delete_proc;
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@mahd", mahd);
                                adapter.DeleteCommand = cmd;
                                int i = adapter.Update(dataSet, "tblHoaDon");
                                return i > 0;
                            }
                        }
                    }
                }
            }
        }

        private bool Xoa_CTHD(string mahd, string map)
        {
            string delete_proc = "Xoa_CTHD";
            using(SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "Select * from tblChiTietHoaDon where sMaHD=@mahd and sMaP=@map";
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@mahd", mahd);
                    cmd.Parameters.AddWithValue("@map", map);
                    using (SqlDataAdapter adapter = new SqlDataAdapter())
                    {
                        adapter.SelectCommand = cmd;
                        using (DataTable dtCTHD = new DataTable("tblChiTietHoaDon"))
                        {
                            adapter.Fill(dtCTHD);
                            using (DataSet dataSet = new DataSet())
                            {
                                dataSet.Tables.Add(dtCTHD);
                                foreach (DataRow row in dataSet.Tables[0].Rows)
                                {
                                    row.Delete();
                                }
                                cmd.Parameters.Clear();
                                cmd.CommandText = delete_proc;
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@mahd", mahd);
                                cmd.Parameters.AddWithValue("@map", map);
                                adapter.DeleteCommand = cmd;
                                int i = adapter.Update(dataSet, "tblChiTietHoaDon");
                                return i > 0;
                            }
                        }
                    }
                }
            }
        }
        
        private void cancel_HD()
        {
            tb_MaHD.Clear();
            cbb_MaKH.SelectedItem = null;
            cbb_MaNV.SelectedItem = null;
            mtb_Ngaylap.Clear();
            dtgv_CTHD.Rows.Clear();
        }

        private void cancel_CTHD()
        {
            mtb_sale.Clear();
            mtb_numday.Clear();
            mtb_Gia.Clear();
            cbb_MaP.SelectedItem = null;
            cbb_LP.SelectedItem = null;
        }

        private void HoaDon_Load(object sender, EventArgs e)
        {
            tb_MaHD.Focus();
            bt_Add.Enabled = false;
            bt_cancelHD.Enabled = false;
            bt_cancelCTHD.Enabled = false;
            bt_search.Enabled = false;
            bt_print.Enabled = false;   
            bt_edit.Enabled = false;
            bt_AddR.Enabled = false;
            bt_editR.Enabled = false;
            bt_delHD.Enabled = false;
            bt_delR.Enabled = false;
            Hien_DSHD();
            Hien_DSLP();
            Hien_DSMP();
            Hien_DSKH();
            Hien_DSNV();
        }

        private void bt_Add_Click(object sender, EventArgs e)
        {
            bool i=Them_HD_Disconnect(tb_MaHD.Text,cbb_MaNV.Text,cbb_MaKH.Text,mtb_Ngaylap.Text);
            if(i)
            {
                MessageBox.Show("Thêm  hóa đơn thành công!");

                Hien_DSHD();
                cancel_HD();
            }    
            else
            {
                MessageBox.Show("Thêm  hóa đơn thất bại!");
            }    
        }

        private void bt_search_Click(object sender, EventArgs e)
        {
            string search_proc = "Tim_HD";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = search_proc;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@mahd", SqlDbType.NVarChar, 10).Value = tb_MaHD.Text;
                    conn.Open();
                    bool i = (cmd.ExecuteScalar() != null);
                    if (i)
                    {
                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (rdr.HasRows)
                            {
                                while (rdr.Read())
                                {
                                    cbb_MaKH.Text = rdr["sMaKH"].ToString();
                                    cbb_MaNV.Text = rdr["sMaNV"].ToString();
                                    string dateTimeString = rdr["dNgayLap"].ToString();
                                    DateTime dateTimeValue = DateTime.Parse(dateTimeString);
                                    mtb_Ngaylap.Text = dateTimeValue.ToString("MM/dd/yyyy");
                                }
                            }
                        }
                        Hien_DSCTHD(tb_MaHD.Text);
                        cancel_CTHD();
                    }
                    else
                    {
                        MessageBox.Show("Mã hóa đơn trên không tồn tại!");
                    }
                    conn.Close();
                }
            }
        }

        private void bt_edit_Click(object sender, EventArgs e)
        {
            bool i = Sua_HD_Disconnect(tb_MaHD.Text, cbb_MaNV.Text, cbb_MaKH.Text, mtb_Ngaylap.Text);
            if (i)
            {
                MessageBox.Show("Đã sửa thông tin hóa đơn!");
                Hien_DSHD();
            }
            else
            {
                MessageBox.Show("Không thể thực hiện!");
            }
        }

        private void bt_delHD_Click(object sender, EventArgs e)
        {
            bool j = Xoa_DSCTHD(tb_MaHD.Text);
            if(j)
            {
                bool i = Xoa_HD(tb_MaHD.Text);
                if (i)
                {
                    MessageBox.Show("Đã xóa hóa đơn có mã " + tb_MaHD.Text + " !");
                    cancel_HD();
                    cancel_CTHD();
                    Hien_DSHD();
                }
                else
                {
                    MessageBox.Show("Không thể xóa!");
                }
            }
            else
            {
                MessageBox.Show("Không thể xóa!");
            }
        }

        private void bt_print_Click(object sender, EventArgs e)
        {
            InDSHD form = new InDSHD();
            form.Show();
            form.ShowReport1("InChiTietHoaDon.rpt", "InChiTietHoaDon", tb_MaHD.Text);
        }

        private void bt_back_Click(object sender, EventArgs e)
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

        private void bt_editR_Click(object sender, EventArgs e)
        {
            bool i = Sua_CTHD_Disconnect(tb_MaHD.Text, cbb_MaP.Text,mtb_numday.Text,mtb_Gia.Text,mtb_sale.Text);
            if (i)
            {
                MessageBox.Show("Đã sửa thông tin!");
                Hien_DSCTHD(tb_MaHD.Text);
                cancel_CTHD();
            }
            else
            {
                MessageBox.Show("Không thể thực hiện!");
            }
        }

        private void bt_delR_Click(object sender, EventArgs e)
        {
            bool i = Xoa_CTHD(tb_MaHD.Text, cbb_MaP.Text);
            if (i)
            {
                MessageBox.Show("Đã xóa dòng hóa đơn có mã phòng " + cbb_MaP.Text + "!");
                cancel_CTHD();
                Hien_DSCTHD(tb_MaHD.Text);

            }
            else
            {
                MessageBox.Show("Không thể xóa!");
            }
        }

        private void tb_MaHD_TextChanged(object sender, EventArgs e)
        {
            if(tb_MaHD.Text.Length > 0)
            {
                bt_search.Enabled = true;
                bt_cancelHD.Enabled = true;
                string search_proc = "Tim_HD";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = search_proc;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@mahd", SqlDbType.NVarChar, 10).Value = tb_MaHD.Text;
                        conn.Open();
                        bool i = (cmd.ExecuteScalar() != null);
                        if (!i)
                        {
                            bt_Add.Enabled = true;
                            bt_edit.Enabled = false;
                            bt_delHD.Enabled = false;
                            bt_print.Enabled = false;
                        }
                        else
                        {
                            bt_Add.Enabled= false;
                            bt_delHD.Enabled = true;
                            bt_print.Enabled = true;
                            using (SqlDataReader rdr = cmd.ExecuteReader())
                            {
                                    while (rdr.Read())
                                    {
                                    string kh = rdr.GetString(2);
                                    string nv = rdr.GetString (1);
                                    DateTime nl = rdr.GetDateTime(3);
                                    if ((kh == cbb_MaKH.Text && nv == cbb_MaNV.Text && mtb_Ngaylap.Text == nl.ToString("MM/dd/yyyy")) || cbb_MaKH.Text.Length == 0 || cbb_MaNV.Text.Length == 0 || mtb_Ngaylap.Text.Length == 0)
                                    {
                                        bt_edit.Enabled = false;
                                    }
                                    else
                                    {
                                        bt_edit.Enabled = true;
                                    }
                                }
                            }
                        }    
                        conn.Close();
                    }
                }
            }
            else
            { 
                bt_search.Enabled = false; 
                bt_cancelHD.Enabled = false;
                bt_Add.Enabled = false;
                bt_edit.Enabled = false;
                bt_delHD .Enabled = false; 
            }
        }

        private void bt_AddR_Click(object sender, EventArgs e)
        {
            bool i = Them_CTHD_Disconnect(tb_MaHD.Text, cbb_MaP.Text, mtb_numday.Text, mtb_Gia.Text, mtb_sale.Text);
            if(i)
            {
                MessageBox.Show("Thêm dòng hóa đơn thành công!");
                cancel_CTHD();
                Hien_DSCTHD(tb_MaHD.Text);
            }    
            else
            {
                MessageBox.Show("Thêm thất bại!");
            }    
        }

        private void bt_cancelHD_Click(object sender, EventArgs e)
        {
            cancel_HD();
            cancel_CTHD();
            bt_cancelHD.Enabled= false;
        }

        private void bt_cancelCTHD_Click(object sender, EventArgs e)
        {
            cancel_CTHD();
        }

        private void cbb_MaKH_TextChanged(object sender, EventArgs e)
        {
            if (tb_MaHD.Text.Length > 0 || cbb_MaNV.Text.Length > 0 || cbb_MaKH.Text.Length > 0 || mtb_Ngaylap.Text.Length > 0)
            {
                bt_cancelHD.Enabled = true;
            }
            else
            {
                bt_cancelHD.Enabled = false;
            }
            if (cbb_MaKH.Text.Length > 0 && cbb_MaNV.Text.Length > 0 && cbb_MaKH.Text.Length > 0 && mtb_Ngaylap.Text.Length > 0)
            {
                string search_proc = "Tim_HD";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = search_proc;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@mahd", SqlDbType.NVarChar, 10).Value = tb_MaHD.Text;
                        conn.Open();
                        bool i = (cmd.ExecuteScalar() != null);
                        if (i)
                        {
                            using (SqlDataReader rdr = cmd.ExecuteReader())
                            {
                                while (rdr.Read())
                                {
                                    string nv = rdr.GetString(1);
                                    string kh = rdr.GetString(2);
                                    DateTime nl = rdr.GetDateTime(3);
                                    if (nv == cbb_MaNV.Text && kh == cbb_MaKH.Text && mtb_Ngaylap.Text == nl.ToString("MM/dd/yyyy"))
                                    {
                                        bt_edit.Enabled = false;
                                    }
                                    else
                                    {
                                        bt_edit.Enabled = true;
                                    }
                                }
                            }
                        }
                        else
                        {
                            bt_edit.Enabled = false;
                        }
                        conn.Close();
                    }
                }
            }
            else
            {
                bt_edit.Enabled = false;
            }
        }

        private void cbb_MaNV_TextChanged(object sender, EventArgs e)
        {
            if (tb_MaHD.Text.Length > 0 || cbb_MaNV.Text.Length > 0 || cbb_MaKH.Text.Length > 0 || mtb_Ngaylap.Text.Length > 0)
            {
                bt_cancelHD.Enabled = true;
            }
            else
            {
                bt_cancelHD.Enabled = false;
            }
            if (cbb_MaKH.Text.Length > 0  && cbb_MaNV.Text.Length > 0 && cbb_MaKH.Text.Length > 0 && mtb_Ngaylap.Text.Length >0)
            {
                string search_proc = "Tim_HD";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = search_proc;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@mahd", SqlDbType.NVarChar, 10).Value = tb_MaHD.Text;
                        conn.Open();
                        bool i = (cmd.ExecuteScalar() != null);
                        if (i)
                        {
                            using (SqlDataReader rdr = cmd.ExecuteReader())
                            {
                                while (rdr.Read())
                                {
                                    string nv = rdr.GetString(1);
                                    string kh = rdr.GetString(2);
                                    DateTime nl= rdr.GetDateTime(3);
                                    if (nv == cbb_MaNV.Text && kh == cbb_MaKH.Text && mtb_Ngaylap.Text == nl.ToString("MM/dd/yyyy"))
                                    {
                                        bt_edit.Enabled = false;
                                    }
                                    else
                                    {
                                        bt_edit.Enabled = true;
                                    }
                                }
                            }
                        }
                        else
                        {
                            bt_edit.Enabled = false;
                        }
                        conn.Close();
                    }
                }
            }
            else
            {
                bt_edit.Enabled = false;
            }
        }

        private void mtb_Ngaylap_TextChanged(object sender, EventArgs e)
        {
            if (tb_MaHD.Text.Length > 0 || cbb_MaNV.Text.Length > 0 || cbb_MaKH.Text.Length > 0 || mtb_Ngaylap.Text.Length > 0)
            {
                bt_cancelHD.Enabled = true;
            }
            else
            {
                bt_cancelHD.Enabled= false;
            }
            if (cbb_MaKH.Text.Length > 0 && cbb_MaNV.Text.Length > 0 && cbb_MaKH.Text.Length > 0 && mtb_Ngaylap.Text.Length > 0)
            {
                string search_proc = "Tim_HD";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = search_proc;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@mahd", SqlDbType.NVarChar, 10).Value = tb_MaHD.Text;
                        conn.Open();
                        bool i = (cmd.ExecuteScalar() != null);
                        if (i)
                        {
                            using (SqlDataReader rdr = cmd.ExecuteReader())
                            {
                                while (rdr.Read())
                                {
                                    string nv = rdr.GetString(1);
                                    string kh = rdr.GetString(2);
                                    DateTime nl = rdr.GetDateTime(3);
                                    if (nv == cbb_MaNV.Text && kh == cbb_MaKH.Text && mtb_Ngaylap.Text == nl.ToString("MM/dd/yyyy"))
                                    {
                                        bt_edit.Enabled = false;
                                    }
                                    else
                                    {
                                        bt_edit.Enabled = true;
                                    }
                                }
                            }
                        }
                        else
                        {
                            bt_edit.Enabled = false;
                        }
                        conn.Close();
                    }
                }
            }
            else
            {
                bt_edit.Enabled = false;
            }
        }

        private void cbb_LP_SelectedIndexChanged(object sender, EventArgs e)
        {
            string mp;
            mtb_numday.Clear();
            mtb_Gia.Clear();
            mtb_sale.Clear();
            if (cbb_LP.Text.Length > 0)
            {
                if (cbb_MaP.Text.Length > 0)
                {
                    mp = cbb_MaP.Text;
                }
                else
                {
                    mp = "";
                }
                cbb_MaP.Items.Clear();
                bt_cancelCTHD.Enabled = true;
                string select_proc = "Hien_DSP";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = select_proc;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@malp", SqlDbType.NVarChar, 10).Value = cbb_LP.SelectedItem.ToString();
                        conn.Open();
                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (rdr.HasRows)
                            {
                                while (rdr.Read())
                                {
                                    cbb_MaP.Items.Add(rdr["sMaP"].ToString());
                                }
                            }
                        }
                        conn.Close();
                    }
                }
                cbb_MaP.Text = mp;
            }
            else
            {
                bt_cancelCTHD.Enabled = false;
                Hien_DSMP();
            }
        }

        private void cbb_MaP_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbb_MaP.Text.Length > 0)
            {
                mtb_numday.Clear();
                mtb_Gia.Clear();
                mtb_sale.Clear();
                if(cbb_LP.Text.Length == 0 )
                {
                    string search_proc = "Tim_MaLP";
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = conn.CreateCommand())
                        {
                            cmd.CommandText = search_proc;
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@map", cbb_MaP.Text);
                            conn.Open();
                            using (SqlDataReader rdr = cmd.ExecuteReader())
                            {
                                if (rdr.HasRows)
                                {
                                    while (rdr.Read())
                                    {
                                        cbb_LP.Text = rdr["sMaLP"].ToString();
                                    }
                                }
                            }
                            conn.Close() ;

                        }
                    }
                }
                string searchCTHD_proc = "Tim_CTHD";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = searchCTHD_proc;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@map", cbb_MaP.Text);
                        cmd.Parameters.AddWithValue("@mahd",tb_MaHD.Text);
                        conn.Open();
                        bool i = (cmd.ExecuteScalar() != null);
                        if (i)
                        {
                            using (SqlDataReader rdr = cmd.ExecuteReader())
                            {
                                if (rdr.HasRows)
                                {
                                    while (rdr.Read())
                                    {
                                        mtb_numday.Text = rdr["iSoNgay"].ToString();
                                        mtb_Gia.Text = rdr["fGiaThue"].ToString();
                                        mtb_sale.Text = rdr["fMucgiamgia"].ToString() ;
                                    }
                                }
                            }
                            bt_AddR.Enabled = false;
                            bt_editR.Enabled = false;
                            bt_delR.Enabled = true;
                            bt_cancelCTHD.Enabled = true;
                        }
                        else
                        {
                            bt_delR.Enabled=false;
                            if(mtb_numday.Text.Length > 0 && mtb_Gia.Text.Length>0 && mtb_sale.Text.Length >0)
                            {
                                bt_AddR.Enabled = true;
                                bt_editR.Enabled = true;
                            }
                            else
                            {
                                bt_AddR.Enabled=false;
                                bt_editR.Enabled=false;
                            }
                        }
                        conn.Close();
                    }
                }
            }
            else
            {
                bt_cancelCTHD.Enabled=false;
                bt_delR.Enabled=false;
            }
        }

        private void mtb_Gia_TextChanged(object sender, EventArgs e)
        {
            if (cbb_MaP.Text.Length > 0 || mtb_Gia.Text.Length > 0 || mtb_numday.Text.Length > 0 || mtb_sale.Text.Length > 0)
            {
                bt_cancelCTHD.Enabled = true;
            }
            else
            {
                bt_cancelCTHD.Enabled = false;
            }
            if (cbb_MaP.Text.Length >0 && mtb_Gia.Text.Length>0 && mtb_numday.Text.Length >0 && mtb_sale.Text.Length >0)
            {
                string searchCTHD_proc = "Tim_CTHD";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = searchCTHD_proc;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@map", cbb_MaP.Text);
                        cmd.Parameters.AddWithValue("@mahd", tb_MaHD.Text);
                        conn.Open();
                        bool i = (cmd.ExecuteScalar() != null);
                        if (i)
                        {
                            bt_AddR.Enabled = false;
                            using (SqlDataReader rdr = cmd.ExecuteReader())
                            {
                                if (rdr.HasRows)
                                {
                                    while (rdr.Read())
                                    {
                                        if (rdr["iSoNgay"].ToString()== mtb_Gia.Text && rdr["fGiaThue"].ToString()== mtb_Gia.Text && rdr["fMucgiamgia"].ToString()==mtb_sale.Text)
                                        {
                                            bt_editR.Enabled = false;
                                        }
                                        else
                                        {
                                            bt_editR.Enabled = true;
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            if (float.Parse(mtb_sale.Text) < 0 || float.Parse(mtb_sale.Text) > 100)
                            {
                                bt_AddR.Enabled = false;
                            }
                            else
                            {
                                bt_AddR.Enabled = true;
                            }
                        }
                        conn.Close();
                    }
                }
            }
            else
            {
                bt_AddR.Enabled=false;
                bt_editR.Enabled=false;
            }
        }

        private void mtb_numday_TextChanged(object sender, EventArgs e)
        {
            if (cbb_MaP.Text.Length > 0 || mtb_Gia.Text.Length > 0 || mtb_numday.Text.Length > 0 || mtb_sale.Text.Length > 0)
            {
                bt_cancelCTHD.Enabled = true;
            }
            else
            {
                bt_cancelCTHD.Enabled = false;
            }
            if (cbb_MaP.Text.Length > 0 && mtb_Gia.Text.Length > 0 && mtb_numday.Text.Length > 0 && mtb_sale.Text.Length > 0)
            {
                string searchCTHD_proc = "Tim_CTHD";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = searchCTHD_proc;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@map", cbb_MaP.Text);
                        cmd.Parameters.AddWithValue("@mahd", tb_MaHD.Text);
                        conn.Open();
                        bool i = (cmd.ExecuteScalar() != null);
                        if (i)
                        {
                            bt_AddR.Enabled = false;
                            using (SqlDataReader rdr = cmd.ExecuteReader())
                            {
                                if (rdr.HasRows)
                                {
                                    while (rdr.Read())
                                    {
                                        if (rdr["iSoNgay"].ToString() == mtb_Gia.Text && rdr["fGiaThue"].ToString() == mtb_Gia.Text && rdr["fMucgiamgia"].ToString() == mtb_sale.Text)
                                        {
                                            bt_editR.Enabled = false;
                                        }
                                        else
                                        {
                                            bt_editR.Enabled = true;
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            if (float.Parse(mtb_sale.Text) < 0 || float.Parse(mtb_sale.Text) > 100)
                            {
                                bt_AddR.Enabled = false;
                            }
                            else
                            {
                                bt_AddR.Enabled = true;
                            }
                        }
                        conn.Close();
                    }
                }
            }
            else
            {
                bt_AddR.Enabled = false;
                bt_editR.Enabled = false;
            }
        }

        private void mtb_sale_TextChanged(object sender, EventArgs e)
        {
            if (cbb_MaP.Text.Length > 0 || mtb_Gia.Text.Length > 0 || mtb_numday.Text.Length > 0 || mtb_sale.Text.Length > 0)
            {
                bt_cancelCTHD.Enabled = true;
            }    
            else
            {
                bt_cancelCTHD.Enabled= false;
            }
            if (cbb_MaP.Text.Length > 0 && mtb_Gia.Text.Length > 0 && mtb_numday.Text.Length > 0 && mtb_sale.Text.Length > 0)
            {
                string searchCTHD_proc = "Tim_CTHD";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = searchCTHD_proc;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@map", cbb_MaP.Text);
                        cmd.Parameters.AddWithValue("@mahd", tb_MaHD.Text);
                        conn.Open();
                        bool i = (cmd.ExecuteScalar() != null);
                        if (i)
                        {
                            bt_AddR.Enabled = false;
                            using (SqlDataReader rdr = cmd.ExecuteReader())
                            {
                                if (rdr.HasRows)
                                {
                                    while (rdr.Read())
                                    {
                                        if (rdr["iSoNgay"].ToString() == mtb_Gia.Text && rdr["fGiaThue"].ToString() == mtb_Gia.Text && rdr["fMucgiamgia"].ToString() == mtb_sale.Text)
                                        {
                                            bt_editR.Enabled = false;
                                        }
                                        else
                                        {
                                            bt_editR.Enabled = true;
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            if(float.Parse(mtb_sale.Text) < 0 || float.Parse(mtb_sale.Text) >100)
                            {
                                bt_AddR.Enabled=false;
                            }   
                            else
                            {
                                bt_AddR.Enabled = true;
                            }
                        }
                        conn.Close();
                    }
                }
            }
            else
            {
                bt_AddR.Enabled = false;
                bt_editR.Enabled = false;
            }
        }

        private void dtgv_CTHD_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            cancel_CTHD();
            cbb_MaP.Text = dtgv_CTHD.Rows[e.RowIndex].Cells[1].Value.ToString();
        }

        private void dtgv_HD_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            tb_MaHD.Text = dtgv_HD.Rows[e.RowIndex].Cells[0].Value.ToString();
            cbb_MaNV.Text = dtgv_HD.Rows[e.RowIndex].Cells[1].Value.ToString();
            cbb_MaKH.Text = dtgv_HD.Rows[e.RowIndex].Cells[2].Value.ToString();
            DateTime date = (DateTime)dtgv_HD.Rows[e.RowIndex].Cells[3].Value;
            mtb_Ngaylap.Text = date.ToString("MM/dd/yyyy");
            cancel_CTHD();
            Hien_DSCTHD(tb_MaHD.Text);
        }

        private void mtb_Ngaylap_Validating(object sender, CancelEventArgs e)
        {
            if (!string.IsNullOrEmpty(mtb_Ngaylap.Text))
            {
                if(DateTime.TryParseExact(mtb_Ngaylap.Text,"MM/dd/yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime date))
                {
                    if(DateTime.Parse(mtb_Ngaylap.Text) > DateTime.Now || DateTime.Parse(mtb_Ngaylap.Text).Year < 1900)
                    {
                        errorProvider.SetError(mtb_Ngaylap, "Ngày lập không hợp lệ!");
                    } 
                    else
                    {
                        errorProvider.SetError(mtb_Ngaylap, null);
                    }    
                }    
                else
                {
                    errorProvider.SetError(mtb_Ngaylap, "Ngày lập không hợp lệ!");
                }    
            }
            else
            {
                errorProvider.SetError(mtb_Ngaylap, null);
            }    
        }

        private void mtb_sale_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(mtb_sale.Text))
            {
                errorProvider.SetError(mtb_sale,"Không được để trống!");
            }
            else
            {
                if(float.Parse(mtb_sale.Text) <0 || float.Parse(mtb_sale.Text) >100)
                {
                    errorProvider.SetError(mtb_sale, "Giảm giá không hợp lệ!");
                }    
                else
                {
                    errorProvider.SetError(mtb_sale,null);
                }    
            }    
        }

        private void mtb_Gia_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(mtb_Gia.Text))
            {
                errorProvider.SetError(mtb_Gia, "Không được để trống!");
            }    
            else
            {
                errorProvider.SetError(mtb_Gia , null);
            }    
        }

        private void mtb_numday_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(mtb_numday.Text))
            {
                errorProvider.SetError(mtb_numday, "Không được để trống!");
            }
            else
            {
                errorProvider.SetError(mtb_numday, null);
            }
        }

        private void bt_print_DSHD_Click(object sender, EventArgs e)
        {
            InDSHD form = new InDSHD();
            form.Show();
            form.ShowReport("C:\\Users\\Kim Lien\\source\\repos\\BTL_HSK\\BTLQLKS\\InDSHD_Ngay.rpt", "InDSHD_Ngay", "");
        }
    }
}
