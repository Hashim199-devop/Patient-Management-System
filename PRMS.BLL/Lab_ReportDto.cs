using PRMS.DAL;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Script.Serialization;

namespace PRMS.BLL
{
    public class Lab_ReportDto
    {
        PRMSEntities1 db;
        public Lab_ReportDto()
        {
            db = new PRMSEntities1();
            db.Configuration.ProxyCreationEnabled = false;
        }
        public int ID { get; set; }
        public int PatientID { get; set; }
        public string Test_Type { get; set; }
        public string Result_Value { get; set; }
        public Nullable<System.DateTime> Date { get; set; }

        public Lab_ReportDto GetLab_Report(int id)
        {
            var labReport = new Lab_ReportDto();
            var ObjInDb = db.Lab_Report.FirstOrDefault(x => x.ID == id);
            if (ObjInDb != null)
            {
                var jsonString = new JavaScriptSerializer().Serialize(ObjInDb);
                labReport = new JavaScriptSerializer().Deserialize<Lab_ReportDto>(jsonString);
                return labReport;
            }
            return null;
        }

        public List<Lab_ReportDto> GetLab_Report()
        {
            var labReports = new List<Lab_ReportDto>();
            var obj = db.Lab_Report.ToList();
            var jsonString = new JavaScriptSerializer().Serialize(obj);
            labReports = new JavaScriptSerializer().Deserialize<List<Lab_ReportDto>>(jsonString);
            return labReports;
        }

        public bool CreateLab_Report(Lab_ReportDto lab_Report)
        {
            var newLab_Report = new Lab_Report
            {
                PatientID = lab_Report.PatientID,
                Test_Type = lab_Report.Test_Type,
                Result_Value = lab_Report.Result_Value,
                Date = lab_Report.Date
            };
            db.Lab_Report.Add(newLab_Report);
            var savedChanges = db.SaveChanges();
            return savedChanges > 0;
        }

        public bool UpdateLab_Report(Lab_ReportDto lab_Report)
        {
            Lab_Report ObjInDb = db.Lab_Report.FirstOrDefault(x => x.ID == lab_Report.ID);
            if (ObjInDb != null)
            {
                ObjInDb.Test_Type = lab_Report.Test_Type;
                ObjInDb.Result_Value = lab_Report.Result_Value;
                ObjInDb.Date = lab_Report.Date;
                var savedChanges = db.SaveChanges();
                return savedChanges > 0;
            };
            return false;
        }

        public bool DeleteLab_Report(int id)
        {
            var ObjInDb = db.Lab_Report.FirstOrDefault(x => x.ID == id);
            if (ObjInDb != null)
            {
                db.Lab_Report.Remove(ObjInDb);
                var savedChanges = db.SaveChanges();
                return savedChanges > 0;
            }
            return false;
        }
    }
}