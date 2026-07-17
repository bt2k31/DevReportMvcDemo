using DevExpress.AspNetCore.Reporting.WebDocumentViewer;
using DevExpress.AspNetCore.Reporting.WebDocumentViewer.Native.Services;

namespace DevReportMvcDemo.Controllers
{
    public class CustomWebDocumentViewerController : WebDocumentViewerController
    {
        public CustomWebDocumentViewerController(
            IWebDocumentViewerMvcControllerService controllerService
        ) : base(controllerService)
        {
        }
    }
}