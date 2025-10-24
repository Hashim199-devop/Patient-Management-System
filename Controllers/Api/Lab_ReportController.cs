using PRMS.BLL;
using PRMS.ViewModels;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebGrease.ImageAssemble;
using System.Data.Entity.Core.Metadata.Edm;

namespace PRMS.Controllers.Api
{
    public class Lab_ReportController : ApiController
    {
        [HttpGet]
        [Route("Api/Lab_Report")]
        public IHttpActionResult GetLab_Report()
        {
            var list = new Lab_ReportDto().GetLab_Report();
            return Ok(list);
        }

        [HttpGet]
        [Route("Api/Lab_ReportById/{id}")]
        public IHttpActionResult GetLab_Report(int id)
        {
            var labReport = new Lab_ReportDto().GetLab_Report(id);
            if (labReport != null)
            {
                return Ok(labReport);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("Api/AddLab_Report")]
        public IHttpActionResult CreateLab_Report(Lab_ReportViewModel labReportViewModel)
        {
            if (labReportViewModel == null || labReportViewModel.Lab_Report == null)
            {
                return BadRequest("Invalid Data");
            }

            var isCreated = new Lab_ReportDto().CreateLab_Report(
                new Lab_ReportDto
                {
                    PatientID = labReportViewModel.Lab_Report.PatientID,
                    Test_Type = labReportViewModel.Lab_Report.Test_Type,
                    Result_Value = labReportViewModel.Lab_Report.Result_Value,
                    Date = labReportViewModel.Lab_Report.Date
                }
            );

            if (isCreated)
            {
                return Created(" ", labReportViewModel);
            }
            else
            {
                return BadRequest("Failed to create Lab Report");
            }
        }

        [HttpPut]
        [Route("Api/EditLab_Report")]
        public IHttpActionResult UpdateLab_Report(Lab_ReportViewModel labReportViewModel)
        {
            var updateReport = new Lab_ReportDto().UpdateLab_Report(
                new Lab_ReportDto
                {
                    ID = labReportViewModel.Lab_Report.ID,
                    PatientID = labReportViewModel.Lab_Report.PatientID,
                    Test_Type = labReportViewModel.Lab_Report.Test_Type,
                    Result_Value = labReportViewModel.Lab_Report.Result_Value,
                    Date = labReportViewModel.Lab_Report.Date
                }
            );
            return updateReport ? Ok() : (IHttpActionResult)NotFound();
        }

        [HttpDelete]
        [Route("Api/DeleteLab_Report/{id}")]
        public IHttpActionResult DeleteLab_Report(int id)
        {
            var deleteReport = new Lab_ReportDto().DeleteLab_Report(id);
            return deleteReport ? Ok() : (IHttpActionResult)NotFound();
        }
    }
}