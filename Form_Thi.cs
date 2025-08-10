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

namespace BTLQLKS
{
    public partial class Form_Thi : Form
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["QLTP"].ConnectionString;

        public Form_Thi()
        {
            InitializeComponent();
        }

        private void Form_Thi_Load(object sender, EventArgs e)
        {
            Load_cbo();
            string reportFilter = "NOT(ISNULL({SELECT_tblNhanVien_tblHoaDon.sMaNV}))";
            if (!string.IsNullOrEmpty(cbo.Text))
            {
                reportFilter += string.Format(" AND {0} LIKE '*{1}*'", "{SELECT_tblNhanVien_tblHoaDon.sMaNV}", cbo.Text);
            }
            ShowReport2("C:\\Users\\Kim Lien\\source\\repos\\BTL_HSK\\BTLQLKS\\DSHD_Thi.rpt", "SELECT_tblNhanVien_tblHoaDon", reportFilter);
        }

        private void Load_cbo()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("select sMaNV from tblNhanVien", conn))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    cbo.DataSource = table;
                    cbo.DisplayMember = "sMaNV";
                    cbo.ValueMember = "sMaNV";
                }
                conn.Close();
            }
        }

        public void ShowReport2(string tenBaoCao, string tenproc, string reporFilter)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = tenproc;
                        cmd.CommandType = CommandType.StoredProcedure;
                        using (SqlDataAdapter adapter = new SqlDataAdapter())
                        {
                            adapter.SelectCommand = cmd;
                            using (DataTable dt = new DataTable())
                            {
                                adapter.Fill(dt);
                                ReportDocument report = new ReportDocument();
                                string path = string.Format(tenBaoCao);

                                report.Load(path);

                                report.Database.Tables[tenproc].SetDataSource(dt);
                                report.SetParameterValue("sNguoilapbieu", "Trần Thị Kim Liên");
                                if (reporFilter != null)
                                {
                                    report.RecordSelectionFormula = reporFilter;
                                }
                                crystalReportViewer1.ReportSource = report;
                                crystalReportViewer1.Refresh();
                            }
                        }
                    }
                }
            }
            catch { }
        }
    }
}
