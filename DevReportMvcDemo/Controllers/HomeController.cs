using DevExpress.XtraReports.UI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DevReportMvcDemo.Controllers
{
    public class HomeController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;

        public HomeController(IWebHostEnvironment env, IConfiguration configuration)
        {
            _env = env;
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            var reportPath = Path.Combine(_env.ContentRootPath, "Reports", "Report1.repx");

            var report = new XtraReport();
            report.LoadLayout(reportPath);

            var connectionString = _configuration.GetConnectionString("DefaultConnection");

            var table = new DataTable("STM_PSHH");

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(@"
                SELECT top 2000
                    ID_PS,
                    SO_HD,
                    MA_DT,
                    NGAY_CT,
                    MA_LOAI_CT
                FROM STM_PSHH
            ", conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                adapter.Fill(table);
            }

            report.DataSource = table;
            report.DataMember = "STM_PSHH";

            return View(report);
        }
    }
}