using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;
using System.Runtime.InteropServices;
using HoaDon;
using BTLQLKS;
namespace BaiTapLonHSK
{
    public partial class Phong : Form
    {
        private string tentk;
        private string connectionString = ConfigurationManager.ConnectionStrings["QLTP"].ConnectionString;
        private ErrorProvider errorProvider = new ErrorProvider();
        public Phong()
        {
            InitializeComponent();
            LoadDataIntoDataGridView();
            cb_TrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_MaLoaiPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            btn_Them.Enabled = false;
            btn_Sua.Enabled = false;

        }

        
        public Phong(string tentk)
        {
            InitializeComponent();
            this.tentk = tentk;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // Tải dữ liệu vào ComboBox cb_MaPhong từ cơ sở dữ liệu
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT sMaP FROM tblPhong";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        cb_MaPhong.Items.Add(dr["sMaP"].ToString());
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void LoadDataIntoDataGridView()
        {

            dgv_ThongTinPhong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT p.sMaP AS [Mã Phòng], p.sTenP AS [Tên Phòng], lp.sTenLP AS [Loại Phòng], p.sDonViTinh AS [Đơn Vị Tính], p.sTrangThai AS [Trạng Thái] " +
                                   "FROM tblPhong p " +
                                   "INNER JOIN tblLoaiPhong lp ON p.sMaLP = lp.sMaLP";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dgv_ThongTinPhong.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void cb_MaPhong_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string selectedMaPhong = cb_MaPhong.SelectedItem.ToString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string queryMaLoaiPhong = "SELECT lp.sMaLP, lp.sTenLP FROM tblLoaiPhong lp " +
                                            "INNER JOIN tblPhong p ON lp.sMaLP = p.sMaLP " +
                                            "WHERE p.sMaP = @MaPhong";

                    using (SqlCommand commandMaLoaiPhong = new SqlCommand(queryMaLoaiPhong, connection))
                    {
                        commandMaLoaiPhong.Parameters.AddWithValue("@MaPhong", selectedMaPhong);

                        SqlDataReader readerMaLoaiPhong = commandMaLoaiPhong.ExecuteReader();
                        if (readerMaLoaiPhong.Read())
                        {
                            cb_MaLoaiPhong.Text = readerMaLoaiPhong["sMaLP"].ToString();
                            tb_TenLoaiPhong.Text = readerMaLoaiPhong["sTenLP"].ToString();
                        }
                        else
                        {
                            cb_MaLoaiPhong.Text = "không tồn tại";
                            tb_TenLoaiPhong.Text = string.Empty;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void cb_MaLoaiPhong_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cb_MaLoaiPhong.SelectedItem != null)
            {
                string selectedMaLoaiPhong = cb_MaLoaiPhong.SelectedItem.ToString();
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT sTenLP FROM tblLoaiPhong WHERE sMaLP = @MaLoaiPhong";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@MaLoaiPhong", selectedMaLoaiPhong);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Hiển thị Tên loại phòng tương ứng
                                tb_TenLoaiPhong.Text = reader["sTenLP"].ToString();
                            }
                            else
                            {
                                tb_TenLoaiPhong.Text = "Không tìm thấy";
                            }
                        }
                    }
                }
            }
            
        }


        private void btn_LamMoi_Click(object sender, EventArgs e)
        {

            cb_MaPhong.Text = "";
            cb_MaLoaiPhong.SelectedItem = null;
            tb_TenPhong.Text = "";
            tb_TenLoaiPhong.Text = "";
            tb_DonViTinh.Text = "";
            cb_TrangThai.SelectedIndex = -1;
            LoadDataIntoDataGridView();
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra các trường thông tin cần thiết
                if (string.IsNullOrEmpty(cb_MaPhong.Text) || string.IsNullOrEmpty(tb_TenPhong.Text) ||
                    string.IsNullOrEmpty(cb_MaLoaiPhong.Text) || string.IsNullOrEmpty(tb_DonViTinh.Text) ||
                    string.IsNullOrEmpty(cb_TrangThai.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Hiển thị hộp thoại xác nhận
                DialogResult result = MessageBox.Show("Bạn có chắc muốn thêm phòng?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        using (SqlCommand command = new SqlCommand("ThemPhong", connection))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.Parameters.AddWithValue("@MaPhong", cb_MaPhong.Text);
                            command.Parameters.AddWithValue("@TenPhong", tb_TenPhong.Text);
                            command.Parameters.AddWithValue("@MaLoaiPhong", cb_MaLoaiPhong.Text);
                            command.Parameters.AddWithValue("@DonViTinh", tb_DonViTinh.Text);
                            command.Parameters.AddWithValue("@TrangThai", cb_TrangThai.Text);

                            // Thực thi stored procedure và nhận kết quả
                            string resultMessage = command.ExecuteScalar()?.ToString();

                            if (resultMessage != null && resultMessage.Contains("thành công"))
                            {
                                MessageBox.Show(resultMessage, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                // Làm mới DataGridView để hiển thị dữ liệu mới
                                LoadDataIntoDataGridView();

                                // Xóa trắng các control nhập liệu
                                cb_MaPhong.Text = "";
                                cb_MaLoaiPhong.Text = "";
                                tb_TenPhong.Text = "";
                                tb_DonViTinh.Text = "";
                                cb_TrangThai.Text = "";
                            }
                            else
                            {
                                MessageBox.Show(resultMessage ?? "Thêm phòng không thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            try
            {
                string maPhong = cb_MaPhong.Text.Trim();

                // Kiểm tra xem mã phòng có được chọn không
                if (!string.IsNullOrEmpty(maPhong))
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        // Kiểm tra xem mã phòng có tồn tại trong cơ sở dữ liệu không
                        string checkQuery = "SELECT COUNT(*) FROM tblPhong WHERE sMaP = @MaPhong";
                        using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection))
                        {
                            checkCommand.Parameters.AddWithValue("@MaPhong", maPhong);
                            int count = (int)checkCommand.ExecuteScalar();

                            // Nếu mã phòng tồn tại, thực hiện xóa
                            if (count > 0)
                            {
                                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa phòng này?", "Xác nhận xóa phòng", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                                if (result == DialogResult.Yes)
                                {
                                    using (SqlCommand command = new SqlCommand("XoaPhong", connection))
                                    {
                                        command.CommandType = CommandType.StoredProcedure;

                                        // Thêm tham số mã phòng cho stored procedure
                                        command.Parameters.AddWithValue("@MaPhong", maPhong);

                                        // Thực thi stored procedure
                                        int rowsAffected = command.ExecuteNonQuery();

                                        // Kiểm tra xem có phòng nào đã bị xóa không
                                        if (rowsAffected > 0)
                                        {
                                            MessageBox.Show("Xóa phòng thành công!");

                                            cb_MaPhong.Items.Remove(maPhong);
                                        }
                                        else
                                        {

                                            MessageBox.Show("Không tìm thấy mã phòng cần xóa!");
                                        }
                                    }
                                }
                            }
                            else
                            {
                                MessageBox.Show("Mã phòng không tồn tại trong cơ sở dữ liệu!");
                            }
                        }
                    }
                }
                else
                {
                    // Hiển thị thông báo nếu không có mã phòng được chọn
                    MessageBox.Show("Vui lòng chọn mã phòng để xóa!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void btn_TimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                string maPhongTimKiem = cb_MaPhong.Text.Trim(); 

                if (string.IsNullOrEmpty(maPhongTimKiem))
                {
                    MessageBox.Show("Vui lòng nhập mã phòng để tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Khởi tạo một DataTable để lưu trữ dữ liệu
                DataTable dataTable = new DataTable();
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Tạo đối tượng SqlCommand để gọi stored procedure
                    using (SqlCommand command = new SqlCommand("TimKiemPhong", connection))
                    {
                        // Chỉ định loại command là stored procedure
                        command.CommandType = CommandType.StoredProcedure;

                        // Thêm tham số cho stored procedure
                        command.Parameters.AddWithValue("@MaPhong", maPhongTimKiem);

                        // Thực thi stored procedure và đọc dữ liệu vào DataTable
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dataTable);

                            // Gán DataTable làm nguồn dữ liệu cho DataGridView
                            dgv_ThongTinPhong.DataSource = dataTable;
                        }
                    }
                }

                // Kiểm tra xem DataTable có dữ liệu hay không
                if (dataTable.Rows.Count == 0)
                {
                    // Hiển thị thông báo khi không tìm thấy mã phòng
                    MessageBox.Show("Không tìm thấy mã phòng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btn_Sua_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra mã phòng đã được chọn chưa
                if (cb_MaPhong.SelectedIndex == -1)
                {
                    MessageBox.Show("Vui lòng chọn mã phòng cần sửa!");
                    return;
                }

                // Lấy mã phòng từ ComboBox
                string maPhong = cb_MaPhong.Text.Trim();

                // Kiểm tra xem mã phòng có rỗng không
                if (string.IsNullOrEmpty(maPhong))
                {
                    MessageBox.Show("Vui lòng nhập mã phòng cần sửa!");
                    return;
                }

                // Hiển thị thông báo xác nhận
                DialogResult dialogResult = MessageBox.Show($"Bạn có chắc chắn muốn sửa thông tin phòng có mã {maPhong} không?", "Xác nhận sửa thông tin", MessageBoxButtons.YesNo);

                // Kiểm tra lựa chọn của người dùng
                if (dialogResult == DialogResult.Yes)
                {
                    // Lấy thông tin mới của phòng từ người dùng
                    string tenPhong = tb_TenPhong.Text;
                    string maLoaiPhong = cb_MaLoaiPhong.Text;
                    string donViTinh = tb_DonViTinh.Text;
                    string trangThai = cb_TrangThai.Text;

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        // Tạo đối tượng SqlCommand để gọi stored procedure
                        using (SqlCommand command = new SqlCommand("CapNhatPhong", connection))
                        {
                            // Chỉ định loại command là stored procedure
                            command.CommandType = CommandType.StoredProcedure;

                            // Thêm các tham số cho stored procedure
                            command.Parameters.AddWithValue("@MaPhong", maPhong);
                            command.Parameters.AddWithValue("@TenPhong", tenPhong);
                            command.Parameters.AddWithValue("@MaLoaiPhong", maLoaiPhong);
                            command.Parameters.AddWithValue("@DonViTinh", donViTinh);
                            command.Parameters.AddWithValue("@TrangThai", trangThai);

                            // Thực thi stored procedure
                            int rowsAffected = command.ExecuteNonQuery();

                            // Kiểm tra xem có phòng nào được cập nhật không
                            if (rowsAffected > 0)
                            {
                                // Hiển thị thông báo thành công
                                MessageBox.Show("Cập nhật thông tin phòng thành công!");
                            }
                            else
                            {
                                // Hiển thị thông báo khi không tìm thấy phòng
                                MessageBox.Show("Không tìm thấy mã phòng cần sửa!");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void CheckDuLieuNhap()
        {
            bool DuLieuDaNhap = !string.IsNullOrEmpty(cb_MaPhong.Text) &&
                                    !string.IsNullOrEmpty(tb_TenPhong.Text) &&
                                    !string.IsNullOrEmpty(cb_MaLoaiPhong.Text) &&
                                    !string.IsNullOrEmpty(tb_DonViTinh.Text) &&
                                    !string.IsNullOrEmpty(cb_TrangThai.Text);

            btn_Them.Enabled = DuLieuDaNhap;
            btn_Sua.Enabled = DuLieuDaNhap;
        }


        private void cb_MaPhong_TextChanged(object sender, EventArgs e)
        {
            CheckDuLieuNhap();
        }

        private void tb_TenPhong_TextChanged(object sender, EventArgs e)
        {
            CheckDuLieuNhap();
        }

        private void cb_MaLoaiPhong_TextChanged(object sender, EventArgs e)
        {
            CheckDuLieuNhap();
        }

        private void tb_TenLoaiPhong_TextChanged(object sender, EventArgs e)
        {
            CheckDuLieuNhap();
        }

        private void tb_DonViTinh_TextChanged(object sender, EventArgs e)
        {
            CheckDuLieuNhap();
        }

        private void cb_TrangThai_TextChanged(object sender, EventArgs e)
        {
            CheckDuLieuNhap();
        }

        private void cb_TrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void btn_InDanhSachPhong_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            SqlCommand cmd = new SqlCommand("InDSPhong", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            // Tạo báo cáo
            RptBaoCaoDSPhong report = new RptBaoCaoDSPhong();
            report.Load("RptBaoCaoDSPhong.rpt");
            // Gắn dữ liệu cho báo cáo
            report.SetDataSource(dt);
            // Hiển thị báo cáo
            FormBaoCaoPhong f = new FormBaoCaoPhong();
            f.crystalReportViewer1.ReportSource = report;
            f.ShowDialog();
        }

        private void btn_QuayLai_Click(object sender, EventArgs e)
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


        private void dgv_ThongTinPhong_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1)
            {
                return;
            }

            DataGridViewRow row = dgv_ThongTinPhong.Rows[e.RowIndex];

            cb_MaPhong.Text = row.Cells["Mã Phòng"].Value.ToString();
            tb_TenPhong.Text = row.Cells["Tên Phòng"].Value.ToString();
            cb_MaLoaiPhong.Text = row.Cells["Loại Phòng"].Value.ToString();
            tb_DonViTinh.Text = row.Cells["Đơn Vị Tính"].Value.ToString();
            cb_TrangThai.Text = row.Cells["Trạng Thái"].Value.ToString();
        }
    }
}
