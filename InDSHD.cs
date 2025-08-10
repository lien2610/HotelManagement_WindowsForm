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
    public partial class InDSHD : Form
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["QLTP"].ConnectionString;

        public InDSHD()
        {
            InitializeComponent();
        }

        private void InDSHD_Load(object sender, EventArgs e)
        {

        }
        public void ShowReport(string tenBaoCao, string tenproc, string reporFilter)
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
                                report.SetParameterValue("sNguoilapbieu", "TTKL");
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

        public void ShowReport1(string tenBaoCao, string tenproc, string ma)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = tenproc;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@mahd", ma);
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
