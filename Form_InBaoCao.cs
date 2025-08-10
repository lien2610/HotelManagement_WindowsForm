using CrystalDecisions.CrystalReports.Engine;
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

namespace WindowsFormsApp_QLKhachHang
{
    public partial class Form_InBaoCao : Form
    {
        public string MaKH { get; set; }
        public Form_InBaoCao()
        {
            InitializeComponent();
        }
        private ErrorProvider errorProvider = new ErrorProvider();
        private string connectionString = ConfigurationManager.ConnectionStrings["QLTP"].ConnectionString;
        private void FormIn_DSKH_Load(object sender, EventArgs e)
        {

        }
        public void ShowReport()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "Select_tblKhachHang";
                        cmd.CommandType = CommandType.StoredProcedure;
                        using (SqlDataAdapter adapter = new SqlDataAdapter())
                        {
                            adapter.SelectCommand = cmd;
                            using (DataTable dt = new DataTable())
                            {
                                adapter.Fill(dt);
                                //Load du lieu len bao cao
                                ReportDocument report = new ReportDocument();
                                string path = string.Format("In_DSKH.rpt");
                                report.Load(path);
                                report.Database.Tables["Select_tblKhachHang"].SetDataSource(dt);
                                report.SetParameterValue("ChuKyNguoiLapBieu", "DODOAN");
                                crystalReportViewer1.ReportSource = report;
                                crystalReportViewer1.Refresh();
                            }
                        }
                    }
                }
            }
            catch
            {

            }

        }
        public void ShowReport_3()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "LayThongTin_KH";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MaKH", MaKH);
                        using (SqlDataAdapter adapter = new SqlDataAdapter())
                        {
                            adapter.SelectCommand = cmd;
                            using (DataTable dt = new DataTable())
                            {
                                adapter.Fill(dt);
                                //Load du lieu len bao cao
                                ReportDocument report = new ReportDocument();
                                string path = string.Format("ThongtinKhachHang.rpt");
                                report.Load(path);
                                report.Database.Tables["LayThongTin_KH"].SetDataSource(dt);
                                report.SetParameterValue("ChuKyNguoiLapBieu", "DODOAN");
                                crystalReportViewer1.ReportSource = report;
                                crystalReportViewer1.Refresh();
                            }
                        }
                    }
                }
            }
            catch
            {

            }

        }
        public void ShowReport_2()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "Lichsu_ThuePhong";
                        cmd.CommandType = CommandType.StoredProcedure;
                        using (SqlDataAdapter adapter = new SqlDataAdapter())
                        {
                            adapter.SelectCommand = cmd;
                            using (DataTable dt = new DataTable())
                            {
                                adapter.Fill(dt);
                                //Load du lieu len bao cao
                                ReportDocument report = new ReportDocument();
                                string path = string.Format("LichsuThuePhong.rpt");
                                report.Load(path);
                                report.Database.Tables["Lichsu_ThuePhong"].SetDataSource(dt);
                                report.SetParameterValue("ChuKyNguoiLapBieu", "DODOAN");
                                crystalReportViewer1.ReportSource = report;
                                crystalReportViewer1.Refresh();
                            }
                        }
                    }
                }
            }
            catch
            {

            }

        }
    }
}